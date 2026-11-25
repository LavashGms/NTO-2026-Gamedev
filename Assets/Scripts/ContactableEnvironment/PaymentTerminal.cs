using UnityEngine;
using System.Collections;
using System;

public class PaymentTerminal : MonoBehaviour, IRotable, IUpgradeable
{
    [SerializeField] private StoreCheckout checkout;
    [Header("Stats")]
    [SerializeField] float scanSpeed;
    [Header("IRotable interface")]
    [SerializeField] private float rotationSpeed;
    public float RotationSpeed { get => rotationSpeed; }
    public float MinAngles { get => -360; }
    public float MaxAngles { get => 360; }
    public Transform targetTransform => transform;

    [Header("Upgrade info")]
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
        return scanSpeedLevels[level - 1].ToString();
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

    private Coroutine scanProcess;
    private GameObject scanningCard;

    void Start()
    {
        scanSpeed = scanSpeedLevels[0];
        GameManager.singleton.upgradePositions.Add(this);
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