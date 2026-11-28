using System.Collections.Generic;
using UnityEngine;

public class PaymentManager : MonoBehaviour
{
    [SerializeField] private StoreCheckout checkout;

    [SerializeField] private PaymentTerminal terminal;
    [SerializeField] private GameObject bankCardPrefab;

    [SerializeField] private CashStorage storage;
    [SerializeField] public CashCurrencyVisualization[] currencies;
    public GameObject[] GetPayment(int price)
    {
        if (!terminal.Unlocked || Random.Range(0, 2) == 0)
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
                        CreateCashVis(i);
                        min = currencies[i].value;
                        break;
                    }
                    else if (curr + currencies[i].value - price < min)
                    {
                        if (Random.Range(0, 4) == 0)
                        {
                            CreateCashVis(i);
                            break;
                        }
                    }
                }
            }

            void CreateCashVis(int index)
            {
                spawnedCash.Add(Instantiate(currencies[index].gameObject));
                CashCurrencyVisualization spawned = spawnedCash[^1].GetComponent<CashCurrencyVisualization>();
                storage.thrownCurrencies.Add(spawned);
                spawned.Set((CashCurrencyVisualization vis) => storage.ClaimCash(vis));
                spawned.SetLayer(ILayerSortable.defaultLayer + spawnedCash.Count - 1);
                curr += currencies[index].value;
            }
            return spawnedCash.ToArray();
        }
        else
            return new GameObject[1] { Instantiate(bankCardPrefab) };
    }
}