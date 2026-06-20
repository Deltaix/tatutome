using UnityEngine;

public class TriggerFinder : MonoBehaviour
{
    private string positionName;

    MinigameController controller;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        positionName = "";
        controller = GameObject.Find("MinigameController").GetComponent<MinigameController>();
    }

    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D col)
    {
        positionName = col.gameObject.name;
        controller.ChangePosition(positionName);
    }

    void OnTriggerExit2D(Collider2D col)
    {
        positionName = "";
        controller.ChangePosition(positionName);
    }
}
