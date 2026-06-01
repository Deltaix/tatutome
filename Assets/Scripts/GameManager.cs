using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private int currentDay;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(this);
    }

    public void Start()
    {
        currentDay = 1;
        StartDay();
    }

    public int GetCurrentDay()
    {
        return currentDay;
    }

    public void StartDay()
    {
        if (SceneManager.GetActiveScene().name != "BedroomScene")
        {
            SceneManager.LoadScene("BedroomScene");
        }
        else
        {
            UIManager.Instance.UpdateDayCounter();
        }

        LoadDayData();
    }

    private void LoadDayData()
    {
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

        if (currentDay == 1)
        {
            DialogueManager.Instance.StartNode("Intro");
        }
    }

    public void LoadMinigame()
    {
        StartCoroutine(LoadScene("MinigameScene"));
    }

    private async Awaitable LoadScene(string sceneName)
    {
        await UIManager.Instance.PlayTransition(true);
        SceneManager.LoadScene(sceneName);
        UIManager.Instance.LoadSceneUI(sceneName);
        await UIManager.Instance.PlayTransition(false);
    }

    public void EndDay()
    {
        currentDay++;
        StartCoroutine(LoadScene("ParkScene"));
        StartDay();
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
