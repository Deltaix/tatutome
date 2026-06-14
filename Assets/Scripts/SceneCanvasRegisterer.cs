using UnityEngine;

// Ensure this script is placed on the "Interaction Container" GameObject
[RequireComponent(typeof(CanvasGroup))]
public class SceneCanvasRegisterer : MonoBehaviour
{
    private void Start()
    {
        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();

        if (UIManager.Instance != null && canvasGroup != null)
        {
            UIManager.Instance.RegisterSceneCanvas(canvasGroup);
        }
    }
}
