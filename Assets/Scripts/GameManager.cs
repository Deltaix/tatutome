using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Yarn;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<GameManager>();
                if (_instance == null)
                {
                    GameObject singleton = new GameObject("GameManager");
                    _instance = singleton.AddComponent<GameManager>();
                }
            }
            return _instance;
        }
    }

    private ushort currentDay;
    private Utils.Time currentTime;
    private Utils.Weekday currentWeekday;
    private Dictionary<string, bool> gameFlags;
    private List<Button> buttonsOnScene = new List<Button>();
    private bool tutorialRead;

    [SerializeField]
    private MapController mapController;

    public int GetCurrentDay()
    {
        return currentDay;
    }

    public Utils.Time GetCurrentTime()
    {
        return currentTime;
    }

    public Utils.Weekday GetCurrentWeekday()
    {
        return currentWeekday;
    }

    private void Awake()
    {
        DontDestroyOnLoad(this);
    }

    public void Start()
    {
        StartGame();
    }

    public async void StartGame()
    {
        InitializeVariables();
        InitializeFlags();
        await LoadScene(Utils.BEDROOM_SCENE);
        GameObject.Find("AudioManager").GetComponent<AudioMixerController>().StartClip("default");
        LoadDayData();
        mapController.RefreshMap();
    }

    private void InitializeVariables()
    {
        currentDay = 1;
        currentTime = Utils.Time.Day;
        currentWeekday = Utils.Weekday.Sunday;
        tutorialRead = false;
        gameFlags = new Dictionary<string, bool>();
    }

    private void InitializeFlags()
    {
        AddFlag("met_adam", false);
        AddFlag("met_bellamy", false);
        AddFlag("met_jesse", false);
        AddFlag("met_robin", false);
        AddFlag("met_yue", false);
    }

    public void AddFlag(string flagName, bool value)
    {
        if (!gameFlags.ContainsKey(flagName))
        {
            gameFlags.Add(flagName, value);
        }
    }

    public void SetFlag(string flagName, bool value)
    {
        if (gameFlags.ContainsKey(flagName))
        {
            gameFlags[flagName] = value;
        }
    }

    public bool GetFlag(string flagName)
    {
        if (gameFlags.ContainsKey(flagName))
        {
            return gameFlags[flagName];
        }

        return false;
    }

    // TODO: reduce awaitables
    public async void StartDay()
    {
        if (SceneManager.GetActiveScene().name != "BedroomScene")
        {
            // SceneManager.LoadScene("BedroomScene");
            await LoadScene("BedroomScene");
        }

        LoadDayData();
    }

    private void LoadDayData()
    {
        /*
        string dayFileName = currentDay < 10 ? "day0" + currentDay : "day" + currentDay;
        TextAsset dayDataJson = Resources.Load<TextAsset>("Metadata/" + dayFileName);
        DayData currentDayData = JsonUtility.FromJson<DayData>(dayDataJson.text);

        Debug.Log("weather: " + currentDayData.weather);
        Debug.Log("special events: " + currentDayData.specialEvents);
        Debug.Log("notifications: " + currentDayData.notifications);
        if (currentDayData.periods.Length > 0)
        {
            Debug.Log("period[0] -> time: " + currentDayData.periods[0].time);
            Debug.Log(
                "period[0] -> availableLocations: " + currentDayData.periods[0].availableLocations
            );
        }

        Dictionary<string, Location> locations = new Dictionary<string, Location>();
        HashSet<string> locationNames = new HashSet<string>();
        string locationNameTest = "";

        foreach (Period period in currentDayData.periods)
        {
            foreach (AvailableLocations location in period.availableLocations)
            {
                string locationName = location.locationName;
                if (!locationNames.Contains(locationName))
                {
                    locationNames.Add(locationName);

                    TextAsset locationDataJson = Resources.Load<TextAsset>(
                        "Metadata/" + locationName
                    );
                    Location loadedLocation = JsonUtility.FromJson<Location>(locationDataJson.text);
                    locations.Add(locationName, loadedLocation);
                }
                locationNameTest = locationName;
            }
        }

        if (locationNameTest != "")
        {
            Debug.Log("location name: " + locations[locationNameTest].name);
            Debug.Log("location actions: " + locations[locationNameTest].actions[0]);
            if (locations[locationNameTest].characters.Length > 0)
                Debug.Log(
                    "location character name: " + locations[locationNameTest].characters[0]?.name
                );
            Debug.Log("location stock: " + locations[locationNameTest].stock[0]);
            Debug.Log("location interactions: " + locations[locationNameTest].interactions[0]);
        }
        */
        string dayNumberCode = currentDay < 10 ? "0" + currentDay : "" + currentDay;
        DialogueManager.Instance.StartNode("DayStart" + dayNumberCode);
    }

    public void Unlock(string location)
    {
        mapController.Unlock(location);
    }

    public async Awaitable LoadMinigame()
    {
        await LoadScene("MinigameScene");
    }

    public async Awaitable LoadBedroom()
    {
        await LoadScene("BedroomScene");
        await UIManager.Instance.ChangeBackground(Utils.Locations.BEDROOM);
        UIManager.Instance.SetUIInteractable(true);
        GameObject.Find("AudioManager").GetComponent<AudioMixerController>().ChangeClip("default");
        if (currentDay == 3)
        {
            DialogueManager.Instance.StartNode("notificacion_DIA2");
        }
        else
        {
            StartNight();
        }
    }

    private async Awaitable LoadScene(string sceneName)
    {
        await UIManager.Instance.PlayTransition(true, 1.5f);
        if (SceneManager.GetActiveScene().name != sceneName)
        {
            SceneManager.LoadScene(sceneName);
            UIManager.Instance.LoadSceneUI(sceneName);
            UIManager.Instance.UpdateWeekdayText();
        }
        await UIManager.Instance.PlayTransition(false, 1.5f);
    }

    public async void EndDay()
    {
        currentDay++;
        currentTime = Utils.Time.Day;
        // UIManager.Instance.ToggleCorner(false); <-- PhoneCorner
        UIManager.Instance.ShowPhone(false);
        UIManager.Instance.ToggleDayCorner(false);
        await UIManager.Instance.PlayTransition(true, 2.5f);
        if (currentDay == 1 || currentDay == 2)
        {
            UIManager.Instance.SetBackground("BlackBackground");
        }
        else
        {
            UIManager.Instance.SetBackground("BedroomDay_bg");
        }
        UIManager.Instance.UpdateWeekdayText();
        UIManager.Instance.UpdateTimeIcon();
        // DialogueManager.Instance.AddNotification("");
        LoadDayData();
        await UIManager.Instance.PlayTransition(false, 2.5f);
    }

    public void StartNight()
    {
        currentTime = Utils.Time.Night;
        mapController.RefreshMap();
    }

    public bool IsDay()
    {
        return currentTime == Utils.Time.Day;
    }

    public void ToggleButtons(bool activate)
    {
        // TODO: Constants with arrays of buttons? or another approach
        AddButtonToScene(GameObject.Find("PhoneButton")?.GetComponent<Button>());
        buttonsOnScene.RemoveAll(item => item == null);
        foreach (Button button in buttonsOnScene)
        {
            button.gameObject.SetActive(activate);
        }
    }

    public void AddButtonToScene(Button button)
    {
        AddButtonsToScene(new List<Button> { button });
    }

    public void AddButtonsToScene(List<Button> buttons)
    {
        buttonsOnScene.AddRange(buttons);
    }

    public bool IsTutorialRead()
    {
        return tutorialRead;
    }

    public void SetTutorialRead(bool isRead)
    {
        tutorialRead = isRead;
    }

    /*
    [System.Serializable]
    public class DayData
    {
        public string weather;
        public string[] specialEvents;
        public string[] notifications;
        public Period[] periods;
    }

    [System.Serializable]
    public class Period
    {
        public string time;
        public AvailableLocations[] availableLocations;
    }

    [System.Serializable]
    public class AvailableLocations
    {
        public string locationName;
        public string[] extraCharacters;
    }

    [System.Serializable]
    public class Location
    {
        public string name;
        public string[] actions;
        public Character[] characters;
        public string[] stock;
        public string[] interactions;
    }

    [System.Serializable]
    public class Character
    {
        public string name;
        public string dialogueNode;
    }
    */
}
