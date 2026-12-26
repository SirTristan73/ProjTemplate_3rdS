using UnityEditor;
using UnityEngine;

// Кнопка в інспекторі: збирає всі комірки з панелі інвентаря
[CustomEditor(typeof(InventoryController))]
public class InventoryGridEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(6);

        if (GUILayout.Button("Populate Cells From Children"))
        {
            InventoryController grid = (InventoryController)target;

            Undo.RecordObject(grid, "Populate Inventory Cells");
            grid.PopulateCells();
            EditorUtility.SetDirty(grid);
        }
    }
}
