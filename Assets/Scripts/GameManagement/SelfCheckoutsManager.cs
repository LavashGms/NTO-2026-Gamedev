using UnityEngine;
using System.Collections;

public class SelfCheckoutsManager : MonoBehaviour, IUpgradeable
{
    [SerializeField] private ClientManager clientManager;

    [SerializeField] private GameObject[] selfCheckouts;
    private bool[] checkoutInProcess;
    [SerializeField] private float serviceTime;
    [SerializeField] private float soldProductsFactor;

    [Header("Upgrade info")]
    [SerializeField] private int currentCheckouts;
    [SerializeField] private int checkoutPrice;
    [SerializeField] private float checkoutPriceFactor;
    public int CurrentLevel => currentCheckouts;
    public int MaxLevel => selfCheckouts.Length;
    public (Sprite icon, string header, string description) UpgradeInfo => (selfCheckouts[0].GetComponent<SpriteRenderer>().sprite, "Касса самообслуживания", "Пассивный доход");
    public int CalculateUpgradePrice(int level) => checkoutPrice + (int)(level * checkoutPriceFactor);
    public string ReadValue(int level) => level.ToString() + " шт.";
    public void Upgrade()
    {
        GameManager.singleton.AddCoins(-CalculateUpgradePrice(CurrentLevel));
        selfCheckouts[currentCheckouts].SetActive(true);
        currentCheckouts++;
    }

    void Start()
    {
        GameManager.singleton.AddToUpgradeMenu(this);
        checkoutInProcess = new bool[selfCheckouts.Length];
    }

    void Update()
    {
        if (GameManager.singleton.rating > 0)
        {
            for (int i = 0; i < selfCheckouts.Length; i++)
            {
                if (selfCheckouts[i].activeSelf && !checkoutInProcess[i])
                    StartCoroutine(StartCheckoutProcess(i));
            }
        }
    }

    private IEnumerator StartCheckoutProcess(int n)
    {
        checkoutInProcess[n] = true;
        Client client = clientManager.GetDefaultClient();
        Vector3 awaitPosCords = selfCheckouts[n].transform.GetChild(0).position;
        yield return StartCoroutine(client.FollowToPlace(awaitPosCords));
        yield return new WaitForSeconds(serviceTime);
        client.Finished(true);
        SalaryManager.AddToSalaryLine(SalaryManager.SalaryLineName(SalaryManager.SalaryLine.ProductsBonus), (int)(((DefaultClient)client).basket.Price * soldProductsFactor));
        checkoutInProcess[n] = false;
    }
}