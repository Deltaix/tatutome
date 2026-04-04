using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private Canvas canvas;
    private GameObject currentUI;
    public static UIManager Instance;

    void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(this);
    }

    public void LoadSceneUI(string sceneName)
    {
        if (canvas == null)
        {
            Debug.LogError("No canvas found.");
            return;
        }

        GameObject uiPrefab = Resources.Load<GameObject>($"UI/{sceneName}UIPrefab");

        if (uiPrefab == null)
        {
            Debug.LogError($"Invalid name, no prefab called {sceneName}UIPrefab found");
            return;
        }

        currentUI = Instantiate(uiPrefab, canvas.transform);
        currentUI.transform.SetAsFirstSibling();
        
        switch (sceneName)
        {
            case "BedroomScene":
                LoadBedroomSceneUI();
                break;
        }        
    }

    private void LoadBedroomSceneUI()
    {
        HookBedroomButtons();
        UpdateDayCounter();
    }

    private void HookBedroomButtons()
    {
        Button nextDayButton = GameObject.Find("NextDayButton")?.GetComponent<Button>();
        if (nextDayButton == null)
        {
            Debug.LogError("NextDayButton not found");
        }
        BedroomController bedroomController = GameObject.Find("BedroomController")?.GetComponent<BedroomController>();
        if (bedroomController != null)
        {
            nextDayButton.onClick.AddListener(bedroomController.OnBedClick);
        }
        else
        {
            Debug.LogError("BedroomController not found");
        }
    }
    
    public void UpdateDayCounter()
    {
        GameObject dayCounterObject = GameObject.Find("DayCounter");
        if (dayCounterObject != null && dayCounterObject.TryGetComponent<TMP_Text>(out TMP_Text tmpTextComponent))
        {
            tmpTextComponent.text = "Day " + GameManager.Instance.GetCurrentDay();
        }
    }
}
