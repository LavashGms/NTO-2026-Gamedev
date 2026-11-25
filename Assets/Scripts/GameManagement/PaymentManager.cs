using UnityEngine;
using System.Collections.Generic;

public class PaymentManager : MonoBehaviour
{
    [SerializeField] private StoreCheckout checkout;

    [SerializeField] private PaymentTerminal terminal;
    [SerializeField] private GameObject bankCardPrefab;

    [SerializeField] private CashStorage storage;
    [SerializeField] public CashCurrencyVisualization[] currencies;
    public GameObject[] GetPayment(int price)
    {
        if (Random.Range(0, 2) == 0)
        {
            storage.settedPrice = price;
            int curr = 0;
            int min = currencies[^1].value;
            List<GameObject> spawnedCash = new();
            while (curr < price)
            {
                for (int i = currencies.Length - 1; i >= 0; i--)
                {
                    if (curr + currencies[i].value <= price)
                    {
                        CreateVis(i);
                        min = currencies[i].value;
                        break;
                    }
                    else if (curr + currencies[i].value - price < min)
                    {
                        if (Random.Range(0, 4) == 0)
                        {
                            CreateVis(i);
                            break;
                        }
                    }
                }
            }

            void CreateVis(int n)
            {
                spawnedCash.Add(Instantiate(currencies[n].gameObject));
                CashCurrencyVisualization spawned = spawnedCash[^1].GetComponent<CashCurrencyVisualization>();
                storage.thrownCurrencies.Add(spawned);
                spawned.Set((CashCurrencyVisualization vis) => storage.ClaimCash(vis));
                curr += currencies[n].value;
            }
            return spawnedCash.ToArray();
        }
        else
            return new GameObject[1] { Instantiate(bankCardPrefab) };
    }
}