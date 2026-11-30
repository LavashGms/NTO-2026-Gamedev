using UnityEngine;
using System.Collections.Generic;

public class AnalystClient : Client
{
    [SerializeField] private int positionsCount;

    [SerializeField] private int minSale;
    [SerializeField] private int maxSale;

    [SerializeField] private int minDemand;
    [SerializeField] private int maxDemand;

    public override void OnCheckout()
    {
        base.OnCheckout();
        List<Sale> sales = new List<Sale>();
        for (int i = 0; i < positionsCount; i++)
            sales.Add(new Sale(ProductsStorage.singleton.GetRandomProduct(), Random.Range(minSale, maxSale + 1), Random.Range(minDemand, maxDemand + 1)));
        GameManager.singleton.SetSalesList(sales);
    }
}