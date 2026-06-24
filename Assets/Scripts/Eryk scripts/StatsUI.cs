using UnityEngine;
using UnityEngine.UI;

public class StatsUI : MonoBehaviour
{
    [SerializeField] private StatsReader statsReader;
    [SerializeField] private Image booksmartFill;

    private void Update()
    {
        Refresh();
    }

    public void Refresh()
    {
        float value = statsReader.GetStat("charm");

        booksmartFill.fillAmount = value / 100f;
    }
}