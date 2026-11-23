using UnityEngine;
using System.Collections.Generic;
using System;

public class ProductsStorage : MonoBehaviour
{
    public static ProductsStorage singleton;
    public List<Product> defaultProducts;
    [SerializeField] private Transform barcodeParametersReader;
    [SerializeField] private int wrirteIndex;

    public Product GetRandomProduct() => defaultProducts[UnityEngine.Random.Range(0, defaultProducts.Count)];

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