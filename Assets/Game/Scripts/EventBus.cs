using System;
using UnityEngine;

// Шина подій: пов'язує системи гри між собою
public class EventBus : MonoBehaviour
{
    // Ввід гравця
    public event Action<Vector2> OnMove;
    public event Action<Vector2> OnLook;
    public event Action OnJump;
    public event Action OnDance;
    public event Action OnAttack;
    public event Action<bool> OnRun;
    public event Action OnTab;
    public event Action OnEscape;

    // Інтерфейс і стан гри
    public event Action<ButtonType> OnButtonClick;
    public event Action<UIState> OnUIStateChanged;
    public event Action<int> OnCellButtonClick;
    public event Action<GameState> OnGameStateChanged;
    public event Action<GameState> OnGameStateRequested;

    public void TriggerMove(Vector2 direction)
    {
        OnMove?.Invoke(direction);
    }

    public void TriggerLook(Vector2 direction)
    {
        OnLook?.Invoke(direction);
    }

    public void TriggerJump()
    {
        OnJump?.Invoke();
    }

    public void TriggerDance()
    {
        OnDance?.Invoke();
    }

    public void TriggerAttack()
    {
        OnAttack?.Invoke();
    }    
    public void TriggerEscape()
    {
        OnEscape?.Invoke();
    }
    public void TriggerTab()
    {
        OnTab?.Invoke();
    }


    public void TriggerRun(bool isRunning)
    {
        OnRun?.Invoke(isRunning);
    }

    public void TriggerButtonClick(ButtonType button)
    {
        OnButtonClick?.Invoke(button);
    }

    // Клік по комірці інвентаря, index — її номер
    public void TriggerCellButtonClick(int index)
    {
        OnCellButtonClick?.Invoke(index);
    }

    // Попросити змінити стан гри
    public void RequestGameState(GameState state)
    {
        OnGameStateRequested?.Invoke(state);
    }

    // Повідомити, що стан уже змінено
    public void NotifyGameStateChanged(GameState state)
    {
        OnGameStateChanged?.Invoke(state);
    }

    public void NotifyUIStateChanged(UIState state)
    {
        OnUIStateChanged?.Invoke(state);
    }
}
