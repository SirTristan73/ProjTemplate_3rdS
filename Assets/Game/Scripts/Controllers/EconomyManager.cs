using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    public ItemCatalogue _itemCatalogue {get; private set;}
    private EventBus _bus;


    public void Init(ItemCatalogue items, EventBus b)
    {
        _itemCatalogue = items;
        _bus = b;
    }
}
