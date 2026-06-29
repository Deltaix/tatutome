using UnityEngine;
using UnityEngine.UI;

public class StatsUI : MonoBehaviour
{
    [SerializeField] private StatsReader statsReader;

    [Header("Stat Bars")]
    [SerializeField] private Image diligenceFill;
    [SerializeField] private Image sociabilityFill;
    [SerializeField] private Image charmFill;
    [SerializeField] private Image gentlenessFill;
    [SerializeField] private Image innocenceFill;
    [SerializeField] private Image techFill;
    [SerializeField] private Image artistryFill;
    [SerializeField] private Image booksmartFill;
    [SerializeField] private Image fitnessFill;
    [SerializeField] private Image musicalityFill;

    private void Update()
    {
        Refresh();
    }

    public void Refresh()
    {
        diligenceFill.fillAmount = statsReader.GetStat("diligence") / 100f;
        sociabilityFill.fillAmount = statsReader.GetStat("sociability") / 100f;
        charmFill.fillAmount = statsReader.GetStat("charm") / 100f;
        gentlenessFill.fillAmount = statsReader.GetStat("gentleness") / 100f;
        innocenceFill.fillAmount = statsReader.GetStat("innocence") / 100f;
        techFill.fillAmount = statsReader.GetStat("tech") / 100f;
        artistryFill.fillAmount = statsReader.GetStat("artistry") / 100f;
        booksmartFill.fillAmount = statsReader.GetStat("booksmart") / 100f;
        fitnessFill.fillAmount = statsReader.GetStat("fitness") / 100f;
        musicalityFill.fillAmount = statsReader.GetStat("musicality") / 100f;
    }
}