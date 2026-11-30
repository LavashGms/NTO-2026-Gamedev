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
    [SerializeField] private bool logQueue;

    [SerializeField] private AudioSource[] backGroundSoundtracks;

    [Header("Shop parts")]
    public StoreCheckout checkout;

    [Header("Stats")]
    [Header("Rating")]
    [SerializeField] private StatBar ratingBar;
    [field: SerializeField] public float rating { get; private set; }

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
    [SerializeField] private GameObject hideUIButton;
    private GameObject currentScreen;
    [Header("Upgrade menu")]
    [SerializeField] private GameObject equipmentUpgradeMenu;
    [SerializeField] private GameObject upgradePositionPrefab;
    [SerializeField] private Transform upgradePositionsList;
    [SerializeField] private ScrollSlider upgradeMenuSlider;
    [NonSerialized] public List<IUpgradeable> upgradePositions = new List<IUpgradeable>();

    [Header("Salary income")]
    [SerializeField] private GameObject salaryMenu;
    [SerializeField] private GameObject salaryLinePrefab;
    [SerializeField] private Transform salaryLinesList;
    [SerializeField] private ScrollSlider salaryLinesSlider;
    [SerializeField] public TextMeshProUGUI resultText;
    [SerializeField] public TextMeshProUGUI managerMessageText;

    [Header("Sales menu")]
    [SerializeField] private GameObject salesMenu;
    [SerializeField] private GameObject salePositionPrefab;
    [SerializeField] private Transform salePositionsList;
    [SerializeField] private float salaryPositionsDistance;

    [Header("Help")]
    [SerializeField] private TextMeshProUGUI helpText;

    [Header("Player movement")]
    [SerializeField] private Transform player;
    [SerializeField] private int playerSpeed;
    [SerializeField] private GameObject moveTargetParticles;

    [Header("Clients")]
    [SerializeField] private GameObject clientPrefab;
    [SerializeField] private Transform[] clientWaitingAreas;
    [SerializeField] private RectTransform queueBar;
    [SerializeField] private GameObject clientFlagPrefab;

    private LinkedList<Client> queue = new LinkedList<Client>();
    private Coroutine currentPush = null;
    private Coroutine fillQueueRoutine;
    private bool pushRequired = false;

    // mouse events
    private IPointerResponsable pointerEnteredItem;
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
        StartCoroutine(PlaySoundtrack(UnityEngine.Random.Range(0, backGroundSoundtracks.Length)));
        StartCoroutine(FillQueueRoutine());
        AddCoins(0);
        HideHelp();
    }
    private IEnumerator FillQueueRoutine()
    {
        while (true)
        {
            if (queue.Count < clientWaitingAreas.Length)
                yield return StartCoroutine(AddClient());
            yield return null;
        }
    }
    void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        RaycastHit2D[] hits = Physics2D.RaycastAll(mousePos, Vector3.forward);
        mousePos.z = 0;
        if (!UIExtensions.IsPointerOverContactableUI())
        {
            IPointerResponsable highesLayerResponsable = null;
            foreach (RaycastHit2D hit in hits)
            {
                if (hit.transform.TryGetComponent(out IPointerResponsable responsable))
                {
                    if (highesLayerResponsable == null || responsable.Layer > highesLayerResponsable.Layer)
                        highesLayerResponsable = responsable.ConfirmPointerEnter();
                }
            }
            if (highesLayerResponsable != pointerEnteredItem)
            {
                pointerEnteredItem?.PointerExit();
                pointerEnteredItem = highesLayerResponsable;
                pointerEnteredItem?.PointerEnter();
            }
        }
        if (pickedItem == null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame && !UIExtensions.IsPointerOverContactableUI())
            {
                if (hits.Length == 0)
                {
                    ParticleSystem ps = Instantiate(moveTargetParticles, mousePos, moveTargetParticles.transform.rotation).GetComponent<ParticleSystem>();
                    RaycastHit2D[] planeHits = Physics2D.RaycastAll(player.position, mousePos - player.position, Vector3.Distance(mousePos, player.position));
                    foreach (RaycastHit2D h in planeHits)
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
                    IClickable maxLayerClickable = null;
                    foreach (RaycastHit2D hit in hits)
                    {
                        if (hit && hit.transform.gameObject.TryGetComponent<IPickable>(out IPickable pickable))
                        {
                            if (maxLayerPickable == null || pickable.Layer > maxLayerPickable.Layer)
                                maxLayerPickable = pickable;
                        }
                        if (hit.transform.gameObject.TryGetComponent(out IClickable clickable))
                        {
                            if (maxLayerClickable == null || clickable.Layer > maxLayerClickable.Layer)
                                maxLayerClickable = clickable;
                        }
                    }

                    if (maxLayerClickable != null && maxLayerPickable == null || maxLayerClickable?.Layer > maxLayerPickable?.Layer)
                        maxLayerClickable.Click();
                    else if (maxLayerPickable != null && maxLayerClickable == null || maxLayerPickable?.Layer >= maxLayerClickable?.Layer)
                    {
                        maxLayerPickable.Pick();
                        pickedItem = maxLayerPickable;
                    }
                }
            }
        }

        if (pickedItem != null)
        {
            if (pickedItem.targetTransform == null)
            {
                pickedItem = null;
                goto endif;
            }
            pickedItem.targetTransform.position = mousePos;
            if (Mouse.current.scroll.y.ReadValue() != 0)
            {
                IRotable rotable = pickedItem as IRotable;
                if (rotable != null)
                {
                    float newZ = pickedItem.targetTransform.rotation.eulerAngles.z + rotable.RotationSpeed * Mouse.current.scroll.y.ReadValue();
                    if (newZ < rotable.MinAngles)
                        pickedItem.targetTransform.rotation = Quaternion.Euler(0, 0, rotable.MinAngles);
                    else if (newZ > rotable.MaxAngles)
                        pickedItem.targetTransform.rotation = Quaternion.Euler(0, 0, rotable.MaxAngles);
                    else
                        pickedItem.targetTransform.rotation = Quaternion.Euler(0, 0, newZ);
                }
            }
        }
    endif:

        if (Mouse.current.leftButton.wasReleasedThisFrame && pickedItem != null)
            pickedItem = pickedItem.Drop();
    }

    public void DecreaseRating(int rating)
    {
        this.rating = Max(0, this.rating - rating);
        ratingBar.SetCurrent(this.rating);
        if (this.rating <= 0)
        {
            loseScreen.SetActive(true);
            return;
        }
    }

    private IEnumerator AddClient()
    {
        Client client = clientManager.GetClient();
        int queuePlace = queue.Count;
        queue.AddLast(client);
        Image clientFlagImage = Instantiate(clientFlagPrefab, queueBar).GetComponent<Image>();
        client.inQueue = true;
        client.SetFlag(clientFlagImage, queueBar.sizeDelta.x / 2, -queueBar.sizeDelta.x / 2, clientManager.clientsSpawnCoordinates);
        StartCoroutine(client.FollowToPlace(clientWaitingAreas[queuePlace].position));
        yield return new WaitForSeconds(client.MoveTime(clientWaitingAreas[queuePlace].position));
        if (queuePlace == 0) client.OnCheckout();
    }
    public bool RemoveClient(Client client)
    {
        if (queue.Contains(client))
        {
            queue.Remove(client);
            client.Finished(false);
            return true;
        }
        return false;
    }
    public int FindQueueIndex(Client clinent, int unexistsValue = -1)
    {
        int index = 0;
        foreach (Client c in queue)
        {
            if (c == clinent) return index;
            index++;
        }
        return unexistsValue;
    }
    public void ClientServiced()
    {
        if (queue.Count > 0 && rating > 0)
        {
            Client first = queue.First.Value;
            queue.RemoveFirst();
            first.Finished(true);
        }
    }
    public void PushQueue()
    {
        if (currentPush == null)
            currentPush = StartCoroutine(PushQueueRoutine());
        else
            pushRequired = true;
    }
    private IEnumerator PushQueueRoutine()
    {
        pushRequired = false;
        if (logQueue) Debug.Log("New push ///////////");
        List<Client> bakedQueue = new(queue.Count);
        foreach (Client client in queue)
        {
            bakedQueue.Add(client);
            if (logQueue) Debug.Log(client.GetType().ToString());
        }
        for (int i = 0; i < bakedQueue.Count; i++)
        {
            if (bakedQueue[i].inQueue)
            {
                yield return StartCoroutine(bakedQueue[i].FollowToPlace(clientWaitingAreas[i].position));
                yield return null;
                if (i == 0 && !bakedQueue[i].onCheckout) bakedQueue[i].OnCheckout();
            }
        }
        currentPush = null;
        if (logQueue) Debug.Log("Push finished \\\\\\\\\\\\\\");
        //FillQueue();
        if (pushRequired)
            PushQueue();
    }

    public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    public void UnlockUpgradeMenu()
    {
        foreach (Transform child in upgradePositionsList)
            Destroy(child.gameObject);
        int counter = 0;
        foreach (IUpgradeable upgradeable in upgradePositions)
        {
            CreateUpgradePosVis(upgradeable, counter);
            counter++;
        }
        upgradeMenuSlider.SetSlider(counter + 1);
        equipmentUpgradeMenu.SetActive(true);
        SetCurrentScreen(equipmentUpgradeMenu);
    }
    public void LockUpgradeMenu()
    {
        equipmentUpgradeMenu.SetActive(false);
        SetCurrentScreen(null);
    }
    public void AddToUpgradeMenu(IUpgradeable upgradeable)
    {
        if (!upgradePositions.Contains(upgradeable))
        {
            upgradePositions.Add(upgradeable);
            if (equipmentUpgradeMenu.activeSelf)
            {
                CreateUpgradePosVis(upgradeable, upgradePositionsList.childCount);
                upgradeMenuSlider.SetSlider(upgradePositionsList.childCount);
            }
        }
    }
    private void CreateUpgradePosVis(IUpgradeable upgradeable, int posInList)
    {
        UpgradePosition positionVis = Instantiate(upgradePositionPrefab, upgradePositionsList.transform).GetComponent<UpgradePosition>();
        positionVis.Set(upgradeable);
        RectTransform visRect = positionVis.GetComponent<RectTransform>();
        visRect.anchoredPosition = new Vector2(0, -upgradeMenuSlider.elementsDistance * posInList);
    }

    private void SetCurrentScreen(GameObject screen)
    {
        currentScreen?.SetActive(false);
        currentScreen = screen;
        hideUIButton.SetActive(screen != null);
    }
    public void LockCurrentScreen() => SetCurrentScreen(null);
    public void HideCurrentScreen() => currentScreen.SetActive(!currentScreen.activeSelf);

    private IEnumerator Clock()
    {
        while (true)
        {
            if (rating <= 0) yield break;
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

    public int EnrollSalary(Dictionary<string, int> salaryLines)
    {
        foreach (Transform child in salaryLinesList)
            Destroy(child.gameObject);
        salaryMenu.SetActive(true);
        int result = 0;
        int counter = 0;
        foreach (var kvp in salaryLines)
        {
            SalaryLine line = Instantiate(salaryLinePrefab, salaryLinesList.transform).GetComponent<SalaryLine>();
            line.Set(kvp.Key, kvp.Value);
            RectTransform lineRect = line.GetComponent<RectTransform>();
            lineRect.anchoredPosition = new Vector2(0, -salaryLinesSlider.elementsDistance * counter);
            result += kvp.Value;
            counter++;
        }
        counter++;
        resultText.text = result.ToString();
        if (result > 0)
            resultText.color = Color.forestGreen;
        else
            resultText.color = Color.red;
        salaryLinesSlider.SetSlider(salaryLines.Count);
        AddCoins(result);
        SetCurrentScreen(salaryMenu);
        return result;
    }

    public void SetSalesList(List<Sale> proposedSales)
    {
        foreach (Transform child in salePositionsList)
            Destroy(child.gameObject);
        salesMenu.SetActive(true);
        int counter = 0;
        foreach (var s in proposedSales)
        {
            SalePosition pos = Instantiate(salePositionPrefab, salePositionsList.transform).GetComponent<SalePosition>();
            pos.Set(s);
            RectTransform posRect = pos.GetComponent<RectTransform>();
            posRect.anchoredPosition = new Vector2(0, -salaryPositionsDistance * counter);
            counter++;
        }
        SetCurrentScreen(salesMenu);
    }

    public void AddCoins(int coins)
    {
        this.coins += coins;
        if (this.coins < 0)
            DecreaseRating((int)rating);
        coinsCounter.text = "Тенге: " + this.coins.ToString();
    }

    public void LogHelp(string message) => helpText.text = message;
    public void HideHelp() => helpText.text = "";

    private IEnumerator PlaySoundtrack(int index)
    {
        backGroundSoundtracks[index].Play();
        yield return new WaitForSeconds(backGroundSoundtracks[index].clip.length + 1);
        int next = index + UnityEngine.Random.Range(1, backGroundSoundtracks.Length);
        if (next >= backGroundSoundtracks.Length) next -= backGroundSoundtracks.Length;
        StartCoroutine(PlaySoundtrack(next));
    }
}