using UnityEngine;

public class DefaultClient : Client
{
    [SerializeField] private GameObject miniBasket;
    [SerializeField] private int basketCapacity;

    public Basket basket { get; private set; }
    private void Start() => basket = new Basket(basketCapacity);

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