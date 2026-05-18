using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class MinigameController : MonoBehaviour
{
    private List<GameObject> buttons;
    private int score;
    private int cookiesHeld;
    private int coffeesHeld;
    private bool coffeePrepared;
    private NavMeshAgent agent;

    [SerializeField]
    Transform target;

    // private Character;
    // private CustomerPrefab;

    public void Start()
    {
        score = 0;
        cookiesHeld = 0;
        coffeesHeld = 0;
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    private void Update()
    {
        agent.SetDestination(target.position);
    }

    public void HookButtons(List<GameObject> buttons)
    {
        this.buttons = buttons;
        foreach (GameObject button in this.buttons)
        {
            Debug.Log("hooking button: " + button.gameObject.name);
            switch (button.gameObject.name)
            {
                case "CoffeeButton":
                    button.GetComponent<Button>().onClick.AddListener(OnCoffeeClick);
                    break;
                case "CookieButton":
                    button.GetComponent<Button>().onClick.AddListener(OnCookieClick);
                    break;
                default:
                    button.GetComponent<Button>().onClick.AddListener(OnDefaultClick);
                    break;
            }
        }
    }

    private void OnCoffeeClick()
    {
        MoveCharacterTo("");
        PrepareCoffee();
        GetCoffee();
    }

    private void OnCookieClick()
    {
        MoveCharacterTo("");
        GetCookie();
    }

    private void OnDefaultClick()
    {
        MoveCharacterTo("");
        CheckOrder();
    }

    private void MoveCharacterTo(string position) { }

    private async Awaitable PrepareCoffee()
    {
        if (!coffeePrepared)
        {
            await Awaitable.WaitForSecondsAsync(1.5f);
            coffeePrepared = true;
        }
    }

    private void GetCoffee()
    {
        if (coffeePrepared)
            coffeesHeld++;
    }

    private void GetCookie()
    {
        cookiesHeld++;
    }

    private void CheckOrder() { }
}
