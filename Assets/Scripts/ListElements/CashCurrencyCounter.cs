using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CashCurrencyCounter : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private TextMeshProUGUI valueText;
    [SerializeField] private TextMeshProUGUI countText;

    private int count;

    public void Set(Sprite sprite, int value, int startCount = 1)
    {
        image.sprite = sprite;
        valueText.text = value.ToString();
        count = startCount;
        UpdateCounter();
    }
    public void Add(int n)
    {
        count += n;
        UpdateCounter();
    }

    public void UpdateCounter() => countText.text = $"x {count}";
}