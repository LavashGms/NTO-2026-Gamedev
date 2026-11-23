using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using DG.Tweening;
using static System.Math;
using System.Collections.Generic;
using System.Collections;
using System;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Management parts")]
    public static GameManager singleton;
    public ClientManager clientManager;
    public PaymentManager paymenManager;

    [Header("Shop parts")]
    [SerializeField] public StoreCheckout checkout;

    [Header("Stats")]
    [SerializeField] private StatBar ratingBar;
    [field: SerializeField] public float rating { get; private set; }
    public int productsSold { get; private set; }
    public int soldDifference { get; private set; }

    [Header("Coins")]
    [SerializeField] private TextMeshProUGUI coinsCounter;
    [field: SerializeField] public int coins { get; private set; }

    [Header("Time")]
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private float dayLength;
    [NonSerialized] public TimeSpan currentTime;
    public event Action nextDay;

    [Header("UI")]
    [SerializeField] private GameObject loseScreen;
    [SerializeField] private GameObject equipmentUpgradeMenu;

    [Header("Salary income")]
    [SerializeField] private GameObject salaryMenu;
    [SerializeField] private TextMeshProUGUI baseIncomeText;
    [SerializeField] private TextMeshProUGUI soldProductsBonusText;
    [SerializeField] private TextMeshProUGUI ratingBonusText;
    [SerializeField] private TextMeshProUGUI differenceFineText;
    [SerializeField] private TextMeshProUGUI resultSalaryText;
    [SerializeField] public TextMeshProUGUI managerMessageText;

    [Header("Player movement")]
    [SerializeField] private Transform player;
    [SerializeField] private int playerSpeed;
    [SerializeField] private GameObject moveTargetParticles;

    [Header("Clients")]
    [SerializeField] private GameObject clientPrefab;
    [SerializeField] private float wrongBasketFactor;
    [SerializeField] private Transform[] clientWaitingAreas;
    [SerializeField] private RectTransform queueBar;
    [SerializeField] private GameObject clientFlagPrefab;

    private LinkedList<Client> queue = new LinkedList<Client>();
    private Coroutine currentPush = null;

    public IPickable pickedItem { get; private set; }
    void Awake()
    {
        if (singleton == null) singleton = this;
        else throw new Exception();
    }
    private void Start()
    {
        rating = 100;
        ratingBar.SetMax(rating, rating);
        currentTime = new TimeSpan(8, 0, 0);
        StartCoroutine(Clock());
        StartCoroutine(FillQueue());
    }

    private IEnumerator FillQueue()
    {
        for (int i = queue.Count; i < clientWaitingAreas.Length; i++)
            yield return StartCoroutine(AddClient());
    }
    void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        mousePos.z = 0;
        if (pickedItem == null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame && !UIExtensions.IsPointerOverContactableUI())
            {
                RaycastHit2D[] hits = Physics2D.RaycastAll(mousePos, Vector3.forward);
                if (hits.Length == 0)
                {
                    ParticleSystem ps = Instantiate(moveTargetParticles, mousePos, moveTargetParticles.transform.rotation).GetComponent<ParticleSystem>();
                    RaycastHit2D[] planehits = Physics2D.RaycastAll(player.position, mousePos - player.position, Vector3.Distance(mousePos, player.position));
                    foreach (RaycastHit2D h in planehits)
                    {
                        if (h && h.transform.CompareTag("Obstacle"))
                            return;
                    }
                    ParticleSystem.MainModule main = ps.main;
                    main.startColor = Color.green;
                    player.localScale = new Vector3(Math.Abs(player.localScale.x) * (1 - 2 * Convert.ToInt32(mousePos.x > player.position.x)),
                        player.localScale.y, player.localScale.z);
                    player.DOKill();
                    player.DOMove(mousePos, Vector3.Distance(mousePos, player.position) / playerSpeed);
                }
                else
                {
                    IPickable maxLayerPickable = null;
                    foreach (RaycastHit2D hit in hits)
                    {
                        if (hit && hit.transform.gameObject.TryGetComponent<IPickable>(out IPickable pickable))
                        {
                            if (maxLayerPickable == null || pickable.PickupLayer > maxLayerPickable.PickupLayer)
                                maxLayerPickable = pickable;
                        }
                    }
                    if (maxLayerPickable != null)
                    {
                        maxLayerPickable.Pick();
                        pickedItem = maxLayerPickable;
                    }
                }
            }
        }

        if (pickedItem != null)
        {
            pickedItem.targetTransform.position = mousePos;
            if (Mouse.current.scroll.y.ReadValue() != 0)
            {
                IRotable rotable = pickedItem as IRotable;
                if (rotable != null)
                {
                    float newZ = pickedItem.targetTransform.rotation.eulerAngles.z + rotable.RotationSpeed * Mouse.current.scroll.y.ReadValue();
                    if (newZ < rotable.RotationSpeed)
                        pickedItem.targetTransform.rotation = Quaternion.Euler(0, 0, rotable.MinAngles);
                    else if (newZ > rotable.MaxAngles)
                        pickedItem.targetTransform.rotation = Quaternion.Euler(0, 0, rotable.MaxAngles);
                    else
                        pickedItem.targetTransform.rotation = Quaternion.Euler(0, 0, newZ);
                }
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && pickedItem != null)
            pickedItem = pickedItem.Drop();
    }

    public void DecreaseRating(int rating)
    {
        this.rating = Max(0, this.rating - rating);
        ratingBar.SetCurrent(this.rating);
    }

    public void PurchaseConfirmed(Basket registredProducts, Basket clientBasket)
    {
        int difference = clientBasket.GetDifference(registredProducts);
        soldDifference += difference;
        productsSold += registredProducts.Price;
        if (difference > 0)
        {
            DecreaseRating((int)(difference * wrongBasketFactor));
            if (rating <= 0)
            {
                loseScreen.SetActive(true);
                return;
            }
        }
        PushQueue();
    }
    private IEnumerator AddClient()
    {
        Client client = clientManager.GetClient();
        int queuePlace = queue.Count;
        queue.AddLast(client);
        Image clientFlagImage = Instantiate(clientFlagPrefab, queueBar).GetComponent<Image>();
        client.SetFlag(clientFlagImage, queueBar.sizeDelta.x / 2, -queueBar.sizeDelta.x / 2, clientManager.clientsSpawnCoordinates);
        yield return StartCoroutine(client.FollowToPlace(clientWaitingAreas[queuePlace].position));
        if (queuePlace == 0) client.OnCheckout();
    }
    public void PushQueue()
    {
        if (currentPush != null)
        {
            StopCoroutine(currentPush);
            currentPush = null;
            StartCoroutine(AddClient());
        }
        currentPush = StartCoroutine(PushQueueRoutine());
    }
    private IEnumerator PushQueueRoutine()
    {
        if (queue.Count == 0) yield break;
        queue.First.Value.Finished();
        queue.RemoveFirst();
        int counter = 0;
        foreach (Client client in queue)
        {
            yield return StartCoroutine(client.FollowToPlace(clientWaitingAreas[counter].position));
            if (counter == 0) client.OnCheckout();
            counter++;
        }
        currentPush = null;
        StartCoroutine(AddClient());
    }

    public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    public void UnlockUpgradeMenu() => equipmentUpgradeMenu.SetActive(true);
    public void LockUpgradeMenu() { }

    private IEnumerator Clock()
    {
        while (true)
        {
            yield return new WaitForSeconds(dayLength / 1440);
            if (currentTime < new TimeSpan(23, 59, 0))
                currentTime += new TimeSpan(0, 1, 0);
            else
            {
                currentTime = new TimeSpan();
                nextDay?.Invoke();
            }
            if (currentTime.Minutes >= 10)
                timeText.text = $"{currentTime.Hours}:{currentTime.Minutes}";
            else
                timeText.text = $"{currentTime.Hours}:0{currentTime.Minutes}";
        }
    }

    public void ResetDayStats()
    {
        productsSold = 0;
        soldDifference = 0;
    }

    public int EnrollSalary(int baseSalary, int soldProductsBonus, int ratingBonus, int differenceFine)
    {
        salaryMenu.SetActive(true);
        baseIncomeText.text = baseSalary.ToString();
        soldProductsBonusText.text = "+" + soldProductsBonus.ToString();
        ratingBonusText.text = "+" + ratingBonus.ToString();
        differenceFineText.text = differenceFine.ToString();
        int result = baseSalary + soldProductsBonus + ratingBonus + differenceFine;
        if (result <= 0)
        {
            resultSalaryText.color = Color.red;
            resultSalaryText.text = result.ToString();
        }
        else if (result > 0)
        {
            resultSalaryText.color = Color.forestGreen;
            resultSalaryText.text = "+" + result.ToString();
        }
        AddCoins(result);
        return result;
    }

    public void AddCoins(int coins)
    {
        this.coins += coins;
        if (this.coins < 0) throw new Exception("");
        coinsCounter.text = "Тенге: " + this.coins.ToString();
    }
}