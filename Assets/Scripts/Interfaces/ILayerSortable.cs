using UnityEngine;

public interface ILayerSortable
{
    static int defaultLayer => 8;
    int Layer { get => defaultLayer; }
    void SetLayer(int layer) { }
}