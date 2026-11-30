using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SalePosition : MonoBehaviour
{
    [SerializeField] private Image productIcon;
    [SerializeField] private TextMeshProUGUI productNameText;
    [SerializeField] private TextMeshProUGUI currentPriceText;

    [SerializeField] private TextMeshProUGUI priceSaleText;
    [SerializeField] private TextMeshProUGUI demandFactorText;

    private Sale containedSale;

    public void Set(Sale sale)
    {
        containedSale = sale;
        productIcon.sprite = sale.Target.sprite;
        productNameText.text = sale.Target.Name;
        currentPriceText.text = "Цена: " + sale.Target.Price;
        priceSaleText.text = sale.PriceSale + "%";
        demandFactorText.text = $"+{sale.DemandFactor}%";
    }

    public void Apply()
    {
        GameManager.singleton.LockCurrentScreen();
        SaleManager.SetSale(containedSale);
        GameManager.singleton.ClientServiced();
    }
}

public static class SaleManager
{
    public static Sale currentSale { get; private set; }
    public static void SetSale(Sale sale)
    {
        currentSale?.Target.SetPrice(currentSale.PreviousProductPrice);
        currentSale = sale;
        if (sale != null)
            sale.Target.SetPrice((int)((float)sale.Target.Price / 100 * (100 - sale.PriceSale)));
    }
}

public class Sale
{
    public float PriceSale { get; private set; }
    public float DemandFactor { get; private set; }
    public int PreviousProductPrice { get; private set; }
    public Product Target {  get; private set; }

    public Sale(Product target, float priceSale, float demandFactor)
    {
        Target = target;
        PriceSale = priceSale;
        DemandFactor = demandFactor;
        if (SaleManager.currentSale == null || SaleManager.currentSale.Target != target)
            PreviousProductPrice = target.Price;
        else
            PreviousProductPrice = SaleManager.currentSale.PreviousProductPrice;
    }
}