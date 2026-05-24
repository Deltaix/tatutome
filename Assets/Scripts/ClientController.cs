using System.Collections;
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
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.name == seat.name)
        {
            tableNumber = (GetSeatNumber() + 1) / 2;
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

    public IEnumerator Leave(Vector3 spawnerPosition)
    {
        agent.SetDestination(spawnerPosition);
        while (!ReachedPosition())
        {
            yield return null;
        }
        Destroy(gameObject);
    }

    public int GetTableNumber()
    {
        return tableNumber;
    }

    public int GetSeatNumber()
    {
        return int.Parse(seat.name[^1].ToString());
    }

    private bool ReachedPosition()
    {
        if (!agent.pathPending)
        {
            if (agent.remainingDistance <= agent.stoppingDistance)
            {
                if (!agent.hasPath || agent.velocity.sqrMagnitude == 0f)
                {
                    return true;
                }
            }
        }

        return false;
    }

    public struct Order
    {
        public string typeOfCoffee;
        public int numberOfFoods;
        public bool coffeeServed;
        public bool foodServed;
    }
}
