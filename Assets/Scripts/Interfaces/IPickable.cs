using UnityEngine;

public interface IPickable
{
    int PickupLayer { get => 0; }
    void Pick() { }
    IPickable Drop() { return null; }
    Transform targetTransform { get; }
}

public interface IRotable : IPickable
{
    float MinAngles { get => 0; }
    float MaxAngles { get => 180; }
    float RotationSpeed { get; }
}