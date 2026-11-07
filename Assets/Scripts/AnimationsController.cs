using UnityEngine;

public class AnimationsController : MonoBehaviour
{
    [SerializeField]
    private Animator dayCorner;

    [SerializeField]
    private Animator phoneCorner;

    [SerializeField]
    private Animator phone;

    [SerializeField]
    private Animator soundBars;

    [SerializeField]
    private Animator map;

    [SerializeField]
    private Animator stats;

    private Utils.MapSource mapSource;

    public void NodeStart()
    {
        HideEverything();
    }

    public void NodeEnd(string tag)
    {
        if (tag == Utils.Tags.CLOSE_TO_PHONE)
        {
            Animate(dayCorner, Utils.Animations.HIDE, false);
            OnPhoneIconClick();
        }
        else
        {
            Animate(phoneCorner, Utils.Animations.HIDE, false);
            Animate(dayCorner, Utils.Animations.HIDE, false);
        }
    }

    public void EndDay()
    {
        HideEverything();
    }

    public void OnPhoneIconClick()
    {
        Animate(phoneCorner, Utils.Animations.HIDE, true);
        Animate(dayCorner, Utils.Animations.INCREASE, true);
        Animate(phone, Utils.Animations.ENABLE, true);
        Animate(soundBars, Utils.Animations.ENABLE, true);
    }

    public void OnPhoneCloseClick()
    {
        Animate(phoneCorner, Utils.Animations.HIDE, false);
        Animate(dayCorner, Utils.Animations.INCREASE, false);
        Animate(phone, Utils.Animations.ENABLE, false);
        Animate(soundBars, Utils.Animations.ENABLE, false);
        Animate(stats, Utils.Animations.OPEN, false);
    }

    public void OnStatsWidgetClick()
    {
        Animate(stats, Utils.Animations.OPEN, true);
    }

    public void OnStatsWidgetClose()
    {
        Animate(stats, Utils.Animations.OPEN, false);
    }

    public void NotificationStart()
    {
        Animate(phone, Utils.Animations.ENABLE, false);
        Animate(soundBars, Utils.Animations.ENABLE, false);
        Animate(dayCorner, Utils.Animations.INCREASE, false);
        Animate(dayCorner, Utils.Animations.HIDE, true);
    }

    public void OnMapIconClick()
    {
        Animate(phoneCorner, Utils.Animations.MAP, true);
        Animate(dayCorner, Utils.Animations.MAP, true);
        Animate(map, Utils.Animations.OPEN, true);
        mapSource = Utils.MapSource.Main;
    }

    public void OnPhoneMapClick()
    {
        Animate(phoneCorner, Utils.Animations.MAP, true);
        Animate(phoneCorner, Utils.Animations.HIDE, false);
        Animate(dayCorner, Utils.Animations.MAP, true);
        Animate(dayCorner, Utils.Animations.INCREASE, false);
        Animate(map, Utils.Animations.OPEN, true);
        Animate(phone, Utils.Animations.ENABLE, false);
        Animate(soundBars, Utils.Animations.ENABLE, false);
        mapSource = Utils.MapSource.Phone;
    }

    public void OnCloseMapClick()
    {
        if (mapSource == Utils.MapSource.Main)
        {
            Animate(phoneCorner, Utils.Animations.MAP, false);
            Animate(dayCorner, Utils.Animations.MAP, false);
            Animate(map, Utils.Animations.OPEN, false);
        }
        else
        {
            Animate(phoneCorner, Utils.Animations.MAP, false);
            Animate(phoneCorner, Utils.Animations.HIDE, true);
            Animate(dayCorner, Utils.Animations.MAP, false);
            Animate(dayCorner, Utils.Animations.INCREASE, true);
            Animate(map, Utils.Animations.OPEN, false);
            Animate(phone, Utils.Animations.ENABLE, true);
            Animate(soundBars, Utils.Animations.ENABLE, true);
        }
    }

    private void HideEverything()
    {
        Animate(phoneCorner, Utils.Animations.MAP, false);
        Animate(phoneCorner, Utils.Animations.HIDE, true);

        Animate(dayCorner, Utils.Animations.MAP, false);
        Animate(dayCorner, Utils.Animations.INCREASE, false);
        Animate(dayCorner, Utils.Animations.HIDE, true);

        Animate(phone, Utils.Animations.ENABLE, false);

        Animate(map, Utils.Animations.OPEN, false);

        Animate(soundBars, Utils.Animations.ENABLE, false);

        Animate(stats, Utils.Animations.OPEN, false);
    }

    private void Animate(Animator animator, string parameter, bool show)
    {
        animator.SetBool(parameter, show);
    }
}
