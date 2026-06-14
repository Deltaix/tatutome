using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private Canvas canvas;

    [SerializeField]
    private CanvasGroup globalCanvasGroup;
    private CanvasGroup currentSceneCanvasGroup;

    [SerializeField]
    private Animator transition;
    private GameObject currentUI;
    public static UIManager Instance;

    [SerializeField]
    private Image characterImageHolder;

    [SerializeField]
    private Animator characterAnimator;

    // TODO: change to const array in single class
    [System.Serializable]
    public struct CharacterSpriteMap
    {
        public string characterName;
        public Sprite characterSprite;
    }

    public List<CharacterSpriteMap> characterSprites;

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

        ClearOldSceneUI();

        switch (sceneName)
        {
            case "BedroomScene":
                LoadBedroomSceneUI();
                // LoadPhoneUI();
                break;
            case "MinigameScene":
                LoadMinigameSceneUI();
                break;
        }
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
        GameManager.Instance.AddButtonToScene(phoneButton);
        phoneButton.gameObject.SetActive(false);
        Button mapsButton = GameObject.Find("MapsButton")?.GetComponent<Button>();
        mapsButton.onClick.AddListener(OnMapsClick);
    }

    private void LoadBedroomSceneUI()
    {
        // HookBedroomButtons();
        UpdateDayCounter();
    }

    private void LoadMinigameSceneUI()
    {
        // HookMinigameButtons();
    }

    private void HookBedroomButtons()
    {
        Button nextDayButton = GameObject.Find("NextDayButton")?.GetComponent<Button>();
        Button laptopButton = GameObject.Find("LaptopButton")?.GetComponent<Button>();
        Button windowButton = GameObject.Find("WindowButton")?.GetComponent<Button>();
        Button shelfButton = GameObject.Find("ShelfButton")?.GetComponent<Button>();
        Button sofaButton = GameObject.Find("SofaButton")?.GetComponent<Button>();
        Button minigameButton = GameObject.Find("MinigameButton")?.GetComponent<Button>();

        if (
            nextDayButton == null
            || laptopButton == null
            || windowButton == null
            || shelfButton == null
            || sofaButton == null
            || minigameButton == null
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
            minigameButton.onClick.AddListener(bedroomController.OnMinigameClick);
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
            && dayCounterObject.TryGetComponent(out TMP_Text tmpTextComponent)
        )
        {
            tmpTextComponent.text = "Day " + GameManager.Instance.GetCurrentDay();
        }
    }

    public async Awaitable PlayTransition(bool fadeIn)
    {
        transition.SetTrigger(fadeIn ? "Start" : "End");

        await Awaitable.WaitForSecondsAsync(1.5f);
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

    private void ClearOldSceneUI()
    {
        foreach (Transform child in canvas.transform)
        {
            if (child.gameObject.name.Contains("UIPrefab"))
            {
                Destroy(child.gameObject);
            }
        }
    }

    public void RegisterSceneCanvas(CanvasGroup sceneCanvasGroup)
    {
        Debug.Log("registering... " + sceneCanvasGroup.name);
        currentSceneCanvasGroup = sceneCanvasGroup;
    }

    public void SetUIInteractable(bool isInteractable)
    {
        Debug.Log("setting UI to " + isInteractable);
        Debug.Log("globalCanvas: " + globalCanvasGroup.name);
        Debug.Log("currentCanvas: " + currentSceneCanvasGroup?.name);
        if (globalCanvasGroup != null)
        {
            globalCanvasGroup.alpha = isInteractable ? 1 : 0;
            globalCanvasGroup.interactable = isInteractable;
            globalCanvasGroup.blocksRaycasts = isInteractable;
        }

        if (currentSceneCanvasGroup != null)
        {
            currentSceneCanvasGroup.alpha = isInteractable ? 1 : 0;
            currentSceneCanvasGroup.interactable = isInteractable;
            currentSceneCanvasGroup.blocksRaycasts = isInteractable;
        }
    }

    public void ShowCharacter(string name, bool isEntering)
    {
        if (isEntering)
        {
            Sprite foundSprite = characterSprites
                .Find(x => x.characterName.ToLower() == name.ToLower())
                .characterSprite;

            if (foundSprite != null)
            {
                characterImageHolder.sprite = foundSprite;

                characterAnimator.Play("Fade In");
            }
            else
            {
                Debug.LogError($"Sprite for character '{name}' not found.");
            }
        }
        else
        {
            characterAnimator.Play("Fade Out");
        }
    }
}
