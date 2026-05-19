using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private string positionName;

    [SerializeField]
    MinigameController controller;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        positionName = "";
    }

    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D col)
    {
        positionName = col.gameObject.name;
        Debug.Log(positionName);
        controller.ChangePosition(positionName);
    }

    void OnTriggerExit2D(Collider2D col)
    {
        positionName = "";
        controller.ChangePosition(positionName);
    }
}
