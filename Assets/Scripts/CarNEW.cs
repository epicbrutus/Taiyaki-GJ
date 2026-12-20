using System;
using System.Data.SqlTypes;
using System.Runtime.CompilerServices;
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
    private float speed = 1;
    [SerializeField] private LayerMask offroadAndRoad;
    [SerializeField] private Animator beerAnimator;
    [SerializeField] private AudioSource drinkSound;
    [SerializeField] private AudioSource crashSound;
    [SerializeField] private AudioSource winSound;
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private GameObject winScreen;
    [SerializeField] private float baseMaxSpeed = 40;
    private float maxSpeed;
    [SerializeField] private float baseAcceleration = 10;
    private float acceleration;
    [SerializeField] private float deceleration = 10;

    private float turningSpeed = 0;
    [SerializeField] private float baseTurningAcceleration = 15;
    private float turningAcceleration;
    [SerializeField] private float baseMaxTurningSpeed = 35; // Higher = tighter
    private float maxTurningSpeed;

    private float desiredAlcoholLevel = 0;
    private float alcoholLevel = 0;
    [SerializeField] private float mouseSensitivity = 2;
    [SerializeField] private float alcoholDeltaDivisor = 3;
    [SerializeField] private float buttonAlcoholDeltaMultiplier = 1;
    [SerializeField] private float alcoholLevelPerBeer = 5;
    [SerializeField] private float beerMaxSpeed = 80;
    [SerializeField] private float beerAcceleration = 60;
    [SerializeField] private float beerCooldown = 2;

    private float beerDebounce;
    private bool beerBoostActive = false;
    private bool deceleratingFromBeerBoost = false;
    private float offroadMultiplier = 1;

    public float Speed => speed;
    public float BaseMaxSpeed => baseMaxSpeed;
    public float TurningSpeed => turningSpeed;
    public float BeerMaxSpeed => beerMaxSpeed;
    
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

    void Start()
    {
        FinishLine.Instance.OnRaceEnd += FinishLine_OnRaceEnd;
    }

    private void FinishLine_OnRaceEnd(object sender, EventArgs e)
    {
        Time.timeScale = 0f;
        winScreen.SetActive(true);
        speed = 0;
        winSound.Play();
    }

    void Update()
    {
        HandleAlcoholLevel();
        HandleOffroad();
        HandleMovement();

        if (beerDebounce > 0)
        {
            beerDebounce -= Time.deltaTime;
        }
    }

    private void HandleAlcoholLevel()
    {
        if (inputSystem_Actions.Player.Drink.IsPressed())
        {
            if (canUseBeer())
            {
                beerDebounce = beerCooldown;

                alcoholLevel += alcoholLevelPerBeer / 100;
                alcoholLevel = Mathf.Clamp(alcoholLevel, 0, 1);
                desiredAlcoholLevel = alcoholLevel;
                OnAlcoholLevelChanged?.Invoke(this, new OnAlcoholLevelChangedEventArgs{desiredAlcoholLevel = desiredAlcoholLevel, alcoholLevel = alcoholLevel});
                beerAnimator.SetTrigger("drink");
                drinkSound.Play();
                ApplyAlcoholLevelMultipliers();

                maxSpeed = beerMaxSpeed;
                acceleration = beerAcceleration;

                beerBoostActive = true;
            }
        }
    }

    private void ApplyAlcoholLevelMultipliers()
    {
        //maxSpeed = baseMaxSpeed + 80 * alcoholLevel;
        //acceleration = baseAcceleration * (1 + 1.6f * alcoholLevel + 0.8f * alcoholLevel * alcoholLevel);
        mouseSensitivity = 0.0005f + (baseTurningAcceleration - 0.00088f) * Mathf.Pow(1f - alcoholLevel, 2f);
        
    }

    private void HandleMovement()
    {
        Vector2 inputVector = inputSystem_Actions.Player.Move.ReadValue<Vector2>();

        float steerDelta = inputSystem_Actions.Player.Steering.ReadValue<float>();
        if (steerDelta != 0 && inputSystem_Actions.Player.Holding.IsPressed())
        {
            //if (turningSpeed < 0 != inputVector.x < 0) {steerDelta *= 2;}
            turningSpeed += steerDelta * mouseSensitivity;
            turningSpeed = Mathf.Clamp(turningSpeed, -maxTurningSpeed, maxTurningSpeed);
        }

        if (speed == maxSpeed)
        {
            if (beerBoostActive)
            {
                beerBoostActive = false;
                deceleratingFromBeerBoost = true;

                maxSpeed = baseMaxSpeed;
                acceleration = deceleration;
            }
            else if (deceleratingFromBeerBoost)
            {
                deceleratingFromBeerBoost = false;

                acceleration = baseAcceleration;
            }
        }
        

        speed = Mathf.MoveTowards(speed, maxSpeed, acceleration * Time.deltaTime * offroadMultiplier);
        speed = Mathf.Max(10, speed);

        transform.Rotate(Vector3.up * turningSpeed * speed * Time.deltaTime);
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void HandleOffroad()
    {
        if (!(beerBoostActive || deceleratingFromBeerBoost))
        {
            bool isHit = Physics.BoxCast(
                transform.position + Vector3.up * 5f,         // Origin in world space
                new Vector3(1.5f, 1.25f, 2.5f),         // Half the size of the box on each axis
                Vector3.down,        // Direction (world downward)
                out RaycastHit hit,  // Hit info
                transform.rotation,  // Match the object's current rotation
                100f,         // How far to cast
                offroadAndRoad         // LayerMask filter
            );

            if(isHit)
            {
                if (LayerMask.LayerToName(hit.collider.gameObject.layer) == "Offroad") // bad practice ik
                {
                    offroadMultiplier = -40/baseAcceleration;
                }
                else
                {
                    offroadMultiplier = 1;
                }
            }
        }
        else
        {
            offroadMultiplier = 1;
        }
    }

    public bool canUseBeer()
    {
        return beerDebounce <= 0 && !beerBoostActive && !deceleratingFromBeerBoost;
    }

    public float getNormalizedBeerDebounce()
    {
        float normalizedBeerDebounce = beerDebounce / beerCooldown;
        normalizedBeerDebounce = Mathf.Clamp(normalizedBeerDebounce, 0, 1);

        return normalizedBeerDebounce;
    }

    void OnTriggerEnter(Collider collision)
    {
        if (LayerMask.LayerToName(collision.gameObject.layer) == "Obstacle")
        {
            Time.timeScale = 0f;
            gameOverScreen.SetActive(true);
            speed = 0;
            crashSound.Play();
        }
    }
}
