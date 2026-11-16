// TODO: Change class to singleton?
using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class MinigameController : MonoBehaviour
{
    private int score;
    private int cookiesHeld;
    private int coffeesHeld;
    private int itemsHeld;
    private bool coffeePrepared;
    private int foodAvailable;
    private float prepareFoodInterval;
    private NavMeshAgent agent;

    // TODO: should character have its own script?
    private GameObject character;
    private SpriteRenderer characterRenderer;

    private string lastPositionName;
    private string targetPositionName;

    public float minTimeToSpawn = 4f;
    public float maxTimeToSpawn = 7f;
    public float minigameDuration = 60f;
    private float nextSpawn;
    private float spawnElapsedTime;
    private int maxClients = 8;
    private int currentClients = 0;

    // TODO: get by default without serialize?
    [SerializeField]
    private GameObject customerPrefab;

    // TODO: optimize this?
    [SerializeField]
    private List<GameObject> allSeats;
    private List<int> freeSeats;
    private Dictionary<string, List<GameObject>> clientsByTable;
    private Vector3 spawnerPosition;

    [SerializeField]
    private List<GameObject> allTables;

    private bool tutorialRead = false;
    private bool gameEnded = false;
    private bool preparingCoffee = false;
    private float currentTime = 0f;

    [SerializeField]
    private CanvasGroup canvasGroup;

    [SerializeField]
    private CanvasGroup scoreCanvasGroup;

    [SerializeField]
    private TMP_Text finalScoreText;

    public GameObject[] croissants;
    public GameObject coffee;

    [SerializeField]
    private List<SpriteRenderer> trays;

    [SerializeField]
    private Sprite croisantSprite;

    [SerializeField]
    private Sprite coffeeSprite;

    // TODO: Clear Start grouping lines in functions
    // TODO: Replace with Awake?
    public void Start()
    {
        AudioMixerController.Instance.ChangeClip("minigame");
        InitializeSeats();
        InitializeClientsByTable();
        InitializeVars();

        ActivateUI(tutorialRead);
    }

    public void Update()
    {
        if (agent != null && characterRenderer != null)
        {
            if (agent.velocity.x > 0.1f)
            {
                character.transform.localScale = new Vector3(-40f, 40f, 40f);
            }
            else if (agent.velocity.x < -0.1f)
            {
                character.transform.localScale = new Vector3(40f, 40f, 40f);
            }
        }
        if (tutorialRead && !gameEnded)
        {
            if (currentClients < maxClients)
            {
                spawnElapsedTime += Time.deltaTime;
                if (spawnElapsedTime >= nextSpawn)
                {
                    NavMeshHit closestHit;
                    if (NavMesh.SamplePosition(spawnerPosition, out closestHit, 500, 1))
                    {
                        Instantiate(customerPrefab, closestHit.position, Quaternion.identity);
                        currentClients++;
                    }
                    else
                    {
                        Debug.Log("FAILED");
                    }
                    nextSpawn = Random.Range(minTimeToSpawn, maxTimeToSpawn);
                    spawnElapsedTime = 0f;
                }
            }
            if (foodAvailable < 5)
            {
                prepareFoodInterval += Time.deltaTime;
                if (prepareFoodInterval >= 5.0f)
                {
                    croissants[foodAvailable].SetActive(true);
                    foodAvailable++;
                    UpdateFoodText();
                    prepareFoodInterval -= 5.0f;
                }
            }
            else
            {
                prepareFoodInterval = 0f;
            }

            currentTime += Time.deltaTime;
            if (currentTime >= minigameDuration)
            {
                gameEnded = true;
                ShowScore();
            }
        }
    }

    public void ShowScore()
    {
        finalScoreText.text = finalScoreText.text + "\n" + score;
        scoreCanvasGroup.alpha = 1;
        scoreCanvasGroup.interactable = true;
        scoreCanvasGroup.blocksRaycasts = true;
        UIManager.Instance.SetTextCanvasBlocking(true);
    }

    public void OnScoreClick()
    {
        GameManager.Instance.LoadBedroom();
    }

    public void OnCoffeeClick(Transform target)
    {
        targetPositionName = target.name;
        MoveCharacterTo(target.position);
        if (lastPositionName == "CoffeePosition")
        {
            GetCoffee();
        }
    }

    public void OnCookieClick(Transform target)
    {
        targetPositionName = target.name;
        MoveCharacterTo(target.position);
        if (lastPositionName == "FoodPosition")
        {
            GetCookie();
        }
    }

    public void OnDefaultClick(Transform target)
    {
        targetPositionName = target.name;
        MoveCharacterTo(target.position);
        if (lastPositionName.Contains("Table"))
        {
            CheckOrder();
        }
    }

    public void ChangePosition(string position)
    {
        if (position == targetPositionName || position == "")
        {
            lastPositionName = position;
            if (position == "FoodPosition")
            {
                GetCookie();
            }
            else if (position == "CoffeePosition")
            {
                GetCoffee();
            }
            else if (position.Contains("Table"))
            {
                Debug.Log("checking order");
                CheckOrder();
            }
        }
    }

    private void ActivateUI(bool activable)
    {
        canvasGroup.interactable = activable;
        canvasGroup.blocksRaycasts = activable;
    }

    private void MoveCharacterTo(Vector3 position)
    {
        agent.SetDestination(position);
    }

    private async Awaitable PrepareCoffee()
    {
        if (!coffeePrepared && !preparingCoffee)
        {
            preparingCoffee = true;
            UpdateCoffeeText("Preparing...");
            await Awaitable.WaitForSecondsAsync(3f);
            coffeePrepared = true;
            coffee.SetActive(true);
            UpdateCoffeeText("");
            preparingCoffee = false;
        }
    }

    private async void GetCoffee()
    {
        if (coffeePrepared && itemsHeld < 3)
        {
            coffee.SetActive(false);
            coffeesHeld++;
            itemsHeld++;
            UpdateTray("coffee", true);
            coffeePrepared = false;
        }
        else if (!coffeePrepared)
        {
            await PrepareCoffee();
        }
    }

    private void GetCookie()
    {
        if (foodAvailable > 0 && itemsHeld < 3)
        {
            croissants[foodAvailable - 1].SetActive(false);
            cookiesHeld++;
            itemsHeld++;
            UpdateTray("croisant", true);
            foodAvailable--;
            Debug.Log("I have " + cookiesHeld + " croissants, " + foodAvailable + " left.");
            UpdateFoodText();
        }
    }

    // TODO: Should be hooked on start instead of using GameObject
    private void UpdateFoodText()
    {
        GameObject.Find("FoodButton").GetComponentInChildren<TMP_Text>().text =
            "Food\n" + foodAvailable + "/5";
    }

    private void UpdateCoffeeText(string newText)
    {
        GameObject.Find("CoffeeButton").GetComponentInChildren<TMP_Text>().text = newText;
    }

    private void UpdateScoreText()
    {
        GameObject.Find("ScoreText").GetComponent<TMP_Text>().text = "SCORE: " + score;
    }

    public GameObject GetRandomSeat()
    {
        int randomIndex = Random.Range(0, freeSeats.Count);
        int seatNumber = freeSeats[randomIndex];

        GameObject seat = allSeats[seatNumber - 1];
        freeSeats.RemoveAt(randomIndex);
        return seat;
    }

    public void SetTable(GameObject client, int tableNumber)
    {
        string tableKey = "Table" + tableNumber + "Position";
        Debug.Log("key: " + tableKey);

        if (clientsByTable.ContainsKey(tableKey))
        {
            clientsByTable[tableKey].Add(client);
        }
        else
        {
            clientsByTable[tableKey] = new List<GameObject> { client };
        }
    }

    private void CheckOrder()
    {
        if (clientsByTable.ContainsKey(lastPositionName))
        {
            List<GameObject> clients = clientsByTable[lastPositionName];
            foreach (GameObject client in clients)
            {
                ClientController clientController = client.GetComponent<ClientController>();
                ClientController.Order order = clientController.GetOrder();
                string typeOfCoffee = order.typeOfCoffee;
                int numberOfFoods = order.numberOfFoods;

                if (typeOfCoffee != "none" && coffeesHeld > 0)
                {
                    coffeesHeld--;
                    itemsHeld--;
                    UpdateTray("coffee", false);
                    order.coffeeServed = true;
                }

                if (numberOfFoods > 0)
                {
                    if (cookiesHeld > 0)
                    {
                        int used = Math.Min(numberOfFoods, cookiesHeld);

                        numberOfFoods -= used;
                        cookiesHeld -= used;
                        itemsHeld -= used;
                        UpdateTray("croisant", false);
                        if (numberOfFoods <= 0)
                        {
                            order.foodServed = true;
                        }
                    }
                }
                else
                {
                    order.foodServed = true;
                }

                if (order.coffeeServed && order.foodServed)
                {
                    Debug.Log("order completed!");
                    AddScore(clientController.GetPatience());
                    StartCoroutine(clientController.Leave());
                }
                else
                {
                    string coffeeWaiting = order.coffeeServed ? "" : " and a coffee";
                    Debug.Log("still waiting for " + numberOfFoods + " foods" + coffeeWaiting);
                }
                Debug.Log("I now have " + cookiesHeld + " cookies and " + coffeesHeld);
            }
        }
    }

    public void ClearSeat(int seatNumber, string tableKey, GameObject client)
    {
        clientsByTable[tableKey].Remove(client);
        freeSeats.Add(seatNumber);
        currentClients--;
    }

    private void InitializeSeats()
    {
        freeSeats = new List<int>();
        for (int i = 1; i < 9; i++)
        {
            freeSeats.Add(i);
        }
    }

    private void InitializeClientsByTable()
    {
        clientsByTable = new Dictionary<string, List<GameObject>>();
        for (int i = 1; i <= 4; i++)
        {
            string key = "Table" + i;
            clientsByTable[key] = new List<GameObject>();
        }
    }

    private void InitializeVars()
    {
        score = 0;
        cookiesHeld = 0;
        coffeesHeld = 0;
        itemsHeld = 0;
        foodAvailable = 5;
        coffeePrepared = false;
        character = GameObject.Find("Player");
        characterRenderer = character.GetComponent<SpriteRenderer>();
        lastPositionName = "";
        agent = character.GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        spawnElapsedTime = 0f;
        nextSpawn = Random.Range(minTimeToSpawn, maxTimeToSpawn);
        spawnerPosition = GameObject.Find("Spawner").transform.position;
        tutorialRead = FlagsManager.Instance.GetCurrentValue(Utils.Flags.TUTORIAL_READ);
    }

    private void AddScore(float patience)
    {
        if (patience >= 70)
        {
            score += 500;
        }
        else if (patience >= 30)
        {
            score += 300;
        }
        else
        {
            score += 100;
        }

        UpdateScoreText();
    }

    private void UpdateTray(string item, bool addItem)
    {
        Sprite usedSprite = item == "coffee" ? coffeeSprite : croisantSprite;
        Debug.Log("usedSprite: " + usedSprite);
        Debug.Log("need to add " + addItem);
        foreach (SpriteRenderer tray in trays)
        {
            Debug.Log("tray enabled? " + tray.enabled);
            if (addItem && !tray.enabled)
            {
                tray.sprite = usedSprite;
                tray.enabled = true;
                break;
            }
            else if (!addItem && tray.enabled && tray.sprite == usedSprite)
            {
                tray.enabled = false;
                break;
            }
        }
    }

    public void TutorialRead()
    {
        tutorialRead = true;
        UIManager.Instance.SetTextCanvasBlocking(!tutorialRead);
        ActivateUI(tutorialRead);
    }
}
