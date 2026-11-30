using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class BarcodeScanerBase : MonoBehaviour, IRotable, IUpgradeable, IPointerResponsable
{
    [SerializeField] private SpriteRenderer renderer;
    [SerializeField] private Sprite sprite;
    [SerializeField] private StoreCheckout storeCheckout;

    [SerializeField] private Transform scanner;
    [SerializeField] private Transform scanLine;
    [SerializeField] private SpriteRenderer scanLineRenderer;
    [SerializeField] private AudioSource audioSource;

    [Header("IRotable interface")]
    [SerializeField] private float rotationSpeed;
    public float RotationSpeed { get => rotationSpeed; }
    public float MinAngles { get => -360; }
    public float MaxAngles { get => 360; }
    private bool scanMode;
    private Barcode scanningBarcode;
    public Transform targetTransform => scanner;

    [Header("Help")]
    [SerializeField] private RoamMoon.SimpleOutline.SpriteOutlineEffect helpMarker;
    private bool pointerEntered;

    public void PointerEnter()
    {
        helpMarker.enabled = true;
        pointerEntered = true;
        if (!scanMode)
            GameManager.singleton.LogHelp("сканер штрих кодов");
        else
            GameManager.singleton.LogHelp("вернуть сканер на место");
    }
    public void PointerExit()
    {
        helpMarker.enabled = false;
        GameManager.singleton.HideHelp();
        pointerEntered = false;
    }
    public IPointerResponsable ConfirmPointerEnter() => GameManager.singleton.pickedItem == null || GameManager.singleton.pickedItem == (IPickable)this ? this : null;

    public void Pick()
    {
        scanMode = true;
        scanner.gameObject.SetActive(true);
        renderer.sprite = null;
    }
    public IPickable Drop()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        mousePosition.z = transform.position.z;
        if (GetComponent<BoxCollider2D>().OverlapPoint(mousePosition))
        {
            scanner.position = transform.position;
            scanner.rotation = Quaternion.Euler(0, 0, 0);
            scanMode = false;
            scanner.gameObject.SetActive(false);
            renderer.sprite = sprite;
            return null;
        }
        return this;
    }

    [Header("Upgrade stats")]
    [SerializeField] private float accuracy;
    [SerializeField] private float[] scanAccuracyLevels;
    public int CurrentLevel { get => Array.FindIndex(scanAccuracyLevels, (x) => x == accuracy) + 1; }
    public int MaxLevel { get => scanAccuracyLevels.Length; }
    public (Sprite icon, string header, string description) UpgradeInfo
    { get => (scanner.GetComponent<SpriteRenderer>().sprite, "Сканер", "Погрешность угла сканирования"); }
    public int CalculateUpgradePrice(int level) => level * level * 100;
    public string ReadValue(int level)
    {
        if (level > scanAccuracyLevels.Length)
            return "-";
        return scanAccuracyLevels[level - 1].ToString() + "°";
    }
    public void Upgrade()
    {
        int price = CalculateUpgradePrice(CurrentLevel);
        if (CurrentLevel <= scanAccuracyLevels.Length && GameManager.singleton.coins >= price)
        {
            GameManager.singleton.AddCoins(-price);
            accuracy = scanAccuracyLevels[CurrentLevel];
        }
    }

    void Start()
    {
        accuracy = scanAccuracyLevels[0];
        GameManager.singleton.upgradePositions.Add(this);
    }

    void Update()
    {
        if (scanMode)
        {
            if (!pointerEntered)
                GameManager.singleton.LogHelp("Используйте колесо мыши, чтобы подобрать угол сканирования штрих кода");
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                int highestBarcodeLayer = int.MinValue;
                RaycastHit2D[] hits = Physics2D.RaycastAll(scanLine.transform.position, Vector3.forward);
                if (hits.Length > 0)
                {
                    foreach (RaycastHit2D hit in hits)
                    {
                        if (hit.transform.gameObject.TryGetComponent(out Barcode barcode))
                        {
                            if (barcode.TryGetComponent<SpriteRenderer>(out SpriteRenderer renderer) && renderer.sortingOrder > highestBarcodeLayer)
                                scanningBarcode = barcode;
                        }
                    }
                }
            }
            if (Mouse.current.leftButton.wasReleasedThisFrame)
                Scan();
        }
    }

    private void Scan()
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(scanLine.transform.position, Vector3.forward);
        if (hits.Length > 0)
        {
            foreach (RaycastHit2D hit in hits)
            {
                if (hit.transform.gameObject.TryGetComponent(out Barcode barcode))
                {
                    if (barcode == scanningBarcode)
                    {
                        audioSource.Play();
                        barcode.Read(storeCheckout, scanLine.transform, accuracy);
                        break;
                    }
                }
            }
        }
    }
}