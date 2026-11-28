using UnityEngine;

public interface IPointerResponsable : ILayerSortable
{
    void PointerEnter() { }
    void PointerExit() { }
    IPointerResponsable ConfirmPointerEnter() => this;
}