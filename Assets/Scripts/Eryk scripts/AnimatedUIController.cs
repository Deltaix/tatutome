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
}
