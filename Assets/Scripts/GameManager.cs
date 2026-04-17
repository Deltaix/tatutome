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
        TextAsset jsonText = Resources.Load<TextAsset>("Metadata/" + dayFileName);
        DayData currentDayData = JsonUtility.FromJson<DayData>(jsonText.text);

        Debug.Log("weather: " + currentDayData.weather);
        Debug.Log("special events: " + currentDayData.specialEvents);
        Debug.Log("notifications: " + currentDayData.notifications);
        Debug.Log("period[0] -> time: " + currentDayData.periods[0].time);
        Debug.Log("period[0] -> location[0] -> name: " + currentDayData.periods[0].locations[0].name);
        Debug.Log("period[0] -> location[0] -> actions: " + currentDayData.periods[0].locations[0].actions);
        Debug.Log("period[0] -> location[0] -> characters[0] -> name: " + currentDayData.periods[0].locations[0].characters[0].name);
        Debug.Log("period[0] -> location[0] -> characters[0] -> dialogueNode: " + currentDayData.periods[0].locations[0].characters[0].dialogueNode);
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
        public Period[] periods;
    }

    [System.Serializable]
    public class Period
    {
        public string time;
        public Location[] locations;
    }

    [System.Serializable]
    public class Location
    {
        public string name;
        public string[] actions;
        public Character[] characters;
    }

    [System.Serializable]
    public class Character
    {
        public string name;
        public string dialogueNode;
    }
}
