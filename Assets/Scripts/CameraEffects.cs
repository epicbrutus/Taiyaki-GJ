using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CameraEffects : MonoBehaviour
{
    [SerializeField] private Camera camera;
    [SerializeField] private Transform steeringWheel; // this shouldn't be handled here but we're short on time
    private float fovChangeThreshold = 40; // should be same as baseMaxSpeed
    private float fovDifferenceMultiplier = .75f; // currently .75f so at speed of 80 it'll get max fov of 120
    [SerializeField] private float baseFov = 90;
    [SerializeField] private float maxSpeedFov = 120;
    [SerializeField] private float tiltDivisor = 3;

    void Start()
    {
        fovChangeThreshold = CarNEW.Instance.BaseMaxSpeed;
        fovDifferenceMultiplier = (maxSpeedFov - baseFov)/(CarNEW.Instance.BeerMaxSpeed - fovChangeThreshold);
    }

    void Update()
    {
        float carSpeed = CarNEW.Instance.Speed;

        if (carSpeed > fovChangeThreshold)
        {
            camera.fieldOfView = (carSpeed - fovChangeThreshold) * fovDifferenceMultiplier + baseFov;
        }
        else
        {
            camera.fieldOfView = baseFov;
        }


        transform.localRotation = Quaternion.AngleAxis(CarNEW.Instance.TurningSpeed/tiltDivisor, Vector3.forward);

        Vector3 currentAngles = steeringWheel.localEulerAngles;
        steeringWheel.localRotation = Quaternion.Euler(currentAngles.x, currentAngles.y, -CarNEW.Instance.TurningSpeed * 10); 
    }
}
