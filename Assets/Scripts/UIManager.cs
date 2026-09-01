using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Backgrounds")]
    [SerializeField]
    private BackgroundData backgroundsDatabase;

    [SerializeField]
    private Image backgroundImageRenderer;

    [Header("Characters")]
    [SerializeField]
    private CharacterData characterDatabase;

    [SerializeField]
    private Image characterImageRenderer;

    [SerializeField]
    private Animator characterAnimator;

    [SerializeField]
    private Canvas canvas;

    [SerializeField]
    private CanvasGroup globalCanvasGroup;
    private CanvasGroup currentSceneCanvasGroup;

    [SerializeField]
    private Animator transition;
    private GameObject currentUI;

    [System.Serializable]
    public class MapLocation
    {
        public string locationName;
        public Button mapButton;
        public Button phoneButton;
        public bool availableAtDay;
        public bool availableAtNight;
    }

    public List<MapLocation> locations;

    private HashSet<string> unlockedLocations = new HashSet<string>();

    [SerializeField]
    private AnimatedUIController hideDayCornerController;

    [SerializeField]
    private CanvasGroup complementaryUI;

    [SerializeField]
    private Image chatNotifIcon;

    [SerializeField]
    private Image notifMovil;

    [SerializeField]
    private CanvasGroup textCanvas;

    [SerializeField]
    private CanvasGroup finalButtonCanvas;

    // Rework starts here
    private HashSet<string> timeBasedBackgrounds;

    private Image dayIcon;
    private Image nightIcon;

    private Dictionary<string, Sprite> backgroundsByName;
    private Dictionary<string, Sprite> charactersByName;

    private static UIManager _instance;

    public static UIManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<UIManager>();
                if (_instance == null)
                {
                    GameObject singleton = new GameObject("UIManager");
                    _instance = singleton.AddComponent<UIManager>();
                }
            }
            return _instance;
        }
    }

    void Awake()
    {
        DontDestroyOnLoad(this);
    }

    void Start()
    {
        InitializeVariables();
        InitializeBackgrounds();
        InitializeCharacters();
        InitializeTimeBasedBackgrounds();
    }

    private void InitializeVariables()
    {
        timeBasedBackgrounds = new HashSet<string>();
        dayIcon = GameObject.Find("Day Icon").GetComponent<Image>();
        nightIcon = GameObject.Find("Night Icon").GetComponent<Image>();
        backgroundsByName = new Dictionary<string, Sprite>();
        charactersByName = new Dictionary<string, Sprite>();
    }

    private void InitializeBackgrounds()
    {
        if (backgroundsDatabase != null && backgroundsDatabase.backgrounds != null)
        {
            foreach (BackgroundData.BackgroundEntry entry in backgroundsDatabase.backgrounds)
            {
                backgroundsByName.Add(entry.backgroundName, entry.sprite);
            }
        }
    }

    // TODO: This could be "per-scene" to keep memory low aka only load the characters that are going to appear
    // but its more like for the future when we have expressions
    private void InitializeCharacters()
    {
        if (characterDatabase != null && characterDatabase.characters != null)
        {
            foreach (CharacterData.CharacterEntry entry in characterDatabase.characters)
            {
                charactersByName.Add(entry.characterName, entry.sprite);
            }
        }
    }

    private void InitializeTimeBasedBackgrounds()
    {
        timeBasedBackgrounds.Add(Utils.Locations.BATHROOM);
        timeBasedBackgrounds.Add(Utils.Locations.BEDROOM);
        timeBasedBackgrounds.Add(Utils.Locations.KITCHEN);
        timeBasedBackgrounds.Add(Utils.Locations.PARK);
        timeBasedBackgrounds.Add(Utils.Locations.STREET);
    }

    public async Awaitable LoadScene(string sceneName)
    {
        if (SceneManager.GetActiveScene().name != sceneName)
        {
            await PlayTransition(true, 1.5f);
            SceneManager.LoadScene(sceneName);

            switch (sceneName)
            {
                case Utils.BEDROOM_SCENE:
                    ToggleComplementaryUI(true);
                    UpdateWeekdayText();
                    break;
                /*
                case Utils.MINIGAME_SCENE:
                    LoadMinigameSceneUI();
                    ToggleComplementaryUI(false);
                    break;
                */
            }

            await PlayTransition(false, 1.5f);
        }
        else
        {
            Debug.LogWarning("Scene already loaded!");
        }
    }

    // TODO: Legacy, might delete later
    public void LoadSceneUI(string sceneName)
    {
        if (canvas == null)
        {
            Debug.LogError("No canvas found.");
            return;
        }

        // ClearOldSceneUI();

        switch (sceneName)
        {
            case Utils.BEDROOM_SCENE:
                // LoadBedroomSceneUI();
                // LoadPhoneUI();
                ToggleComplementaryUI(true);
                break;
            case Utils.MINIGAME_SCENE:
                LoadMinigameSceneUI();
                ToggleComplementaryUI(false);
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
        UpdateWeekdayText();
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

    public void UpdateWeekdayText()
    {
        GameObject dayCounterObject = GameObject.Find("WeekdayText");
        if (
            dayCounterObject != null
            && dayCounterObject.TryGetComponent(out TMP_Text tmpTextComponent)
        )
        {
            tmpTextComponent.text = Utils.GetWeekdayName(GameManager.Instance.GetCurrentWeekday());
        }
    }

    public async Awaitable PlayTransition(bool fadeIn, float duration)
    {
        transition.Play(fadeIn ? Utils.Animations.CROSSFADE_IN : Utils.Animations.CROSSFADE_OUT);
        await Awaitable.WaitForSecondsAsync(duration);
    }

    public void UpdateNotificationIcon()
    {
        if (PhoneManager.Instance.HasUnreadNotifications())
        {
            ShowNotificationIcon(true);
        }
    }

    public void OnPhoneClick()
    {
        GameObject phone = GameObject.Find("Phone");
        phone.GetComponent<OpenCloseWindow>().ToggleOpenClose();
    }

    public void OnSettingsClick()
    {
        DialogueManager.Instance.StartNode("exit_game");
    }

    public void ClosePhone()
    {
        GameObject phone = GameObject.Find("PhoneMain");
        phone.GetComponent<AnimatedUIController>().Close();
    }

    public void ToggleCorner(bool shown)
    {
        GameObject rightCorner = GameObject.Find("BG Detail R");
        AnimatedUIController uiController = rightCorner.GetComponent<AnimatedUIController>();

        if (shown)
        {
            uiController.Open();
        }
        else
        {
            uiController.Close();
        }
    }

    public void OnMapsClick()
    {
        RefreshMap();
        /*
        CanvasGroup mapCanvasGroup = GameObject.Find("Map").GetComponent<CanvasGroup>();
        mapCanvasGroup.alpha = 1;
        mapCanvasGroup.interactable = true;
        mapCanvasGroup.blocksRaycasts = true;
        */
    }

    public void OnCloseMapClick()
    {
        AnimatedUIController mapButtonAnimator = GameObject
            .Find("Map Button")
            .GetComponent<AnimatedUIController>();
        AnimatedUIController mapPhoneAnimator = GameObject
            .Find("Map Phone")
            .GetComponent<AnimatedUIController>();

        mapButtonAnimator.Close();
        mapPhoneAnimator.Close();
    }

    public void OnMsgClick()
    {
        DialogueManager.Instance.ReadNotification();
    }

    public async void OnCoffeeShopClick()
    {
        await GameManager.Instance.LoadMinigame();
        if (!GameManager.Instance.IsTutorialRead())
        {
            DialogueManager.Instance.StartNode("tutorialcafe");
        }
    }

    public async void OnParkClick()
    {
        await ChangeBackground(Utils.Locations.PARK);
        if (GameManager.Instance.GetCurrentDay() == 3)
        {
            DialogueManager.Instance.StartNode("bellamy");
        }
        else
        {
            DialogueManager.Instance.StartNode("flavor_booksmart");
        }
    }

    public async void OnPubClick()
    {
        await ChangeBackground(Utils.Locations.PUB);
        if (GameManager.Instance.GetCurrentDay() == 4)
        {
            DialogueManager.Instance.StartNode("concierto");
        }
        else if (GameManager.Instance.GetCurrentDay() == 7)
        {
            DialogueManager.Instance.StartNode("Day7_escenafinal");
        }
        else
        {
            DialogueManager.Instance.StartNode("flavor_musicality");
        }
    }

    public async void OnGymClick()
    {
        await ChangeBackground(Utils.Locations.GYM);
        if (GameManager.Instance.GetCurrentDay() == 6)
        {
            DialogueManager.Instance.StartNode("Gym_Day6");
        }
        else
        {
            DialogueManager.Instance.StartNode("flavor_fitness");
        }
    }

    public async void OnStreetClick()
    {
        await ChangeBackground(Utils.Locations.STREET);
        if (GameManager.Instance.GetCurrentDay() == 5)
        {
            DialogueManager.Instance.StartNode("Street_Day5");
        }
        else
        {
            DialogueManager.Instance.StartNode("flavor_street");
        }
    }

    public void OnLocationSelected()
    {
        GameObject.Find("ExitMapButton").GetComponent<Button>().onClick.Invoke();
        GameObject.Find("CloseButton").GetComponent<Button>().onClick.Invoke();
    }

    private void LocationSelected()
    {
        OnCloseMapClick();
        ClosePhone();
        // SetUIInteractable(false);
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

        RegisterSceneCanvas(null);
    }

    public void RegisterSceneCanvas(CanvasGroup sceneCanvasGroup)
    {
        currentSceneCanvasGroup = sceneCanvasGroup;
    }

    public void SetUIInteractable(bool isInteractable)
    {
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

    public void SetGlobalUIInteractable(bool isInteractable)
    {
        if (globalCanvasGroup != null)
        {
            globalCanvasGroup.alpha = isInteractable ? 1 : 0;
            globalCanvasGroup.interactable = isInteractable;
            globalCanvasGroup.blocksRaycasts = isInteractable;
        }
    }

    public void ShowCharacter(string name, bool isEntering)
    {
        if (charactersByName.ContainsKey(name))
        {
            Sprite characterSprite = charactersByName[name];
            if (isEntering)
            {
                if (characterSprite != null)
                {
                    characterImageRenderer.sprite = characterSprite;
                    characterAnimator.Play(Utils.Animations.FADE_IN);
                }
            }
            else
            {
                characterAnimator.Play(Utils.Animations.FADE_OUT);
            }
        }
        else
        {
            Debug.LogError($"Sprite for character '{name}' not found.");
        }
    }

    public void UnlockPlace(string place)
    {
        unlockedLocations.Add(place);
    }

    public void ToggleTime(string place, bool isDay)
    {
        MapLocation foundLocation = new MapLocation();
        foreach (MapLocation location in locations)
        {
            if (location.locationName == place)
            {
                foundLocation = location;
                break;
            }
        }

        if (foundLocation != null)
        {
            if (isDay)
            {
                foundLocation.availableAtDay = !foundLocation.availableAtDay;
            }
            else
            {
                foundLocation.availableAtNight = !foundLocation.availableAtNight;
            }
        }
        else
        {
            Debug.LogWarning($"Location '{place}' was not found in the list!");
        }
    }

    private void RefreshMap()
    {
        bool isDaytime = GameManager.Instance.IsDay();

        foreach (MapLocation location in locations)
        {
            bool hasBeenUnlocked = unlockedLocations.Contains(location.locationName);
            bool isCorrectTime =
                (isDaytime && location.availableAtDay) || (!isDaytime && location.availableAtNight);
            bool shouldBeActive = hasBeenUnlocked && isCorrectTime;

            location.mapButton.gameObject.SetActive(hasBeenUnlocked && isCorrectTime);
            location.phoneButton.gameObject.SetActive(hasBeenUnlocked && isCorrectTime);

            Debug.Log(
                $"Location: {location.locationName} | Should be active: {shouldBeActive} | PhoneButton actual state: {location.phoneButton.gameObject.activeSelf}"
            );
        }
    }

    public void UpdateTimeIcon()
    {
        if (GameManager.Instance.GetCurrentTime() == Utils.Time.Day)
        {
            dayIcon.enabled = true;
            nightIcon.enabled = false;
        }
        else
        {
            dayIcon.enabled = false;
            nightIcon.enabled = true;
        }
    }

    public void ShowNotificationIcon(bool shown)
    {
        chatNotifIcon.enabled = shown;
        notifMovil.enabled = shown;
    }

    public void ShowPhone(bool shown)
    {
        AnimatedUIController phone = GameObject
            .Find("PhoneMain")
            .GetComponent<AnimatedUIController>();
        if (shown)
        {
            phone.Open();
        }
        else
        {
            phone.Close();
        }
    }

    public void ToggleDayCorner(bool shown)
    {
        AnimatedUIController dayCorner = GameObject
            .Find("BG Detail L")
            .GetComponent<AnimatedUIController>();

        if (shown)
        {
            dayCorner.Open();
        }
        else
        {
            dayCorner.Close();
        }
    }

    public void HideDayCorner(bool shown)
    {
        if (shown)
        {
            hideDayCornerController.Open("Hide");
        }
        else
        {
            hideDayCornerController.Close("Hide");
        }
    }

    public void ToggleComplementaryUI(bool shown)
    {
        complementaryUI.alpha = shown ? 1 : 0;
        complementaryUI.interactable = shown;
        complementaryUI.blocksRaycasts = shown;
    }

    public void ToggleTextCanvas(bool shown)
    {
        textCanvas.blocksRaycasts = shown;
    }

    public void ShowFinalButton()
    {
        finalButtonCanvas.alpha = 1;
        finalButtonCanvas.interactable = true;
        finalButtonCanvas.blocksRaycasts = true;
    }

    public async Awaitable ChangeBackground(string backgroundName)
    {
        await PlayTransition(true, 1.5f);
        UpdateTimeIcon();
        SetBackground(backgroundName);
        await PlayTransition(false, 1.5f);
    }

    public void SetBackground(string backgroundName)
    {
        string backgroundFilename = GetBackgroundFilename(backgroundName);
        if (backgroundsByName.ContainsKey(backgroundFilename))
        {
            Sprite sprite = backgroundsByName[backgroundFilename];
            backgroundImageRenderer.sprite = sprite;
            backgroundImageRenderer.transform.SetAsFirstSibling();
        }
    }

    private string GetBackgroundFilename(string backgroundName)
    {
        string fileName = backgroundName;
        bool isDay = GameManager.Instance.IsDay();

        if (timeBasedBackgrounds.Contains(backgroundName))
        {
            fileName += isDay ? "Day" : "Night";
        }
        fileName += "_bg";

        return fileName;
    }
}
