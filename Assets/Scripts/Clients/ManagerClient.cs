using TMPro;
using UnityEngine;

public class ManagerClient : Client
{
    [Header("Salary calculation")]
    [SerializeField] private int baseIncome;
    [SerializeField] private float soldProductsBonusFactor;
    [SerializeField] private float ratingBonusFactor;
    [SerializeField] private float differenceFineFactor;

    [Header("Phrases")]
    private TextMeshProUGUI messageText;
    [SerializeField] private string[] negativePhrases;
    [SerializeField] private string[] neutralPhrases;

    private void Start() => messageText = GameManager.singleton.managerMessageText;

    public override void OnCheckout()
    {
        GetComponent<PackmanAnimatorLol>().Speak(8);
        int soldProductsBonus = (int)(GameManager.singleton.productsSold * soldProductsBonusFactor);
        int ratingBonus = (int)(GameManager.singleton.rating * ratingBonusFactor);
        int differenceFine = (int)(-GameManager.singleton.soldDifference * differenceFineFactor);
        int result = GameManager.singleton.EnrollSalary(baseIncome, soldProductsBonus, ratingBonus, differenceFine);
        if (result < 0)
        {
            messageText.text = negativePhrases[Random.Range(0, negativePhrases.Length)];
            messageText.color = Color.red;
        }
        else
        {
            messageText.text = neutralPhrases[Random.Range(0, neutralPhrases.Length)];
            messageText.color = Color.black;
        }
    }

    public override void Finished()
    {
        GameManager.singleton.ResetDayStats();
        base.Finished();
    }
}