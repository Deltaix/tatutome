using UnityEngine;

public class BedroomController : MonoBehaviour
{
    private void Start()
    {
        UIManager.Instance.LoadSceneUI("BedroomScene");
    }

    public void OnBedClick()
    {
        DialogueManager.Instance.StartNode("BedDialogue");
    }

    public void OnLaptopClick()
    {
        DialogueManager.Instance.StartNode("LaptopDialogue");
    }

    public void OnWindowClick()
    {
        DialogueManager.Instance.StartNode("WindowDialogue");
    }

    public void OnShelfClick()
    {
        DialogueManager.Instance.StartNode("ShelfDialogue");
    }

    public void OnSofaClick()
    {
        DialogueManager.Instance.StartNode("SofaDialogue");
    }

    public void OnMinigameClick()
    {
        GameManager.Instance.LoadMinigame();
    }
}
