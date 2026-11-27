using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Barcode : MonoBehaviour
{
    [SerializeField] private float accuracy;
    private IBarcodeActivable activable;
    public void Set(IBarcodeActivable activable, BarcodeParameters parameters)
    {
        this.activable = activable;
        transform.localPosition = parameters.position;
        transform.localRotation = Quaternion.Euler(0, 0, parameters.rotation);
        transform.localScale = parameters.nativeScale;
    }
    public virtual void Read(IBarcodeReader reader, Transform readerTransform)
    {
        if (Vector3.Angle(transform.right, readerTransform.right) <= accuracy || Vector3.Angle(transform.right, readerTransform.right) >= (180 - accuracy))
            activable.Activate(reader);
        else
            reader.Read("ошибка чтения", IBarcodeReader.MessageStatus.ReadError);
    }
}

public interface IBarcodeActivable
{
    public void Activate(IBarcodeReader reader);
}
public interface IBarcodeReader
{
    void Read(Product product);
    void Read(Product product, int uniqueId);
    void Read(string message, MessageStatus status);
    public enum MessageStatus
    {
        Successed,
        ReadError,
        InvailidCodeError,
    }
}

[Serializable]
public struct BarcodeParameters
{
    public Vector2 nativeParentScale;
    public Vector2 nativeScale;
    public Vector2 position;
    public float rotation;

    public static BarcodeParameters ReadParameters(Transform transform)
    {
        BarcodeParameters parameters = new BarcodeParameters();
        if (transform == null) return parameters;
        if (transform.parent != null)
            parameters.nativeParentScale = transform.parent.localScale;
        parameters.nativeScale = transform.localScale;
        parameters.position = transform.localPosition;
        parameters.rotation = transform.rotation.eulerAngles.z;
        return parameters;
    }
}