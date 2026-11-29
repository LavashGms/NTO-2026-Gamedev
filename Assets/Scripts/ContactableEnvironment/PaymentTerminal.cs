using UnityEngine;
using System.Collections;
using System;

public class PaymentTerminal : MonoBehaviour, IRotable, IUpgradeable, IPointerResponsable
{
    [SerializeField] private StoreCheckout checkout;
    [Header("Stats")]
    [SerializeField] float scanSpeed;

    private Coroutine scanProcess;
    private GameObject scanningCard;

    [Header("Help")]
    [SerializeField] private RoamMoon.SimpleOutline.SpriteOutlineEffect helpMarker;

    [Header("IRotable interface")]
    [SerializeField] private float rotationSpeed;
    public float RotationSpeed { get => rotationSpeed; }
    public float MinAngles { get => -360; }
    public float MaxAngles { get => 360; }
    public Transform targetTransform => transform;

    [Header("Upgrade info")]
    [SerializeField] private int terminalPrice;
    public bool Unlocked { get; private set; }
    [SerializeField] private float[] scanSpeedLevels;
    public int CurrentLevel { get => Array.FindIndex(scanSpeedLevels, (x) => x == scanSpeed) + 1; }
    public int MaxLevel { get => scanSpeedLevels.Length; }
    public (Sprite icon, string header, string description) UpgradeInfo 
    { get => (GetComponent<SpriteRenderer>().sprite, "Терминал оплаты", "Скорость чтения карты"); }
    public int CalculateUpgradePrice(int level) => level * level * 100;
    public string ReadValue(int level)
    {
        if (level > scanSpeedLevels.Length)
            return "-";
        return scanSpeedLevels[level - 1].ToString() + " сек";
    }
    public void Upgrade()
    {
        int price = CalculateUpgradePrice(CurrentLevel);
        if (CurrentLevel <= scanSpeedLevels.Length && GameManager.singleton.coins >= price)
        {
            GameManager.singleton.AddCoins(-price);
            scanSpeed = scanSpeedLevels[CurrentLevel];
        }
    }
    public void Unlock()
    {
        Unlocked = true;
        gameObject.SetActive(true);
        GameManager.singleton.AddToUpgradeMenu(this);
    }
    class PaymentTerminalLocker : IUpgradeable
    {
        private PaymentTerminal terminal;
        private int terminalPrice;

        public PaymentTerminalLocker(PaymentTerminal terminal, int price)
        {
            this.terminal = terminal;
            this.terminalPrice = price;
        }

        public int CurrentLevel { get => Convert.ToInt32(terminal.Unlocked); }
        public int MaxLevel { get => 1; }
        public (Sprite icon, string header, string description) UpgradeInfo
        { get => (terminal.UpgradeInfo.icon, "Терминал безналичного расчёта", "Разблокировать оплату по карте"); }
        public int CalculateUpgradePrice(int level) => terminalPrice;
        public string ReadValue(int level)
        {
            if (level > 1)
                return "-";
            return level == 0 ? "закрыто" : "открыто";
        }
        public void Upgrade()
        {
            terminal.Unlock();
            GameManager.singleton.AddCoins(-terminalPrice);
        }
    }

    public void PointerEnter()
    {
        helpMarker.enabled = true;
        GameManager.singleton.LogHelp("терминал безналичного расчёта");
    }
    public void PointerExit()
    {
        helpMarker.enabled = false;
        GameManager.singleton.HideHelp();
    }
    public IPointerResponsable ConfirmPointerEnter() => GameManager.singleton.pickedItem == null || GameManager.singleton.pickedItem == (IPickable)this ? this : null;

    void Start()
    {
        scanSpeed = scanSpeedLevels[0];
        GameManager.singleton.upgradePositions.Add(new PaymentTerminalLocker(this, terminalPrice));
        gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("BankCard") && scanProcess == null)
        {
            scanningCard = other.gameObject;
            scanProcess = StartCoroutine(Scan());
            checkout.LogMessage("чтение карты...", Color.black, scanSpeed);
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (scanProcess != null && other.gameObject == scanningCard)
        {
            StopCoroutine(scanProcess);
            scanProcess = null;
            scanningCard = null;
            checkout.LogMessage("", Color.black, 0);
        }
    }

    private IEnumerator Scan()
    {
        yield return new WaitForSeconds(scanSpeed);
        scanProcess = null;
        checkout.ApplyPayment();
    }
}