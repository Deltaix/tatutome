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

    private void Animate(Animator animator, string parameter, bool show)
    {
        animator.SetBool(parameter, show);
    }
}
