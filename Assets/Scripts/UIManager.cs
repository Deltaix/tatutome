using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private Canvas canvas;

    [SerializeField]
    private Animator transition;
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

        LoadPhoneUI();
    }

    private void LoadPhoneUI()
    {
        GameObject phoneUIPrefab = Resources.Load<GameObject>("UI/PhoneUIPrefab");
        if (phoneUIPrefab == null)
        {
            Debug.LogError("Phone button prefab not found");
            return;
        }
        currentUI = Instantiate(phoneUIPrefab);
        currentUI.transform.SetParent(canvas.transform, false);

        Button phoneButton = GameObject.Find("PhoneButton")?.GetComponent<Button>();
        phoneButton.onClick.AddListener(OnPhoneClick);
        Button mapsButton = GameObject.Find("MapsButton")?.GetComponent<Button>();
        mapsButton.onClick.AddListener(OnMapsClick);
    }

    private void LoadBedroomSceneUI()
    {
        HookBedroomButtons();
        UpdateDayCounter();
    }

    private void HookBedroomButtons()
    {
        Button nextDayButton = GameObject.Find("NextDayButton")?.GetComponent<Button>();
        Button laptopButton = GameObject.Find("LaptopButton")?.GetComponent<Button>();
        Button windowButton = GameObject.Find("WindowButton")?.GetComponent<Button>();
        Button shelfButton = GameObject.Find("ShelfButton")?.GetComponent<Button>();
        Button sofaButton = GameObject.Find("SofaButton")?.GetComponent<Button>();

        if (
            nextDayButton == null
            || laptopButton == null
            || windowButton == null
            || shelfButton == null
            || sofaButton == null
        )
        {
            Debug.LogError("Some button not found");
        }

        BedroomController bedroomController = GameObject
            .Find("BedroomController")
            ?.GetComponent<BedroomController>();
        if (bedroomController != null)
        {
            nextDayButton.onClick.AddListener(bedroomController.OnBedClick);
            laptopButton.onClick.AddListener(bedroomController.OnLaptopClick);
            windowButton.onClick.AddListener(bedroomController.OnWindowClick);
            shelfButton.onClick.AddListener(bedroomController.OnShelfClick);
            sofaButton.onClick.AddListener(bedroomController.OnSofaClick);
        }
        else
        {
            Debug.LogError("BedroomController not found");
        }
    }

    public void UpdateDayCounter()
    {
        GameObject dayCounterObject = GameObject.Find("DayCounter");
        if (
            dayCounterObject != null
            && dayCounterObject.TryGetComponent<TMP_Text>(out TMP_Text tmpTextComponent)
        )
        {
            tmpTextComponent.text = "Day " + GameManager.Instance.GetCurrentDay();
        }
    }

    public IEnumerator PlayTransition(bool fadeIn)
    {
        if (fadeIn)
            transition.SetTrigger("Start");
        else
            transition.SetTrigger("End");

        yield return new WaitForSeconds(1.5f);
    }

    private void OnPhoneClick()
    {
        GameObject phone = GameObject.Find("Phone");
        phone.GetComponent<OpenCloseWindow>().ToggleOpenClose();
    }

    private void OnMapsClick()
    {
        GameObject.Find("Map").GetComponent<Image>().enabled = true;
    }
}
