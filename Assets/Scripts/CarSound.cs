using UnityEngine;

public class CarSound : MonoBehaviour
{
    private AudioSource engineSound;
    [SerializeField] private float basePitch = 0.75f; 


    void Awake()
    {
        engineSound = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        engineSound.pitch = CarNEW.Instance.Speed/CarNEW.Instance.BaseMaxSpeed * basePitch;

        if (CarNEW.Instance.Speed == 0)
        {
            engineSound.volume = 0;
        }
    }
}
