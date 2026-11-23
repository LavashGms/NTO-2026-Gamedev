using UnityEngine;
using System.Collections;

public class PaymentTerminal : MonoBehaviour, IRotable
{
    [SerializeField] private StoreCheckout checkout;
    [Header("Stats")]
    [SerializeField] float scanSpeed;
    [Header("IRotable interface")]
    [SerializeField] private float rotationSpeed;
    public float RotationSpeed { get => rotationSpeed; }
    public float MaxAngles { get => 360; }
    public Transform targetTransform => transform;

    private Coroutine scanProcess;
    private GameObject scanningCard;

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