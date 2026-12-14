using UnityEngine;
using UnityEngine.UI;

public class AlcoholLevelUI : MonoBehaviour
{
    [SerializeField] private Image barImage;

    void Start()
    {
        Car.Instance.OnAlcoholLevelChanged += Car_OnAlcoholLevelChanged;

        barImage.fillAmount = 0;
    }

    private void Car_OnAlcoholLevelChanged(object sender, Car.OnAlcoholLevelChangedEventArgs e)
    {
        barImage.fillAmount = e.alcoholLevelNormalized;
    }
}
