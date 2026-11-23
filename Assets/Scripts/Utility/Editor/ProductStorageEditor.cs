using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ProductsStorage))]
public class ProductStorageEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        if (GUILayout.Button("Record barcode params"))
            ((ProductsStorage)target).ReadBarcodeParameters();
        serializedObject.ApplyModifiedProperties();
    }
}