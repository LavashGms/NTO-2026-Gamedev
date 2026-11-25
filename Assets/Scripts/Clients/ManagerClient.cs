using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class ManagerClient : Client
{
    [Header("Salary calculation")]
    [SerializeField] private int baseIncome;
    [SerializeField] private float ratingBonusFactor;

    [Header("Phrases")]
    private TextMeshProUGUI messageText;
    [SerializeField] private string[] negativePhrases;
    [SerializeField] private string[] neutralPhrases;

    private void Start() => messageText = GameManager.singleton.managerMessageText;

    public override void OnCheckout()
    {
        base.OnCheckout();
        StartCoroutine(Intro());
    }

    private IEnumerator Intro()
    {
        yield return new WaitForSeconds(3);
        GetComponent<PackmanAnimatorLol>().Speak(8);
        Dictionary<string, int> salaryLines = new Dictionary<string, int>();
        salaryLines.Add(SalaryManager.SalaryLineName(SalaryManager.SalaryLine.BaseSalary), baseIncome);
        salaryLines.Add(SalaryManager.SalaryLineName(SalaryManager.SalaryLine.RatingBonus), (int)(GameManager.singleton.rating * ratingBonusFactor));
        foreach (var kvp in SalaryManager.salaryBill)
            salaryLines.Add(kvp.Key, kvp.Value);
        SalaryManager.ResetStats();
        int result = GameManager.singleton.EnrollSalary(salaryLines);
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
}