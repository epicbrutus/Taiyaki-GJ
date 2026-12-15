using System;
using System.Data.SqlTypes;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class Car : MonoBehaviour
{   
    public static Car Instance {get; private set; }

    public event EventHandler<OnAlcoholLevelChangedEventArgs> OnAlcoholLevelChanged;
    public class OnAlcoholLevelChangedEventArgs : EventArgs
    {
        public float desiredAlcoholLevel;
        public float alcoholLevel;
    }

    private InputSystem_Actions inputSystem_Actions;
    private float speed = 0;
    [SerializeField] private float baseMaxSpeed = 40;
    private float maxSpeed;
    [SerializeField] private float baseAcceleration = 10;
    private float acceleration;

    private float turningSpeed = 0;
    [SerializeField] private float baseTurningAcceleration = 15;
    private float turningAcceleration;
    [SerializeField] private float baseMaxTurningSpeed = 35; // Higher = tighter
    private float maxTurningSpeed;

    private float desiredAlcoholLevel = 0;
    private float alcoholLevel = 0;
    [SerializeField] private float mouseSensitivity = 2;
    [SerializeField] private float alcoholDeltaDivider = 3;
    [SerializeField] private float buttonAlcoholDeltaMultiplier = 1;


    [SerializeField] private bool lockedGas = false;
    private bool driftStarted = false;
    
    private enum AlcoholInputMethod
    {
        Mouse,
        Button
    }
    [SerializeField] private AlcoholInputMethod alcoholInputMethod;

    private enum DrivingMode
    {
        Original,
        MouseToTurn,
        New
    }
    [SerializeField] private DrivingMode drivingMode; // Testing different configurations

    void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There shouldn't be more than one car!!!");
        }
        Instance = this;

        inputSystem_Actions = new InputSystem_Actions();
        inputSystem_Actions.Player.Enable();

        maxSpeed = baseMaxSpeed;
        acceleration = baseAcceleration;
        turningAcceleration = baseTurningAcceleration;
        maxTurningSpeed = baseMaxTurningSpeed;
    }

    void Update()
    {
        HandleAlcoholLevel();
        HandleMovement();
    }

    private void HandleAlcoholLevel()
    {
        switch (alcoholInputMethod)
        {
            case AlcoholInputMethod.Mouse:
            Vector2 mouseVector = inputSystem_Actions.Player.Look.ReadValue<Vector2>();

            if (mouseVector.y != 0)
            {
                desiredAlcoholLevel += (mouseVector.y/Screen.height) * mouseSensitivity;
                desiredAlcoholLevel = Mathf.Clamp(desiredAlcoholLevel, 0, 1);            
            }

            switch (drivingMode)
            {
                case DrivingMode.Original:
                    alcoholLevel = Mathf.MoveTowards(alcoholLevel, desiredAlcoholLevel, Time.deltaTime/alcoholDeltaDivider);
                    break;

                case DrivingMode.MouseToTurn:
                    alcoholLevel = desiredAlcoholLevel;
                    break;

                case DrivingMode.New:
                    if (desiredAlcoholLevel > alcoholLevel)
                    {
                        alcoholLevel = desiredAlcoholLevel;
                    }
                    else if (desiredAlcoholLevel < alcoholLevel)
                    {
                        alcoholLevel = Mathf.MoveTowards(alcoholLevel, desiredAlcoholLevel, Time.deltaTime/alcoholDeltaDivider);
                    }
                    break;
            }

            break;

            case AlcoholInputMethod.Button:
                if (inputSystem_Actions.Player.Drink.IsPressed())
                {
                    alcoholLevel += Time.deltaTime * buttonAlcoholDeltaMultiplier;
                }
                else
                {
                    alcoholLevel -= Time.deltaTime/alcoholDeltaDivider;
                }

                alcoholLevel = Mathf.Clamp(alcoholLevel, 0, 1);
                desiredAlcoholLevel = alcoholLevel;
            break;
        }
        

        OnAlcoholLevelChanged?.Invoke(this, new OnAlcoholLevelChangedEventArgs{desiredAlcoholLevel = desiredAlcoholLevel, alcoholLevel = alcoholLevel});
        ApplyAlcoholLevelMultipliers();
    }

    private void ApplyAlcoholLevelMultipliers()
    {
        maxSpeed = baseMaxSpeed * (1 + alcoholLevel*2);
        acceleration = baseAcceleration; //* (1 + alcoholLevel / 2);

        switch (drivingMode)
        {
            case DrivingMode.Original:
                turningAcceleration = baseTurningAcceleration - ((baseTurningAcceleration - 2.5f)/100 * (alcoholLevel * 100)); //baseTurningAcceleration * Mathf.Sqrt(1f - alcoholLevel/1.05f * alcoholLevel/1.05f) / (1 + alcoholLevel*5); // It's on a quarter circle curve and then I divide it up to 4. Idk what I'm doing
                break;

            case DrivingMode.MouseToTurn:
                maxTurningSpeed = 0.5f + 3.5f * Mathf.Pow(1 - alcoholLevel, 2);

                turningAcceleration = 30;
                break;
            
            case DrivingMode.New:
                maxSpeed = baseMaxSpeed + 80 * alcoholLevel;
                acceleration = baseAcceleration * (1 + 1.6f * alcoholLevel + 0.8f * alcoholLevel * alcoholLevel);
                turningAcceleration = baseTurningAcceleration * (1 - 0.95f * Mathf.Pow(alcoholLevel, 1.7f));
                break;
        }
        
    }

    private void HandleMovement()
    {
        Vector2 inputVector = inputSystem_Actions.Player.Move.ReadValue<Vector2>();
        if (lockedGas) {inputVector.y = 1;}
        // Handle speed
        if (inputVector.y != 0)
        {
            if (speed < 0 != inputVector.y < 0) {speed = Mathf.MoveTowards(speed, 0, acceleration * Time.deltaTime);}
            speed += acceleration * inputVector.y * Time.deltaTime;
            speed = Mathf.Clamp(speed, -maxSpeed, maxSpeed);
        }
        else
        {
            speed = Mathf.MoveTowards(speed, 0, acceleration * Time.deltaTime);
        }

        // Handle steering
        if (drivingMode == DrivingMode.MouseToTurn)
        {
            float targetTurningSpeed = inputVector.x * maxTurningSpeed;

            turningSpeed = Mathf.MoveTowards(
                turningSpeed,
                targetTurningSpeed,
                turningAcceleration * Time.deltaTime
            );
        }
        else
        {
            if (inputVector.x != 0)
            {
                if (turningSpeed < 0 != inputVector.x < 0) {turningSpeed = Mathf.MoveTowards(turningSpeed, 0, turningAcceleration * 2 * Time.deltaTime);}
                turningSpeed += turningAcceleration * inputVector.x * Time.deltaTime;
                turningSpeed = Mathf.Clamp(turningSpeed, -maxTurningSpeed, maxTurningSpeed);
            }
            else
            {
                turningSpeed = Mathf.MoveTowards(turningSpeed, 0, turningAcceleration * 2 * Time.deltaTime);
            }
        }

        transform.Rotate(Vector3.up * turningSpeed * speed * Time.deltaTime);
        transform.position += transform.forward * speed * Time.deltaTime;
    }
}
