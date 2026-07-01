using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class HoverUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Label")]
    [SerializeField] private TMP_Text targetLabel;

    [TextArea]
    [SerializeField] private string hoverMessage;

    private string defaultMessage;

    [Header("Objects")]
    [SerializeField] private GameObject normalObject;
    [SerializeField] private GameObject hoverObject;

    private void Start()
    {
        if (targetLabel != null)
            defaultMessage = targetLabel.text;

        if (normalObject != null)
            normalObject.SetActive(true);

        if (hoverObject != null)
            hoverObject.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (targetLabel != null)
            targetLabel.text = hoverMessage;

        if (normalObject != null)
            normalObject.SetActive(false);

        if (hoverObject != null)
            hoverObject.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (targetLabel != null)
            targetLabel.text = defaultMessage;

        if (normalObject != null)
            normalObject.SetActive(true);

        if (hoverObject != null)
            hoverObject.SetActive(false);
    }
}