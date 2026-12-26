using UnityEngine;

// Один предмет: його дані та іконка
[CreateAssetMenu(fileName = "NewItem", menuName = "ScriptableObjects/ItemSO", order = 1)]
public class ItemSO : ScriptableObject
{
    public ItemData data;
    public Sprite icon;
}

[System.Serializable]
public class ItemData
{
    public ItemType type;
    public int value;
    public int maxStackSize;
}
