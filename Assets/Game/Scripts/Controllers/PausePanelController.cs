using UnityEngine;
using System.Collections.Generic;
public class PausePanelController : MonoBehaviour
{
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private List<InventoryCell> _inventoryCells = new List<InventoryCell>();

    private EventBus _eventBus;

    private void Awake()
    {
        _eventBus = GameManager.Instance.EventBus;
        _eventBus.OnUIStateChanged += HandleUIStateChanged;

        // На старті сцени інвентар закритий
        _pausePanel.SetActive(false);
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
        _pausePanel.SetActive(state == UIState.Paused);
    }
}
