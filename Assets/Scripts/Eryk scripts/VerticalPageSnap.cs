using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class VerticalPageSnap : MonoBehaviour, IEndDragHandler
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private float snapSpeed = 8f;
    [SerializeField] private float threshold = 0.2f;

    private float targetPosition;
    private bool snapping;

    private void Start()
    {
        targetPosition = 1f;
    }

    private void Update()
    {
        if (!snapping) return;

        scrollRect.verticalNormalizedPosition =
            Mathf.Lerp(
                scrollRect.verticalNormalizedPosition,
                targetPosition,
                Time.deltaTime * snapSpeed);

        if (Mathf.Abs(scrollRect.verticalNormalizedPosition - targetPosition) < 0.001f)
        {
            scrollRect.verticalNormalizedPosition = targetPosition;
            snapping = false;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        float current = scrollRect.verticalNormalizedPosition;

        if (targetPosition == 1f)
        {
            if (current < 1f - threshold)
                targetPosition = 0f;
            else
                targetPosition = 1f;
        }
        else
        {
            if (current > threshold)
                targetPosition = 1f;
            else
                targetPosition = 0f;
        }

        snapping = true;
    }
}