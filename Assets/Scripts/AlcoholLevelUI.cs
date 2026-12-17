using System;
using UnityEngine;
using UnityEngine.UI;

public class AlcoholLevelUI : MonoBehaviour
{
    [SerializeField] private Image barImage;
    [SerializeField] private Image desiredTickImage;

    void Start()
    {
        CarNEW.Instance.OnAlcoholLevelChanged += CarNEW_OnAlcoholLevelChanged;

        barImage.fillAmount = 0;
        desiredTickImage.rectTransform.anchoredPosition = new Vector2(0, 0);
    }

    private void CarNEW_OnAlcoholLevelChanged(object sender, CarNEW.OnAlcoholLevelChangedEventArgs e)
    {
        barImage.fillAmount = e.alcoholLevel;
        desiredTickImage.rectTransform.anchoredPosition = new Vector2(0, e.desiredAlcoholLevel * desiredTickImage.transform.parent.GetComponent<RectTransform>().rect.height);
    }
}
