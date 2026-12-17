using UnityEngine;
using UnityEngine.UI;

public class BeerUI : MonoBehaviour
{
    [SerializeField] private Image loadingFillImage;
    [SerializeField] private Image readyFillColorImage;

    void Start()
    {
        loadingFillImage.fillAmount = 0;
        readyFillColorImage.enabled = false;
    }

    void Update()
    {
        if (CarNEW.Instance.canUseBeer())
        {
            readyFillColorImage.enabled = true;
        }
        else
        {
            loadingFillImage.fillAmount = 1 - CarNEW.Instance.getNormalizedBeerDebounce();
            readyFillColorImage.enabled = false;
        }
    }
}
