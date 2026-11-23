using UnityEngine;
using UnityEngine.InputSystem;

public class BarcodeScanerBase : MonoBehaviour, IRotable
{
    [SerializeField] private SpriteRenderer renderer;
    [SerializeField] private Sprite sprite;
    [SerializeField] private StoreCheckout storeCheckout;

    [SerializeField] private Transform scanner;
    [SerializeField] private Transform scanLine;
    [SerializeField] private SpriteRenderer scanLineRenderer;

    [Header("IRotable interface")]
    [SerializeField] private float rotationSpeed;
    public float RotationSpeed { get => rotationSpeed; }

    private bool scanMode;
    private Barcode scanningBarcode;

    public Transform targetTransform => scanner;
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

    void Update()
    {
        if (scanMode)
        {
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
                        barcode.Read(storeCheckout, scanLine.transform.position, scanLine.transform.rotation.eulerAngles.z, SpriteRenderingArea.GetGlobalSpriteScale(scanLineRenderer).x);
                        break;
                    }
                }
            }
        }
    }
}