using System;
using System.Data.SqlTypes;
using UnityEngine;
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

    private float turningRadius = 0;
    [SerializeField] private float baseTurningSpeed = 15;
    private float turningSpeed = 15;
    private float maxTurningRadius = 35; // Not actually radius. Works opposite to how radius would. Higher = tighter.

    private float desiredAlcoholLevel = 0;
    private float alcoholLevel = 0;
    [SerializeField] private float mouseSensitivity = 2;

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
    }

    void Update()
    {
        HandleAlcoholLevel();
        HandleMovement();
    }

    private void HandleAlcoholLevel()
    {
        Vector2 mouseVector = inputSystem_Actions.Player.Look.ReadValue<Vector2>();

        if (mouseVector.y != 0)
        {
            desiredAlcoholLevel += (mouseVector.y/Screen.height) * mouseSensitivity;
            desiredAlcoholLevel = Mathf.Clamp(desiredAlcoholLevel, 0, 1);            
        }

        alcoholLevel = Mathf.MoveTowards(alcoholLevel, desiredAlcoholLevel, Time.deltaTime/2);

        OnAlcoholLevelChanged?.Invoke(this, new OnAlcoholLevelChangedEventArgs{desiredAlcoholLevel = desiredAlcoholLevel, alcoholLevel = alcoholLevel});
        ApplyAlcoholLevelMultipliers();
    }

    private void ApplyAlcoholLevelMultipliers()
    {
        maxSpeed = baseMaxSpeed * (1 + alcoholLevel);
        acceleration = baseAcceleration; //* (1 + alcoholLevel / 2);
        turningSpeed = baseTurningSpeed * Mathf.Sqrt(1f - alcoholLevel/1.05f * alcoholLevel/1.05f) / (1 + alcoholLevel*5); // It's on a quarter circle curve and then I divide it up to 4. Idk what I'm doing
    }

    private void HandleMovement()
    {
        Vector2 inputVector = inputSystem_Actions.Player.Move.ReadValue<Vector2>();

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
        if (inputVector.x != 0)
        {
            if (turningRadius < 0 != inputVector.x < 0) {turningRadius = Mathf.MoveTowards(turningRadius, 0, turningSpeed * 2 * Time.deltaTime);}
            turningRadius += turningSpeed * inputVector.x * Time.deltaTime;
            turningRadius = Mathf.Clamp(turningRadius, -maxTurningRadius, maxTurningRadius);
        }
        else
        {
            turningRadius = Mathf.MoveTowards(turningRadius, 0, turningSpeed * 2 * Time.deltaTime);
        }

        transform.Rotate(Vector3.up * turningRadius * speed * Time.deltaTime);
        transform.position += transform.forward * speed * Time.deltaTime;
    }
}
