using System.Data.SqlTypes;
using UnityEngine;
using UnityEngine.InputSystem;

public class Car : MonoBehaviour
{
    private InputSystem_Actions inputSystem_Actions;
    private float speed = 0;
    private float maxSpeed = 40;
    private float acceleration = 10;
    private float turningRadius = 0;
    private float turningSpeed = 15;
    private float maxTurningRadius = 30;

    void Awake()
    {
        inputSystem_Actions = new InputSystem_Actions();
        inputSystem_Actions.Player.Enable();
    }

    void Update()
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
