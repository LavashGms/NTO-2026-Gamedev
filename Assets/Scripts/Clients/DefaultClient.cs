using UnityEngine;

public class DefaultClient : Client
{
    [SerializeField] private Sprite[] skins;
    [SerializeField] private GameObject miniBasket;

    public Basket basket { get; private set; }
    private void Start()
    {
        if (skins.Length > 0)
            GetComponent<SpriteRenderer>().sprite = skins[UnityEngine.Random.Range(0, skins.Length)];
        basket = new Basket(UnityEngine.Random.Range(3, 6));
    }

    public override void OnCheckout()
    {
        base.OnCheckout();
        miniBasket.SetActive(false);
        GameManager.singleton.checkout.SetClient(this);
    }
    public override void Finished(bool successed)
    {
        miniBasket.SetActive(true);
        base.Finished(successed);
    }

    public void GetPayment(int price)
    {
        GameManager.singleton.checkout.ThrowPaymentMethod(GameManager.singleton.paymenManager.GetPayment(price));
    }
}