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

    private Utils.MapSource mapSource;

    public void ShowUI(bool show)
    {
        Animate(dayCorner, Utils.Animations.HIDE, show);
        Animate(phoneCorner, Utils.Animations.HIDE, show);
    }

    public void OnPhoneIconClick()
    {
        Animate(phoneCorner, Utils.Animations.HIDE, true);
        Animate(dayCorner, Utils.Animations.INCREASE, true);
        Animate(phone, Utils.Animations.ENABLE, true);
        Animate(soundBars, Utils.Animations.ENABLE, true);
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
            Animate(dayCorner, Utils.Animations.MAP, false);
            Animate(dayCorner, Utils.Animations.INCREASE, true);
            Animate(map, Utils.Animations.OPEN, false);
            Animate(phone, Utils.Animations.ENABLE, true);
            Animate(soundBars, Utils.Animations.ENABLE, true);
        }
    }

    private void Animate(Animator animator, string parameter, bool show)
    {
        animator.SetBool(parameter, show);
    }
}
