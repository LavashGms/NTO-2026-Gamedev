using UnityEngine;
using System.Collections.Generic;
using System;

public class ProductVisualization : MonoBehaviour, IBarcodeActivable, IPickable, IPointerResponsable
{
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] private GameObject barcodePrefab;
    [SerializeField] private int barCodesCount;
    private SpriteRenderer barcodeRenderer;
    public Product product { get; private set; }

    private BasketVisualization basket;
    [NonSerialized] public bool placedToBasket;

    public Transform targetTransform => this == null ? null : transform;
    private int pickupLayer;
    public int Layer { get => pickupLayer; }

    [Header("Help")]
    [SerializeField] private RoamMoon.SimpleOutline.SpriteOutlineEffect helpMarker;

    public void Set(Product product, BasketVisualization basket)
    {
        this.product = product;
        this.basket = basket;
        spriteRenderer.sprite = product.sprite;
        barcodeRenderer = Instantiate(barcodePrefab, spriteRenderer.transform).GetComponent<SpriteRenderer>();
        barcodeRenderer.GetComponent<Barcode>().Set(this, product.availableBarcodeParameters.Count > 0 
            ? product.availableBarcodeParameters[UnityEngine.Random.Range(0, product.availableBarcodeParameters.Count)]
            : new BarcodeParameters() {nativeScale = new Vector2(1, 1) } );
    }

    public void Activate(IBarcodeReader reader)
    {
        if (placedToBasket) return;
        reader.Read(product);
    }

    public void SetLayer(int pickupLayer)
    {
        spriteRenderer.sortingOrder = 2 * pickupLayer;
        this.pickupLayer = pickupLayer;
        barcodeRenderer.sortingOrder = spriteRenderer.sortingOrder + 1;
    }

    public void Pick() => placedToBasket = false;
    public IPickable Drop()
    {
        if (InBasket()) basket.PlaceProduct(this);
        return null;
    }

    public void PointerEnter()
    {
        if (helpMarker != null)
            helpMarker.enabled = true;
    }
    public void PointerExit()
    {
        if (helpMarker != null)
            helpMarker.enabled = false;
    }
    public IPointerResponsable ConfirmPointerEnter() => GameManager.singleton.pickedItem == null || GameManager.singleton.pickedItem == (IPickable)this ? this : null;

    private bool InBasket()
    {
        foreach (RaycastHit2D hit in Physics2D.RaycastAll(transform.position, Vector2.zero))
        {
            if (hit.transform.gameObject.TryGetComponent(out BasketVisualization vis) && vis == basket)
                return true;
        }
        return false;
    }
}

[Serializable]
public class Product
{
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public int Price { get; private set; }
    [field: SerializeField] public int Weight { get; private set; }
    [field: SerializeField] public Sprite sprite { get; private set; }
    public string StringFormat { get => $"{Name} {Weight}г {Price}тенге"; }
    [SerializeField] public List<BarcodeParameters> availableBarcodeParameters;
    public Product() { }
    public Product(string name, int price)
    {
        this.Name = name;
        this.Price = price;
    }

    public void SetPrice(int newPrice) => Price = newPrice;
}