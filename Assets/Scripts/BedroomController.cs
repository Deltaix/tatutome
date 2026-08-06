using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class BedroomController : MonoBehaviour
{
    public static BedroomController Instance { get; private set; }

    [SerializeField]
    private Image background;

    [SerializeField]
    private List<Button> buttons;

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

    [YarnCommand("change_background")]
    public static async Awaitable StaticChangeBackground(string backgroundName)
    {
        if (Instance != null)
            await Instance.ChangeBackground(backgroundName);
    }

    private async Awaitable ChangeBackground(string backgroundName)
    {
        string backgroundResource = backgroundName;
        bool isDay = GameManager.Instance.IsDay();

        if (
            backgroundName == "Bathroom"
            || backgroundName == "Kitchen"
            || backgroundName == "Bedroom"
            || backgroundName == "Park"
            || backgroundName == "Street"
        )
        {
            backgroundResource += isDay ? "Day" : "Night";
            backgroundResource += "_bg";
        }
        else if (backgroundName == "Black")
        {
            backgroundResource += "Background";
        }
        else
        {
            backgroundResource += "_bg";
        }
        await UIManager.Instance.PlayTransition(true);
        UIManager.Instance.ShowIconTime(GameManager.Instance.GetCurrentTime());
        SetBackground(backgroundResource);
        await UIManager.Instance.PlayTransition(false);
    }

    public void SetBackground(string backgroundResource)
    {
        Sprite sprite = Resources.Load<Sprite>($"Backgrounds/{backgroundResource}");
        background.sprite = sprite;
        background.transform.SetAsFirstSibling();
    }

    public List<Button> GetButtons()
    {
        return buttons;
    }
}
