using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

// TODO: BedroomController? change name or move functionality to other class and erase
// TODO: Remove BedroomBackground in BedroomScene
public class BedroomController : MonoBehaviour
{
    private static BedroomController _instance;

    public static BedroomController Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<BedroomController>();
                if (_instance == null)
                {
                    GameObject singleton = new GameObject("BedroomController");
                    _instance = singleton.AddComponent<BedroomController>();
                }
            }
            return _instance;
        }
    }

    [SerializeField]
    private List<Button> buttons;

    private void Start()
    {
        UIManager.Instance.LoadSceneUI("BedroomScene");
        GameManager.Instance.AddButtonsToScene(buttons);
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

    public List<Button> GetButtons()
    {
        return buttons;
    }
}
