using UnityEngine;

// Обробляє кнопки меню і стежить за станом інтерфейсу
public class UIManager : MonoBehaviour
{
    public UIState CurrentState { get; private set; } = UIState.Systems;

    private EventBus _eventBus;

    public void Initialize(EventBus eventBus)
    {
        _eventBus = eventBus;
        _eventBus.OnButtonClick += HandleButtonClick;
        _eventBus.OnGameStateChanged += HandleGameStateChanged;
        _eventBus.OnTab += HandleTab;
        _eventBus.OnEscape += HandleEscape;
    }

    private void OnDestroy()
    {
        if (_eventBus != null)
        {
            _eventBus.OnButtonClick -= HandleButtonClick;
            _eventBus.OnGameStateChanged -= HandleGameStateChanged;
            _eventBus.OnTab -= HandleTab;
            _eventBus.OnEscape -= HandleEscape;
        }
    }

    private void HandleButtonClick(ButtonType button)
    {
        switch (button)
        {
            case ButtonType.Start:
                _eventBus.RequestGameState(GameState.Playing);
                break;

            case ButtonType.Info:
                break;

            case ButtonType.Settings:
                break;

            case ButtonType.Exit:
                Application.Quit();
                break;

            case ButtonType.MainMenu:
                ChangeState(UIState.MainMenu);
                break;
        }
    }

    // Стан гри -> стан інтерфейсу
    private void HandleGameStateChanged(GameState newState)
    {
        switch (newState)
        {
            case GameState.Playing:
                ChangeState(UIState.Playing);
                break;

            case GameState.MainMenu:
                ChangeState(UIState.MainMenu);
                break;

            case GameState.Paused:
                ChangeState(UIState.Paused);
                break;

            case GameState.GameOver:
                ChangeState(UIState.GameOver);
                break;
        }
    }

    // Тут можна змінюємо стан і надсилаємо сповіщення
    private void ChangeState(UIState newState)
    {
        if (CurrentState == newState) return;

        switch (newState)
        {
            case UIState.Playing:
                break;

            case UIState.MainMenu:
                break;

            case UIState.Paused:
                break;

            case UIState.GameOver:
                break;
        }

        CurrentState = newState;
        _eventBus.NotifyUIStateChanged(newState);
    }

    private void HandleTab()
    {
        if (CurrentState == UIState.Playing)
        {
            ChangeState(UIState.Inventory);
        }
        else if (CurrentState == UIState.Inventory)
        {
            ChangeState(UIState.Playing);
        }
    }
    private void HandleEscape()
    {
        if (CurrentState == UIState.Playing)
        {
            ChangeState(UIState.Paused);
        }
        else if (CurrentState == UIState.Paused)
        {
            ChangeState(UIState.Playing);
        }
    }

}

public enum UIState
{
    Systems,
    MainMenu,
    Playing,
    Paused,
    GameOver,
    Inventory,
}

