using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using DG.Tweening;

public class RobberClient : Client
{
    [SerializeField] private Sprite camouflageFlagSprite;
    [SerializeField] private float stolenProductsSalaryFine;
    [SerializeField] private float runawayChanceFactor;
    [SerializeField] private float runawayValue;
    [SerializeField] private float runawayPushChanceFactor;
    [SerializeField] private float runawayPushValue;
    private Basket stolenBasket;
    private bool inRunaway;
    private int queueIndex = 10;
    private bool wasInQueue = false;

    private void Start() => stolenBasket = new Basket(4);

    public override void SetFlag(Image flag, float startFlagPoint, float endFlagPoint, Vector3 enterCoordinates)
    {
        base.SetFlag(flag, startFlagPoint, endFlagPoint, enterCoordinates);
        flag.sprite = camouflageFlagSprite;
    }

    public override IEnumerator FollowToPlace(Vector3 position)
    {
        if (wasInQueue)
        {
            queueIndex = GameManager.singleton.FindQueueIndex(this, 100);
            if (queueIndex > 0 && queueIndex < 4 && Random.Range(0, queueIndex * runawayPushChanceFactor) <= runawayPushValue)
            {
                GameManager.singleton.RemoveClient(this);
                yield break;
            }
        }
        yield return StartCoroutine(base.FollowToPlace(position));
        wasInQueue = true;
    }

    public override void OnCheckout() => GameManager.singleton.ClientServiced();

    public override void Finished(bool successed)
    {
        inRunaway = true;
        inQueue = false;
        onCheckout = false;
        transform.DOKill();
        float time = Vector3.Distance(exitCoordinates, transform.position) / speed;
        transform.DOMove(exitCoordinates, time).OnComplete(() =>
        {
            if (inRunaway)
                SalaryManager.AddToSalaryLine(SalaryManager.SalaryLineName(SalaryManager.SalaryLine.ProductsStolen), -(int)(stolenBasket.Price * stolenProductsSalaryFine));
            Destroy(gameObject);
            if (flag != null)
                Destroy(flag.gameObject);
        });
        GameManager.singleton.PushQueue();
    }

    private void Update()
    {
        MoveFlag();
        if (!inRunaway && queueIndex > 0 && queueIndex < 4 && wasInQueue)
        {
            if (Random.Range(0, queueIndex * runawayChanceFactor) <= runawayValue)
                GameManager.singleton.RemoveClient(this);
        }
    }

    private void OnMouseDown()
    {
        if (inRunaway)
        {
            inRunaway = false;
            transform.DOKill();
            Destroy(gameObject);
            Destroy(flag.gameObject);
        }
    }
}