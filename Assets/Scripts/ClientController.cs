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
    private float patience;
    private bool seated;
    private Vector3 spawnerPosition;

    [SerializeField]
    private float seconds = 20f;

    [SerializeField]
    public Sprite[] clientSprites;

    public GameObject speechBubbleObject;
    public SpriteRenderer iconSpriteRenderer;
    public Sprite coffeeSprite;
    public Sprite croissantSprite;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (clientSprites.Length > 0 && spriteRenderer != null)
        {
            int randomIndex = Random.Range(0, clientSprites.Length);
            spriteRenderer.sprite = clientSprites[randomIndex];
        }
        spawnerPosition = transform.position;
        minigameController = GameObject
            .Find("MinigameController")
            .GetComponent<MinigameController>();
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        seat = minigameController.GetRandomSeat();
        agent.SetDestination(seat.transform.position);
        seated = false;
    }

    void Update()
    {
        if (agent != null && spriteRenderer != null)
        {
            if (agent.velocity.x > 0.1f)
            {
                spriteRenderer.flipX = true;
            }
            else if (agent.velocity.x < -0.1f)
            {
                spriteRenderer.flipX = false;
            }
            else if (ReachedPosition())
            {
                FaceTable();
            }
        }
        if (seated)
        {
            patience -= Time.deltaTime * (100 / seconds);
            if (patience <= 0)
            {
                StartCoroutine(Leave());
            }
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.name == seat.name)
        {
            tableNumber = (GetSeatNumber() + 1) / 2;
            CreateOrder();
            seated = true;
        }
    }

    private void FaceTable()
    {
        if (GetSeatNumber() % 2 == 0)
        {
            spriteRenderer.flipX = false;
        }
        else
        {
            spriteRenderer.flipX = true;
        }
    }

    public Order GetOrder()
    {
        return order;
    }

    private void CreateOrder()
    {
        // TODO: change hasCoffee to Order function
        /*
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
        patience = 100;
        */

        if (Random.Range(0f, 1f) < 0.35)
        {
            order.typeOfCoffee = "coffee";
            order.coffeeServed = false;
            order.numberOfFoods = 0;
            iconSpriteRenderer.sprite = coffeeSprite;
        }
        else
        {
            order.typeOfCoffee = "none";
            order.coffeeServed = true;
            order.numberOfFoods = 1;
            iconSpriteRenderer.sprite = croissantSprite;
        }

        minigameController.SetTable(gameObject, tableNumber);
        patience = 100;
        speechBubbleObject.SetActive(true);
    }

    public IEnumerator Leave()
    {
        speechBubbleObject.SetActive(false);
        NavMeshHit closestHit;
        if (NavMesh.SamplePosition(spawnerPosition, out closestHit, 500, 1))
        {
            minigameController.ClearSeat(GetSeatNumber(), "Table" + tableNumber, gameObject);
            agent.SetDestination(closestHit.position);
            seated = false;
            while (!ReachedPosition())
            {
                yield return null;
            }
            Destroy(gameObject);
        }
    }

    public int GetTableNumber()
    {
        return tableNumber;
    }

    public int GetSeatNumber()
    {
        return int.Parse(seat.name[^1].ToString());
    }

    public float GetPatience()
    {
        return patience;
    }

    private bool ReachedPosition()
    {
        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh)
        {
            return true;
        }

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
        // TODO: enum?
        public string typeOfCoffee;
        public int numberOfFoods;
        public bool coffeeServed;
        public bool foodServed;
    }
}
