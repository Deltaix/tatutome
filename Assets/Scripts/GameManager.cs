using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
    private List<Button> buttonsOnScene = new List<Button>();
    private bool tutorialRead;

    private void Awake()
    {
        DontDestroyOnLoad(this);
    }

    public void Start()
    {
        currentDay = 1;
        tutorialRead = false;
        StartDay();
    }

    public int GetCurrentDay()
    {
        return currentDay;
    }

    public Utils.Time GetCurrentTime()
    {
        return currentTime;
    }

    // TODO: reduce awaitables
    public async void StartDay()
    {
        if (SceneManager.GetActiveScene().name != "BedroomScene")
        {
            // SceneManager.LoadScene("BedroomScene");
            await LoadScene("BedroomScene");
        }
        UIManager.Instance.UpdateDayCounter();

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

        if (currentDay == 1)
        {
            DialogueManager.Instance.StartNode("Intro");
        }
        else if (currentDay == 2)
        {
            DialogueManager.Instance.StartNode("Day2");
        }
        else if (currentDay == 3)
        {
            DialogueManager.Instance.StartNode("flavor_morning");
        }
        else if (currentDay == 4)
        {
            DialogueManager.AddNotification("notificacion_DIA4");
        }
        else if (currentDay == 5)
        {
            DialogueManager.Instance.StartNode("notificacion_DIA5");
        }
        else if (currentDay == 6)
        {
            DialogueManager.AddNotification("notificacion_DIA6");
        }
        else if (currentDay == 7)
        {
            DialogueManager.Instance.StartNode("Day7_morning");
        }
    }

    public async Awaitable LoadMinigame()
    {
        await LoadScene("MinigameScene");
    }

    public async Awaitable LoadBedroom()
    {
        await LoadScene("BedroomScene");
        await BedroomController.StaticChangeBackground("Bedroom");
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
        await UIManager.Instance.PlayTransition(true);
        if (SceneManager.GetActiveScene().name != sceneName)
        {
            SceneManager.LoadScene(sceneName);
            UIManager.Instance.LoadSceneUI(sceneName);
        }
        await UIManager.Instance.PlayTransition(false);
    }

    public async void EndDay()
    {
        currentDay++;
        currentTime = Utils.Time.Day;
        UIManager.Instance.ToggleCorner(false);
        UIManager.Instance.ShowPhone(false);
        UIManager.Instance.ToggleDayCorner(false);
        await UIManager.Instance.PlayTransitionLong(true);
        if (currentDay == 1 || currentDay == 2)
        {
            BedroomController.Instance.SetBackground("BlackBackground");
        }
        else
        {
            BedroomController.Instance.SetBackground("BedroomDay_bg");
        }
        UIManager.Instance.UpdateDayCounter();
        UIManager.Instance.ShowIconTime(currentTime);
        DialogueManager.AddNotification("");
        LoadDayData();
        await UIManager.Instance.PlayTransitionLong(false);
    }

    public void StartNight()
    {
        currentTime = Utils.Time.Night;
        UIManager.Instance.ShowIconTime(currentTime);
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
}
