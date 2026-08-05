using UnityEngine;
using UnityEngine.EventSystems;

public class UIHoverAnimation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Animator animator;

    [Header("Nombres de los estados")]
    [SerializeField] private string idleState = "Idle";
    [SerializeField] private string hoverState = "Hover";

    public void OnPointerEnter(PointerEventData eventData)
    {
        animator.Play(hoverState);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        animator.Play(idleState);
    }
}