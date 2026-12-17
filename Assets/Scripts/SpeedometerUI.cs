using System.Data;
using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using UnityEngine;

public class SpeedometerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private float visualMultipler = 1.5f;

    private CarNEW car;

    void Start()
    {
        car = CarNEW.Instance;
    }

    void Update()
    {
        speedText.SetText(Mathf.FloorToInt(car.Speed * visualMultipler).ToString());
    }
}
