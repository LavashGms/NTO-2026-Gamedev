using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
using System.Collections;
using System;
using TMPro;
using RoamMoon.SimpleOutline;

public class StoreCheckout : MonoBehaviour, IBarcodeReader, IPointerResponsable
{
    [Header("Baskets")]
    [SerializeField] private GameObject basketVisualizationPrefab;
    [SerializeField] private Vector2 minBasketPosition;
    [SerializeField] private Vector2 maxBasketPosition;
    [SerializeField] private float basketZRotationDiapason;

    private DefaultClient servicedClient;
    private BasketVisualization currentBasket;

    [Header("Cash register")]
    [SerializeField] private GameObject cashRegister;

    [Header("Products list")]
    [SerializeField] private RectTransform registerLogList;
    [SerializeField] private GameObject listLogPrefab;
    [SerializeField] private float logsDistance;
    private Basket productListBacket = new Basket(0);

    [Header("Payment")]
    [SerializeField] private GameObject paymentAwaitScreen;
    [SerializeField] private TextMeshProUGUI purchaseSumText;
    public bool awaitPayment;
    [SerializeField] private Vector2 minPaymentPos;
    [SerializeField] private Vector2 maxPaymentPos;
    private List<GameObject> currentPaymentMethods = new();

    [Header("Income")]
    [SerializeField] private float wrongBasketRatingFactor;
    [SerializeField] private float soldProductsBonusFactor;
    [SerializeField] private float differenceFineFactor;

    [Header("Errors")]
    [SerializeField] private TextMeshProUGUI errorsText;
    [SerializeField] private float errorsLifetime;
    private Coroutine currentLog;

    [Header("Zoom")]
    [SerializeField] private GameObject queueBar;
    [SerializeField] private float zoomSpeed;
    [SerializeField] private float zoomPower;
    [SerializeField] private Vector2 zoomCoordinates;
    private bool zoomed;

    [Header("Help")]
    [SerializeField] private SpriteOutlineEffect helpMarker;

    private void Start()
    {
        cashRegister.SetActive(false);
        ClearProductList();
    }

    public void PointerEnter()
    {
        if (!zoomed)
        {
            helpMarker.enabled = true;
            GameManager.singleton.LogHelp("нажмите, чтобы приблизить камеру");
        }
    }
    public void PointerExit()
    {
        helpMarker.enabled = false;
        GameManager.singleton.HideHelp();
    }
    public IPointerResponsable ConfirmPointerEnter() => zoomed ? null : this;
    private void OnMouseDown()
    {
        if (!zoomed && GameManager.singleton.pickedItem == null)
        {
            Vector3 currCameraPos = Camera.main.transform.position;
            float currZoom = Camera.main.orthographicSize;
            Camera.main.DOOrthoSize(zoomPower, zoomSpeed);
            Camera.main.transform.DOMove(new Vector3(zoomCoordinates.x, zoomCoordinates.y, currCameraPos.z), zoomSpeed).OnComplete(() => queueBar.SetActive(true));
            zoomed = true;
            ExitMultitaskButton.instance.AddAction(() =>
            {
                queueBar.SetActive(false);
                Camera.main.DOOrthoSize(currZoom, zoomSpeed);
                Camera.main.transform.DOMove(currCameraPos, zoomSpeed);
                zoomed = false;
            });
        }
    }

    public void SetClient(DefaultClient client)
    {
        servicedClient = client;
        AddBasket(client.basket);
    }
    public void AddBasket(Basket basket)
    {
        if (currentBasket != null) throw new Exception("basket already setted");
        GameObject visualization = Instantiate(basketVisualizationPrefab, transform);
        visualization.transform.localPosition = new Vector3(UnityEngine.Random.Range(minBasketPosition.x, maxBasketPosition.x), UnityEngine.Random.Range(minBasketPosition.y, maxBasketPosition.y), transform.position.z);
        visualization.transform.rotation = Quaternion.Euler(0, 0, UnityEngine.Random.Range(-basketZRotationDiapason, basketZRotationDiapason));
        currentBasket = visualization.GetComponent<BasketVisualization>();
        currentBasket.Set(basket, this);
        cashRegister.SetActive(true);
    }

    public void ConfirmPurchase()
    {
        if (awaitPayment)
        {
            LogMessage("ожидание оплаты", Color.red, errorsLifetime);
            return;
        }
        if (productListBacket.ProductCount == 0) return;
        awaitPayment = true;
        ClearProductList();

        paymentAwaitScreen.SetActive(true);
        servicedClient.GetPayment(productListBacket.Price);
       
        purchaseSumText.text = productListBacket.Price.ToString() + " тенге";

        foreach (Transform child in currentBasket.transform)
        {
            if (child.TryGetComponent(out ProductVisualization vis))
                currentBasket.PlaceProduct(vis);
        }
    }

    public void ThrowPaymentMethod(params GameObject[] methods)
    {
        foreach (GameObject method in methods)
        {
            method.transform.DOMove(transform.TransformPoint(new Vector3(UnityEngine.Random.Range(minPaymentPos.x, maxPaymentPos.x), UnityEngine.Random.Range(minPaymentPos.y, maxPaymentPos.y), 0)), 0.1f);
            currentPaymentMethods.Add(method);
        }
    }

    public void ApplyPayment()
    {
        if (!awaitPayment) return;
        awaitPayment = false;
        paymentAwaitScreen.SetActive(false);

        foreach (GameObject method in currentPaymentMethods)
            Destroy(method);
        currentPaymentMethods.Clear();
        int difference = servicedClient.basket.GetDifference(productListBacket);
        SalaryManager.AddToSalaryLine(SalaryManager.SalaryLineName(SalaryManager.SalaryLine.ProductsBonus), (int)(productListBacket.Price * soldProductsBonusFactor));
        if (difference > 0)
        {
            SalaryManager.AddToSalaryLine(SalaryManager.SalaryLineName(SalaryManager.SalaryLine.DifferenceFine), -(int)(difference * differenceFineFactor));
            GameManager.singleton.DecreaseRating((int)(difference * wrongBasketRatingFactor));
        }

        productListBacket.Clear();
        GameManager.singleton.ClientServiced();
        Destroy(currentBasket.gameObject);
        cashRegister.SetActive(false);
    }

    private void ClearProductList()
    {
        foreach (Transform child in registerLogList)
            Destroy(child.gameObject);
    }
    public void Read(Product product)
    {
        if (awaitPayment)
        {
            LogMessage("ожидание оплаты", Color.red, errorsLifetime);
            return;
        }
        productListBacket.AddProduct(product);
        foreach (Transform child in registerLogList)
        {
            if (child.TryGetComponent(out PurchaseLog logScript))
            {
                if (logScript.ProductEquals(product))
                {
                    logScript.Add();
                    return;
                }
            }
        }
        GameObject log = Instantiate(listLogPrefab, registerLogList.transform);
        log.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -logsDistance * (registerLogList.childCount - 1));
        log.GetComponent<PurchaseLog>().Set(product);
    }
    public void Read(Product product, int uniqueId) => Read(product);
    public void Read(string message, IBarcodeReader.MessageStatus status) => LogMessage(message, Color.red, errorsLifetime);

    public void LogMessage(string message, Color textColor, float logTime)
    {
        if (currentLog != null) StopCoroutine(currentLog);
        currentLog = StartCoroutine(LogMessageRoutine(message, textColor, logTime));
    }
    private IEnumerator LogMessageRoutine(string message, Color textColor, float logTime)
    {
        errorsText.text = message;
        errorsText.color = textColor;
        yield return new WaitForSecondsRealtime(logTime);
        errorsText.text = "";
        currentLog = null;
    }
}