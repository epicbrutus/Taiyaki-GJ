using System;
using System.Data.SqlTypes;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class CarNEW : MonoBehaviour
{   
    public static CarNEW Instance {get; private set; }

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
                float scrollDelta = inputSystem_Actions.Player.Scroll.ReadValue<float>();

                if (scrollDelta != 0)
                {
                    desiredAlcoholLevel += scrollDelta * mouseSensitivity;
                    desiredAlcoholLevel = Mathf.Clamp(desiredAlcoholLevel, 0, 1);            
                }

                if (desiredAlcoholLevel > alcoholLevel)
                {
                    alcoholLevel = desiredAlcoholLevel;
                }
                else if (desiredAlcoholLevel < alcoholLevel)
                {
                    alcoholLevel = Mathf.MoveTowards(alcoholLevel, desiredAlcoholLevel, Time.deltaTime/alcoholDeltaDivider);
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
        maxSpeed = baseMaxSpeed + 80 * alcoholLevel;
        acceleration = baseAcceleration * (1 + 1.6f * alcoholLevel + 0.8f * alcoholLevel * alcoholLevel);
        turningAcceleration = baseTurningAcceleration * (1 - 0.95f * Mathf.Pow(alcoholLevel, 1.7f));
        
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
        float steerDelta = inputSystem_Actions.Player.Steering.ReadValue<float>();
        if (steerDelta != 0 && inputSystem_Actions.Player.Holding.IsPressed())
        {
            Debug.Log("yooo");
            //if (turningSpeed < 0 != inputVector.x < 0) {turningSpeed = Mathf.MoveTowards(turningSpeed, 0, turningAcceleration * 2 * Time.deltaTime);}
            turningSpeed += steerDelta * mouseSensitivity;
            turningSpeed = Mathf.Clamp(turningSpeed, -maxTurningSpeed, maxTurningSpeed);
        }

        transform.Rotate(Vector3.up * turningSpeed * speed * Time.deltaTime);
        transform.position += transform.forward * speed * Time.deltaTime;
    }
}
