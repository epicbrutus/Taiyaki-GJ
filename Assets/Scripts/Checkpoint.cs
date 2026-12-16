using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool hasBeenPassed = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<CarNEW>(out CarNEW car))
        {
            Debug.Log(gameObject);
            hasBeenPassed = true;
        }
    }

    public bool getPassedState()
    {
        return hasBeenPassed;
    }

    public void resetPassedState()
    {
        hasBeenPassed = false;
    }
}
