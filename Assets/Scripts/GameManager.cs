using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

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
        LoadDayData();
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
    }

    private void LoadDayData()
    {
        string dayFileName = currentDay < 10 ? "day0" + currentDay : "day" + currentDay;
        TextAsset dayDataJson = Resources.Load<TextAsset>("Metadata/" + dayFileName);
        DayData currentDayData = JsonUtility.FromJson<DayData>(dayDataJson.text);

        Debug.Log("weather: " + currentDayData.weather);
        Debug.Log("special events: " + currentDayData.specialEvents);
        Debug.Log("notifications: " + currentDayData.notifications);
        Debug.Log("period[0] -> time: " + currentDayData.periods[0].time);
        Debug.Log("period[0] -> availableLocations: " + currentDayData.periods[0].availableLocations);

        Dictionary<string, Location> locations = new Dictionary<string, Location>();

        foreach (string locationName in currentDayData.locationsNames) {
            TextAsset locationDataJson = Resources.Load<TextAsset>("Metadata/" + locationName);
            Location loadedLocation = JsonUtility.FromJson<Location>(locationDataJson.text);
            locations.Add(locationName, loadedLocation);
        }

        Debug.Log("locationsNames[0] " + currentDayData.locationsNames[0]);
        Debug.Log("location name: " + locations[currentDayData.locationsNames[0]].name);
        Debug.Log("location actions[0]: " + locations[currentDayData.locationsNames[0]].actions[0]);
        Debug.Log("location character[0] name: " + locations[currentDayData.locationsNames[0]].characters[0].name);
        Debug.Log("location stock[0]: " + locations[currentDayData.locationsNames[0]].stock[0]);
        Debug.Log("location interactions[0]: " + locations[currentDayData.locationsNames[0]].interactions[0]);
    }

    public void EndDay()
    {
        currentDay++;
        StartDay();
    }

    [System.Serializable]
    public class DayData
    {
        public string weather;
        public string[] specialEvents;
        public string[] notifications;
        public string[] locationsNames;
        public Period[] periods;
    }

    [System.Serializable]
    public class Period
    {
        public string time;
        public string[] availableLocations;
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
