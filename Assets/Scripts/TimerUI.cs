using System;
using TMPro;
using UnityEngine;

public class TimerUI : MonoBehaviour
{
    private bool raceActive = false;
    [SerializeField] private TextMeshProUGUI timerText;
    private int lastDisplayedTime = -1;

    void Start()
    {
        FinishLine.Instance.OnRaceStart += FinishLine_OnRaceStart;
        FinishLine.Instance.OnRaceEnd += FinishLine_OnRaceEnd;
        
        timerText.enabled = false;
    }

    private void FinishLine_OnRaceEnd(object sender, EventArgs e)
    {
        raceActive = false;
    }

    private void FinishLine_OnRaceStart(object sender, EventArgs e)
    {
        raceActive = true;
        timerText.enabled = true;
    }

    void Update()
    {
        if (raceActive)
        {
            int totalCentiseconds = Mathf.FloorToInt(FinishLine.Instance.TimeElapsed * 100f);
            if (totalCentiseconds == lastDisplayedTime) {return;}
            lastDisplayedTime = totalCentiseconds;

            int minutes = totalCentiseconds / 6000;
            int seconds = (totalCentiseconds / 100) % 60;
            int centiseconds = totalCentiseconds % 100;

            timerText.SetText("{0:00}:{1:00}.{2:00}", minutes, seconds, centiseconds);
        }
    }
}
