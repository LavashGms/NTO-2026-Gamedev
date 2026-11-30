using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System;

public class CashStorage : MonoBehaviour, IPointerResponsable
{
    [SerializeField] private StoreCheckout checkout;
    [SerializeField] private PaymentManager paymentManager;
    [SerializeField] private float wrongChangeFine;

    [SerializeField] private GameObject changeMenu;
    [NonSerialized] public List<CashCurrencyVisualization> thrownCurrencies = new();
    [SerializeField] private ScrollSlider storageScrollSlider;
    [SerializeField] private AudioSource openSound;
    [SerializeField] private AudioSource closeSound;

    [Header("Claimed list")]
    [SerializeField] private GameObject cashCurrencyCounterPrefab;
    [SerializeField] private RectTransform cashCurrencyCountersList;
    [SerializeField] private float elementsDistance;
    private Dictionary<int, CashCurrencyCounter> claimedCurrenciesCounters = new();

    [Header("Change list")]
    [SerializeField] private TextMeshProUGUI[] changeCurrenciesTexts;
    [SerializeField] private int[] changeValues;
    private int[] currentChangeCounts;

    [NonSerialized] public int settedPrice;
    private int claimedPrice;
    private int currentChange;

    [Header("Help")]
    [SerializeField] private RoamMoon.SimpleOutline.SpriteOutlineEffect helpMarker;

    private void Start() => _Reset();

    private void OnMouseDown()
    {
        if (thrownCurrencies.Count == 0 && checkout.awaitPayment)
        {
            openSound.Play();
            changeMenu.SetActive(true);
        }
        else
            GameManager.singleton.LogHelp("касса не ожидает оплаты");
    }

    public void PointerEnter()
    {
        if (thrownCurrencies.Count == 0 && checkout.awaitPayment)
            helpMarker.enabled = true;
        GameManager.singleton.LogHelp("рассчитать сдачу");
    }
    public void PointerExit()
    {
        helpMarker.enabled = false;
        GameManager.singleton.HideHelp();
    }

    private void _Reset()
    {
        settedPrice = 0;
        claimedPrice = 0;
        currentChange = 0;
        currentChangeCounts = new int[paymentManager.currencies.Length];
        foreach (var tmp in changeCurrenciesTexts)
            tmp.text = "";
        foreach (var kvp in claimedCurrenciesCounters)
            Destroy(kvp.Value.gameObject);
        claimedCurrenciesCounters.Clear();
        storageScrollSlider.SetSlider(0);
    }

    public void ClaimCash(CashCurrencyVisualization vis)
    {
        claimedPrice += vis.value;
        if (claimedCurrenciesCounters.ContainsKey(vis.value))
            claimedCurrenciesCounters[vis.value].Add(1);
        else
        {
            GameObject obj = Instantiate(cashCurrencyCounterPrefab, cashCurrencyCountersList);
            obj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -elementsDistance * claimedCurrenciesCounters.Count);
            CashCurrencyCounter counter = obj.GetComponent<CashCurrencyCounter>();
            counter.Set(vis.renderer.sprite, vis.value);
            claimedCurrenciesCounters.Add(vis.value, counter);
            storageScrollSlider.SetSlider(claimedCurrenciesCounters.Count);
        }
        thrownCurrencies.Remove(vis);
        Destroy(vis.gameObject);
        if (thrownCurrencies.Count == 0 && checkout.awaitPayment)
            helpMarker.enabled = true;
    }

    public void AddChange(int pos) => ChangeCurrencyCount(pos, 1);
    public void DecreaseChange(int pos) => ChangeCurrencyCount(pos, -1);

    public void ChangeCurrencyCount(int pos, int value)
    {
        if (currentChangeCounts[pos] + value >= 0)
        {
            currentChangeCounts[pos] += value;
            changeCurrenciesTexts[pos].text = currentChangeCounts[pos] > 0 ? "x " + currentChangeCounts[pos].ToString() : "";
            currentChange += changeValues[pos] * value;
        }
    }

    public void Apply()
    {
        closeSound.Play();
        if (settedPrice != claimedPrice - currentChange)
            SalaryManager.AddToSalaryLine(SalaryManager.SalaryLineName(SalaryManager.SalaryLine.WrongChange), -(int)(Math.Abs(claimedPrice - settedPrice - currentChange) * wrongChangeFine));
        checkout.ApplyPayment();
        changeMenu.SetActive(false);
        _Reset();
    }
}