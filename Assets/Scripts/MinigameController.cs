using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class MinigameController : MonoBehaviour
{
    private List<GameObject> buttons;
    private int score;
    private short cookiesHeld;
    private short coffeesHeld;
    private bool coffeePrepared;
    private short foodAvailable;
    private float prepareFoodInterval;
    private NavMeshAgent agent;
    private GameObject character;
    private string lastPositionName;
    private string targetPositionName;

    // private CustomerPrefab;

    public void Start()
    {
        score = 0;
        cookiesHeld = 0;
        coffeesHeld = 0;
        foodAvailable = 5;
        coffeePrepared = false;
        character = GameObject.Find("Player");
        lastPositionName = "";
        agent = character.GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    public void Update()
    {
        if (foodAvailable < 5)
        {
            prepareFoodInterval += Time.deltaTime;
            if (prepareFoodInterval >= 5.0f)
            {
                foodAvailable++;
                UpdateFoodText();
                prepareFoodInterval -= 5.0f;
            }
        }
        else
        {
            prepareFoodInterval = 0f;
        }
    }

    public void OnCoffeeClick(Transform target)
    {
        targetPositionName = target.name;
        MoveCharacterTo(target.position);
        if (lastPositionName == "Coffee")
        {
            GetCoffee();
        }
    }

    public void OnCookieClick(Transform target)
    {
        targetPositionName = target.name;
        MoveCharacterTo(target.position);
        if (lastPositionName == "Food")
        {
            GetCookie();
        }
    }

    public void OnDefaultClick(Transform target)
    {
        targetPositionName = target.name;
        MoveCharacterTo(target.position);
        CheckOrder();
    }

    public void ChangePosition(string position)
    {
        if (position == targetPositionName || position == "")
        {
            lastPositionName = position;
            switch (position)
            {
                case "Food":
                    GetCookie();
                    break;
                case "Coffee":
                    GetCoffee();
                    break;
            }
        }
    }

    private void MoveCharacterTo(Vector3 position)
    {
        agent.SetDestination(position);
    }

    private async Awaitable PrepareCoffee()
    {
        if (!coffeePrepared)
        {
            UpdateCoffeeText("Preparing coffee...");
            await Awaitable.WaitForSecondsAsync(3f);
            coffeePrepared = true;
            UpdateCoffeeText("Coffee ready!");
        }
    }

    private async void GetCoffee()
    {
        if (coffeePrepared)
        {
            coffeesHeld++;
            coffeePrepared = false;
            UpdateCoffeeText("Coffee");
        }
        else
        {
            await PrepareCoffee();
        }
    }

    private void GetCookie()
    {
        if (foodAvailable > 0)
        {
            cookiesHeld++;
            foodAvailable--;
            UpdateFoodText();
        }
    }

    private void UpdateFoodText()
    {
        GameObject.Find("FoodButton").GetComponentInChildren<TMP_Text>().text =
            "Food\n" + foodAvailable + "/5";
    }

    private void UpdateCoffeeText(string newText)
    {
        GameObject.Find("CoffeeButton").GetComponentInChildren<TMP_Text>().text = newText;
    }

    private void CheckOrder() { }
}
