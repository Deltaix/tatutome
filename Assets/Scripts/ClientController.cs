using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ClientController : MonoBehaviour
{
    private MinigameController minigameController;
    private NavMeshAgent agent;
    private Order order;
    private GameObject seat;
    private int tableNumber;

    void Start()
    {
        minigameController = GameObject
            .Find("MinigameController")
            .GetComponent<MinigameController>();
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        seat = minigameController.GetRandomSeat();
        agent.SetDestination(seat.transform.position);
        CreateOrder();
    }

    // Update is called once per frame
    void Update() { }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.name == seat.name)
        {
            tableNumber = seat.name[seat.name.Length - 1];
            CreateOrder();
        }
    }

    public Order GetOrder()
    {
        return order;
    }

    private void CreateOrder()
    {
        // TODO: change hasCoffee to Order function
        bool hasCoffee = false;
        if (Random.Range(0f, 1f) < 0.5)
        {
            order.typeOfCoffee = "coffee";
            order.coffeeServed = false;
            hasCoffee = true;
        }
        else
        {
            order.typeOfCoffee = "none";
            order.coffeeServed = true;
        }

        int minFood = hasCoffee ? 0 : 1;
        order.numberOfFoods = Random.Range(minFood, 3);
        minigameController.SetTable(gameObject, tableNumber);
        Debug.Log(
            "my order, coffee: " + order.typeOfCoffee + ", number of foods: " + order.numberOfFoods
        );
    }

    public struct Order
    {
        public string typeOfCoffee;
        public int numberOfFoods;
        public bool coffeeServed;
        public bool foodServed;
    }
}
