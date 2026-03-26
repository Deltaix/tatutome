using UnityEngine;

public class BedroomController : MonoBehaviour
{

    private void Start()
    {
        UIManager.Instance.LoadSceneUI("BedroomScene");
    }

    public void OnBedClick()
    {
        GameManager.Instance.EndDay();
    }
}
