using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class SalaryLine : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI lineNameText;
    [SerializeField] private TextMeshProUGUI lineValueText;

    [SerializeField] private Color positiveColor;
    [SerializeField] private Color negativeColor;
    [SerializeField] private Color defaultColor;

    public void Set(string lineName, int value)
    {
        lineNameText.text = lineName + ":";
        if (value <= 0)
            lineValueText.text = value.ToString();
        else
            lineValueText.text = "+" + value.ToString();

        if (value > 0)
            lineValueText.color = positiveColor;
        else if (value < 0)
            lineValueText.color = negativeColor;
        else
            lineValueText.color = defaultColor;
    }
}

public static class SalaryManager
{
    public static Dictionary<string, int> salaryBill = new Dictionary<string, int>();
    private static Dictionary<SalaryLine, string> linesNames = new Dictionary<SalaryLine, string>()
    {
        { SalaryLine.BaseSalary, "Базовый доход" },
        { SalaryLine.ProductsBonus, "Бонус за продажу" },
        { SalaryLine.RatingBonus, "Бонус за рейтинг" },
        { SalaryLine.DifferenceFine, "Штраф" },
        { SalaryLine.ProductsStolen, "Украденные продукты" },
        { SalaryLine.WrongChange, "Неверная сдача" }
    };

    public static string SalaryLineName(SalaryLine line) => linesNames[line];
    public static void SetSalaryLine(string line, int value)
    {
        if (salaryBill.ContainsKey(line))
            salaryBill[line] = value;
        else
            salaryBill.Add(line, value);
    }
    public static void AddToSalaryLine(string line, int value)
    {
        if (salaryBill.ContainsKey(line))
            salaryBill[line] += value;
        else
            salaryBill.Add(line, value);
    }

    public static void ResetStats() => salaryBill.Clear();

    public enum SalaryLine
    {
        BaseSalary,
        ProductsBonus,
        RatingBonus,
        DifferenceFine,
        ProductsStolen,
        WrongChange,
    }
}