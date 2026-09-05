using UnityEngine;
using UnityEngine.UI;

public class StatsUI : MonoBehaviour
{
    [SerializeField]
    private StatsReader statsReader;

    [Header("Stat Bars")]
    [SerializeField]
    private Image diligenceFill;

    [SerializeField]
    private Image sociabilityFill;

    [SerializeField]
    private Image charmFill;

    [SerializeField]
    private Image gentlenessFill;

    [SerializeField]
    private Image innocenceFill;

    [SerializeField]
    private Image techFill;

    [SerializeField]
    private Image artistryFill;

    [SerializeField]
    private Image booksmartFill;

    [SerializeField]
    private Image fitnessFill;

    [SerializeField]
    private Image musicalityFill;

    public void Refresh()
    {
        diligenceFill.fillAmount =
            StatsManager.Instance.GetCurrentValue(Utils.PERSONALITY_DILIGENCE) / 100f;
        sociabilityFill.fillAmount =
            StatsManager.Instance.GetCurrentValue(Utils.PERSONALITY_SOCIABILITY) / 100f;
        charmFill.fillAmount =
            StatsManager.Instance.GetCurrentValue(Utils.PERSONALITY_CHARM) / 100f;
        gentlenessFill.fillAmount =
            StatsManager.Instance.GetCurrentValue(Utils.PERSONALITY_GENTLENESS) / 100f;
        innocenceFill.fillAmount =
            StatsManager.Instance.GetCurrentValue(Utils.PERSONALITY_INNOCENCE) / 100f;

        techFill.fillAmount = StatsManager.Instance.GetCurrentValue(Utils.SKILL_TECH) / 100f;
        artistryFill.fillAmount =
            StatsManager.Instance.GetCurrentValue(Utils.SKILL_ARTISTRY) / 100f;
        booksmartFill.fillAmount =
            StatsManager.Instance.GetCurrentValue(Utils.SKILL_BOOKSMART) / 100f;
        fitnessFill.fillAmount = StatsManager.Instance.GetCurrentValue(Utils.SKILL_FITNESS) / 100f;
        musicalityFill.fillAmount =
            StatsManager.Instance.GetCurrentValue(Utils.SKILL_MUSICALITY) / 100f;
    }
}
