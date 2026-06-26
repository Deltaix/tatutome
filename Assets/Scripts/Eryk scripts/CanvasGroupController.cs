using UnityEngine;

public class CanvasGroupController : MonoBehaviour
{
    [Header("Canvas Group 1")]
    [SerializeField] private CanvasGroup target1;

    [Header("Canvas Group 2")]
    [SerializeField] private CanvasGroup target2;

    public void Show()
    {
        SetVisible(target1, true);
    }

    public void Hide()
    {
        SetVisible(target1, false);
    }

    public void Show1()
    {
        SetVisible(target2, true);
    }

    public void Hide1()
    {
        SetVisible(target2, false);
    }

    private void SetVisible(CanvasGroup canvasGroup, bool visible)
    {
        if (canvasGroup == null)
            return;

        canvasGroup.alpha = visible ? 1f : 0f;
        canvasGroup.interactable = visible;
        canvasGroup.blocksRaycasts = visible;
    }
}