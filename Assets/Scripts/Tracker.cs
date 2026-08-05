using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem; // Make sure to add this at the top!

public class RaycastDebugger : MonoBehaviour
{
    void Update()
    {
        // New Input System way to get the mouse position
        if (Pointer.current == null)
            return;
        Vector2 mousePosition = Pointer.current.position.ReadValue();

        // Check if the mouse is currently over a UI element
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = mousePosition,
            };

            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);

            if (results.Count > 0)
            {
                Debug.Log(
                    "MOUSE IS HOVERING OVER: " + results[0].gameObject.name,
                    results[0].gameObject
                );
            }
        }
    }
}
