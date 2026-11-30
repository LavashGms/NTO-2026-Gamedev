using UnityEngine;
using System.Collections.Generic;
using System;

public class ProductsStorage : MonoBehaviour
{
    public static ProductsStorage singleton;
    public List<Product> defaultProducts;
    [SerializeField] private float nullChanceFactor;
    [SerializeField] private int chanceUpgrader;

    [SerializeField] private Transform barcodeParametersReader;
    [SerializeField] private int wrirteIndex;

    public Product GetRandomProduct() => defaultProducts[UnityEngine.Random.Range(0, defaultProducts.Count)];
    public Product SelectRandomProduct(bool includeNull)
    {
        int maxP = int.MinValue;
        float midP = 0;
        foreach (Product product in defaultProducts)
        {
            maxP = Math.Max(maxP, product.Price);
            midP += product.Price;
        }
        midP /= (defaultProducts.Count + Convert.ToInt32(includeNull));
        List<double> chances = new List<double>();
        int highest = maxP + (int)midP + chanceUpgrader;
        foreach (Product product in defaultProducts)
        {
            chances.Add(highest - product.Price);
            if (SaleManager.currentSale?.Target == product)
                chances[^1] = chances[^1] / 100 * (100 + SaleManager.currentSale.DemandFactor);
        }
        if (!includeNull)
            return defaultProducts.Randomize(chances);
        else
        {
            List<Product> prods = new List<Product>();
            prods.AddRange(defaultProducts);
            prods.Add(null);
            chances.Add(highest * nullChanceFactor);
            return prods.Randomize(chances);
        }
    }

    private void Awake()
    {
        if (singleton == null) singleton = this;
        else throw new Exception();
    }

    public void ReadBarcodeParameters()
    {
        if (barcodeParametersReader == null || wrirteIndex >= defaultProducts.Count) return;
        BarcodeParameters parameters = BarcodeParameters.ReadParameters(barcodeParametersReader);
        foreach (BarcodeParameters _parameters in defaultProducts[wrirteIndex].availableBarcodeParameters)
        {
            if (_parameters.Equals(parameters))
                return;
        }
        defaultProducts[wrirteIndex].availableBarcodeParameters.Add(parameters);
    }
}