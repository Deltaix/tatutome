using UnityEngine;
using UnityEngine.UI;

public class AnimatedUIController : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private Button openButton;

    [Header("Animator")]
    [SerializeField]
    private string enableParameter = "Enable";

    public void Open(string parameter)
    {
        animator.SetBool(parameter, true);

        if (openButton != null)
            openButton.interactable = false;
    }

    public void Close(string parameter)
    {
        animator.SetBool(parameter, false);

        if (openButton != null)
            openButton.interactable = true;
    }

    public void Open()
    {
        animator.SetBool(enableParameter, true);

        if (openButton != null)
            openButton.interactable = false;
    }

    public void Close()
    {
        animator.SetBool(enableParameter, false);

        if (openButton != null)
            openButton.interactable = true;
    }

    public void SetBool(string parameter, bool boolValue)
    {
        animator.SetBool(parameter, boolValue);
        if (openButton != null)
            openButton.interactable = !boolValue;
    }
}
