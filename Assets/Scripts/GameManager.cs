using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int currentDay;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Start()
    {
        currentDay = 1;
        StartDay();
    }

    public void StartDay()
    {
        SceneManager.LoadScene("BedroomScene");
    }

    public void EndDay()
    {
        currentDay++;
        StartDay();
    }
}
