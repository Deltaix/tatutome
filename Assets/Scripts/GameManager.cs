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
    }

    public void EndDay()
    {
        currentDay++;
        StartDay();
    }
}
