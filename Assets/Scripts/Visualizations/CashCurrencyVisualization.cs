using UnityEngine;
using System;
using TMPro;

public class CashCurrencyVisualization : MonoBehaviour, IClickable
{
    public SpriteRenderer renderer;
    public int value;
    public bool isFake { get; private set; }

    Action<CashCurrencyVisualization> onClick;

    public void Set(Action<CashCurrencyVisualization> onClick, bool isFake = false)
    {
        this.isFake = isFake;
        this.onClick = onClick;
    }

    public void Click() => onClick?.Invoke(this);
}