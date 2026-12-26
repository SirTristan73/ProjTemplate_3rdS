using UnityEngine;
using UnityEngine.UI;

// Одна комірка інвентаря: повідомляє EventBus про клік
public class InventoryCell : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Image _iconSlot;

    public int CellIndex { get; private set; }

    private EventBus _eventBus;

    public void Initialize(EventBus eventBus, int cellIndex)
    {
        _eventBus = eventBus;
        CellIndex = cellIndex;
        _button.onClick.AddListener(HandleButtonClick);
    }

    private void OnDestroy()
    {
        _button.onClick.RemoveListener(HandleButtonClick);
    }

    private void HandleButtonClick()
    {
        _eventBus.TriggerCellButtonClick(CellIndex);
    }
}
