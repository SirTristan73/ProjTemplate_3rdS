using System.Collections.Generic;
using UnityEngine;

// Каталог усіх предметів гри: тип -> предмет
[CreateAssetMenu(fileName = "ItemCatalogue", menuName = "ScriptableObjects/ItemCatalogue", order = 1)]
public class ItemCatalogue : ScriptableObject
{
    [System.Serializable]
    public struct ItemEntry
    {
        public ItemType Type;
        public ItemSO Item;
    }

    public List<ItemEntry> entries = new List<ItemEntry>();

    private Dictionary<ItemType, ItemSO> _runtimeItems;

    // Unity не показує Dictionary в інспекторі, тому збираємо його зі списку
    public Dictionary<ItemType, ItemSO> Items
    {
        get
        {
            if (_runtimeItems == null)
            {
                _runtimeItems = new Dictionary<ItemType, ItemSO>();
                foreach (ItemEntry entry in entries)
                {
                    if (entry.Item != null && entry.Type != ItemType.None)
                    {
                        _runtimeItems[entry.Type] = entry.Item;
                    }
                }
            }
            return _runtimeItems;
        }
    }

    // Список змінили в інспекторі — словник треба зібрати заново
    private void OnValidate()
    {
        _runtimeItems = null;
    }
}
