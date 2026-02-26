using TMPro;
using UnityEngine;

public class BedroomController : MonoBehaviour
{
    [SerializeField] private TMP_Text dayText;

    private void Start()
    {
        UpdateDayText();
    }

    private void UpdateDayText()
    {
        dayText.text = "Day " + GameManager.Instance.currentDay;
    }

    public void OnBedClick()
    {
        GameManager.Instance.EndDay();
    }
}
