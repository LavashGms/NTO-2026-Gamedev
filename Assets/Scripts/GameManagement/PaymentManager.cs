using UnityEngine;

public class PaymentManager : MonoBehaviour
{
    public GameObject bankCardPrefab;
    public GameObject GetCardPayment() => Instantiate(bankCardPrefab);
}