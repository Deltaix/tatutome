using UnityEngine;
using Yarn.Unity;

public class DialogueManager : MonoBehaviour
{
    private DialogueRunner dialogueRunner;
    public static DialogueManager Instance;

    void Awake()
    {
        Instance = this;
        dialogueRunner = GetComponent<DialogueRunner>();
        DontDestroyOnLoad(this);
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
    public static void EndDay()
    {
        GameManager.Instance.EndDay();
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
        UIManager.Instance.SetUIInteractable(true);
    }

    private void OnNodeStart(string nodeName)
    {
        UIManager.Instance.SetUIInteractable(false);
    }
}
