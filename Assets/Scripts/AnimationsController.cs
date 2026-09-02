using UnityEngine;

public class AnimationsController : MonoBehaviour
{
    [SerializeField]
    private AnimatedUIController dayCorner;

    [SerializeField]
    private AnimatedUIController phoneCorner;

    public void ShowUI(bool show)
    {
        DayCornerHide(show);
        PhoneCornerEnable(show);
    }

    private void DayCornerHide(bool show)
    {
        dayCorner.SetBool(Utils.Animations.HIDE, show);
    }

    private void PhoneCornerEnable(bool show)
    {
        phoneCorner.SetBool(Utils.Animations.HIDE, show);
    }
}
