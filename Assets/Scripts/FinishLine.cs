using System;
using UnityEngine;

public class FinishLine : MonoBehaviour
{
    public static FinishLine Instance {get; private set; }
    public event EventHandler OnRaceStart;
    public event EventHandler OnRaceEnd;

    public float TimeElapsed { get; private set; }

    private bool raceStarted = false;
    private bool raceActive = false;

    [SerializeField] private Checkpoint[] checkpoints;

    void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There shouldn't be more than one finish line!!!");
        }
        Instance = this;
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("yo");
        if (other.TryGetComponent<CarNEW>(out CarNEW car))
        {
            Debug.Log("is car");
            if (!raceStarted)
            {
                startRace();
            }
            else
            {
                bool passedAllCheckpoints = true;

                foreach (Checkpoint checkpoint in checkpoints)
                {
                    if (checkpoint.getPassedState() == false)
                    {
                        passedAllCheckpoints = false;
                    }
                }

                if (passedAllCheckpoints)
                {
                    endRace();
                }
                else
                {
                    Debug.Log("did not pass all checkpoints");
                }
            }
        }
        else
        {
            Debug.Log(other);
        }
    }

    void Update()
    {
        if (raceActive)
        {
            TimeElapsed += Time.deltaTime;
        }
    }

    private void startRace()
    {
        raceStarted = true;
        raceActive = true;

        OnRaceStart?.Invoke(this, EventArgs.Empty);
    }

    private void endRace()
    {
        raceActive = false;

        OnRaceEnd?.Invoke(this, EventArgs.Empty);
    }
}
