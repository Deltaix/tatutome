using UnityEngine;
using Yarn.Unity;
using UnityEngine.UI;

public class BedroomController : MonoBehaviour
{
    public static BedroomController Instance { get; private set; }

    [SerializeField]
    private Image background;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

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

    [YarnCommand("change_background")]
    public static void StaticChangeBackground(string backgroundName)
    {
        if (Instance != null)
            Instance.ChangeBackground(backgroundName);
    }

    private void ChangeBackground(string backgroundName)
    {
        Sprite sprite = Resources.Load<Sprite>($"Backgrounds/{backgroundName}");
        background.sprite = sprite;
        background.transform.SetAsFirstSibling();
    }
}
