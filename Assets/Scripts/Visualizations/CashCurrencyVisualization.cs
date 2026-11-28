using UnityEngine;
using System;
using TMPro;

public class CashCurrencyVisualization : MonoBehaviour, IClickable
{
    public SpriteRenderer renderer;
    public int value;
    public bool isFake { get; private set; }

    private int layer;
    public int Layer { get => layer; }

    Action<CashCurrencyVisualization> onClick;

    public void Set(Action<CashCurrencyVisualization> onClick, bool isFake = false)
    {
        this.isFake = isFake;
        this.onClick = onClick;
    }

    public void Click() => onClick?.Invoke(this);

    public void SetLayer(int layer)
    {
        renderer.sortingOrder = layer;
        this.layer = layer;
    }
}