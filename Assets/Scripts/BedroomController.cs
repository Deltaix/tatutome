using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

// TODO: BedroomController? change name or move functionality to other class and erase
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
    private Image background;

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

    public async Awaitable ChangeBackground(string backgroundName)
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
