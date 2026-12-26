using System.Collections.Generic;
using UnityEngine;

// Показує панель інвентаря та роздає коміркам їхні номери
public class InventoryController : MonoBehaviour
{
    [SerializeField] private GameObject _inventoryPanel;
    [SerializeField] private List<InventoryCell> _inventoryCells = new List<InventoryCell>();

    private EventBus _eventBus;

    private void Awake()
    {
        _eventBus = GameManager.Instance.EventBus;
        _eventBus.OnUIStateChanged += HandleUIStateChanged;
        InitializeCells();

        // На старті сцени інвентар закритий
        _inventoryPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (_eventBus != null)
        {
            _eventBus.OnUIStateChanged -= HandleUIStateChanged;
        }
    }

    private void HandleUIStateChanged(UIState state)
    {
        _inventoryPanel.SetActive(state == UIState.Inventory);
    }

    private void InitializeCells()
    {
        for (int i = 0; i < _inventoryCells.Count; i++)
        {
            _inventoryCells[i].Initialize(_eventBus, i);
        }
    }

#if UNITY_EDITOR
    // Викликає кнопка в інспекторі (InventoryGridEditor)
    public void PopulateCells()
    {
        _inventoryCells.Clear();
        if (_inventoryPanel == null) return;

        _inventoryPanel.GetComponentsInChildren(true, _inventoryCells);
    }
#endif
}
