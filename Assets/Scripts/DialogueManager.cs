using UnityEditor;
using UnityEngine;
using Yarn.Unity;

public class DialogueManager : MonoBehaviour
{
    private static DialogueManager _instance;

    public static DialogueManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<DialogueManager>();
                if (_instance == null)
                {
                    GameObject singleton = new GameObject("DialogueManager");
                    _instance = singleton.AddComponent<DialogueManager>();
                }
            }
            return _instance;
        }
    }
    private DialogueRunner dialogueRunner;
    private string notification;

    void Awake()
    {
        DontDestroyOnLoad(this);
        InitializeVariables();
    }

    // TODO: should delete start?
    void Start() { }

    private void InitializeVariables()
    {
        dialogueRunner = GetComponent<DialogueRunner>();
        notification = "";
    }

    public async void StartNode(string nodeName)
    {
        if (dialogueRunner.YarnProject == null)
        {
            Debug.LogError("No Yarn Project loaded.");
            return;
        }

        await dialogueRunner.StartDialogue(nodeName);
    }

    [YarnCommand("end_day")]
    public void EndDay()
    {
        GameManager.Instance.EndDay();
    }

    [YarnCommand("enter_character")]
    public void EnterCharacter(string characterName)
    {
        UIManager.Instance.ShowCharacter(characterName, true);
    }

    [YarnCommand("exit_character")]
    public void ExitCharacter(string characterName)
    {
        UIManager.Instance.ShowCharacter(characterName, false);
    }

    [YarnCommand("add_notification")]
    public void AddNotification(string notificationName)
    {
        notification = notificationName;
        Debug.Log("new notification: " + notification);
        bool showNotification = notification != "";
        UIManager.Instance.ShowNotificationIcon(showNotification);
    }

    [YarnCommand("unlock")]
    public void Unlock(string place)
    {
        UIManager.Instance.UnlockPlace(place);
    }

    [YarnCommand("start_night")]
    public void StartNight()
    {
        GameManager.Instance.StartNight();
    }

    [YarnCommand("tutorial_read")]
    public void TutorialRead()
    {
        GameManager.Instance.SetTutorialRead(true);
    }

    [YarnCommand("toggle_night")]
    public void ToggleNight(string location)
    {
        UIManager.Instance.ToggleTime(location, false);
    }

    [YarnCommand("toggle_day")]
    public void ToggleDay(string location)
    {
        UIManager.Instance.ToggleTime(location, true);
    }

    [YarnCommand("close_game")]
    public void CloseGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    [YarnCommand("open_phone")]
    public void OpenPhone()
    {
        UIManager.Instance.ShowPhone(true);
        GameObject.Find("Sound").GetComponent<AnimatedUIController>().Open();
    }

    [YarnCommand("change_song")]
    public void ChangeSong(string newSong)
    {
        GameObject.Find("AudioManager").GetComponent<AudioMixerController>().ChangeClip(newSong);
    }

    [YarnCommand("show_final_button")]
    public void ShowFinalButton()
    {
        UIManager.Instance.ShowFinalButton();
    }

    private void OnEnable()
    {
        dialogueRunner.onNodeComplete.AddListener(OnNodeComplete);
        dialogueRunner.onNodeStart.AddListener(OnNodeStart);
    }

    private void OnDisable()
    {
        dialogueRunner.onNodeComplete.RemoveListener(OnNodeComplete);
        dialogueRunner.onNodeStart.RemoveListener(OnNodeStart);
    }

    private void OnNodeComplete(string nodeName)
    {
        if (nodeName == notification)
        {
            notification = "";
            if (nodeName != "CoffeeShopOpeningNotification")
            {
                UIManager.Instance.ShowPhone(true);
            }
        }

        if (nodeName != "tutorialcafe" || nodeName != "exit_game")
        {
            // UIManager.Instance.SetUIInteractable(true);
            UIManager.Instance.HideDayCorner(false);
            UIManager.Instance.ToggleCorner(false);
        }

        if (nodeName == "exit_game")
        {
            UIManager.Instance.ToggleCorner(true);
        }

        if (nodeName == "notificacion_DIA4")
        {
            UIManager.Instance.ShowPhone(true);
        }

        if (nodeName == "elputodelex")
        {
            UIManager.Instance.ToggleComplementaryUI(false);
        }

        UIManager.Instance.ToggleTextCanvas(false);
    }

    private void OnNodeStart(string nodeName)
    {
        // UIManager.Instance.SetUIInteractable(false);
        if (nodeName != "exit_game")
        {
            UIManager.Instance.HideDayCorner(true);
            UIManager.Instance.ToggleCorner(true);
        }

        UIManager.Instance.ToggleTextCanvas(true);
    }

    public void ReadNotification()
    {
        if (notification != "")
        {
            UIManager.Instance.ShowPhone(false);
            GameObject.Find("Sound").GetComponent<AnimatedUIController>().Close();
            StartNode(notification);
            AddNotification("");
        }
    }
}
