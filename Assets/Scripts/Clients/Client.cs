using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;
using static System.Math;

public abstract class Client : MonoBehaviour
{
    [SerializeField] protected float speed;
    [SerializeField] protected Vector3 exitCoordinates;
    public bool onCheckout {  get; protected set; }
    public bool inQueue;

    protected Vector3 enterCoordinates;
    protected RectTransform flag;
    protected float startFlagPoint;
    protected float endFlagPoint;

    public Coroutine currentMovement { get; private set; }

    public float MoveTime(Vector3 to) => Vector3.Distance(transform.position, to) / speed;
    public virtual IEnumerator FollowToPlace(Vector3 position)
    {
        if (currentMovement != null)
            StopCoroutine(currentMovement);
        currentMovement = StartCoroutine(FollowToPlaceRoutine(position));
        yield return currentMovement;
    }

    private IEnumerator FollowToPlaceRoutine(Vector3 position)
    {
        if (position == transform.position) yield break;
        transform.DOKill();
        float time = Vector3.Distance(position, transform.position) / speed;
        transform.DOMove(position, time);
        yield return new WaitForSeconds(time);
        currentMovement = null;
    }

    public virtual void SetFlag(Image flag, float startFlagPoint, float endFlagPoint, Vector3 enterCoordinates)
    {
        flag.sprite = GetComponent<SpriteRenderer>().sprite;

        this.enterCoordinates = enterCoordinates;
        this.startFlagPoint = startFlagPoint;
        this.endFlagPoint = endFlagPoint;

        this.flag = flag.GetComponent<RectTransform>();
        this.flag.anchoredPosition = new Vector2(startFlagPoint, 0);
    }
    protected void MoveFlag()
    {
        if (flag != null)
        {
            flag.anchoredPosition = new Vector2(endFlagPoint + Abs(endFlagPoint - startFlagPoint) * Vector3.Distance(transform.position, exitCoordinates)
                / Vector3.Distance(exitCoordinates, enterCoordinates), 0);
        }
    }

    private void Update() => MoveFlag();

    public virtual void Spawned() { }
    public virtual void OnCheckout() => onCheckout = true;
    public virtual void Finished(bool successed)
    {
        inQueue = false;
        onCheckout = false;
        transform.DOKill();
        float time = Vector3.Distance(exitCoordinates, transform.position) / speed;
        transform.DOMove(exitCoordinates, time).OnComplete(() =>
        {
            Destroy(gameObject);
            if (flag != null)
                Destroy(flag.gameObject);
        });
        GameManager.singleton.PushQueue();
    }
}