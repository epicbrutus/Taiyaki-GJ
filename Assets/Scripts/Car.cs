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
        public float alcoholLevelNormalized;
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
    private float maxTurningRadius = 30;

    private float alcoholLevel = 0;
    private float maxAlcoholLevel = 1;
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
            alcoholLevel += (mouseVector.y/Screen.height) * mouseSensitivity;
            alcoholLevel = Mathf.Clamp(alcoholLevel, 0, 1);

            OnAlcoholLevelChanged?.Invoke(this, new OnAlcoholLevelChangedEventArgs{alcoholLevelNormalized = alcoholLevel/maxAlcoholLevel});
        }
    }

    private void HandleMovement()
    {
        Vector2 inputVector = inputSystem_Actions.Player.Move.ReadValue<Vector2>();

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

        if (inputVector.x != 0)
        {
            if (turningRadius < 0 != inputVector.x < 0) {turningRadius = Mathf.MoveTowards(turningRadius, 0, turningSpeed * Time.deltaTime);}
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
