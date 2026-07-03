using UnityEngine;
using UnityEngine.SceneManagement;

public class Switcher : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnScreenClick()
    {
        SceneManager.LoadScene("BootScene");
    }
}
