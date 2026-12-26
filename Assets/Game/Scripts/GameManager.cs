using UnityEngine;
using UnityEngine.SceneManagement;

// Головний менеджер: живе між сценами і керує станом гри
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private EventBus _eventBus;
    [SerializeField] private PlayerInputHandler _inputHandler;
    [SerializeField] private UIManager _uiManager;
    [SerializeField] private ItemCatalogue _itemCatalogue;
    [SerializeField] private EconomyManager _economyManager;
    public EconomyManager EcoManager => _economyManager;
    private GameState _gameState = GameState.Systems;

    public GameState GameState => _gameState;
    public EventBus EventBus => _eventBus;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
        }
        Instance = this;
        DontDestroyOnLoad(this);

        _inputHandler.Initialize(_eventBus);
        _uiManager.Initialize(_eventBus);
        _economyManager.Init(_itemCatalogue, _eventBus);
        _eventBus.OnGameStateRequested += HandleGameStateRequest;
        HandleGameStateRequest(GameState.MainMenu);
    }

    // Перевіряє запит, завантажує сцену і повідомляє про новий стан
    private void HandleGameStateRequest(GameState state)
    {
        if (_gameState == state) return;

        switch (state)
        {
            case GameState.Playing:
                LoadScene(SceneNames.Game);
                break;

            case GameState.MainMenu:
                LoadScene(SceneNames.MainMenu);
                break;

            case GameState.Paused:
                // У меню та після програшу пауза неможлива
                if (_gameState == GameState.GameOver || _gameState == GameState.MainMenu) return;
                break;

            case GameState.GameOver:
                break;
        }

        _eventBus.NotifyGameStateChanged(state);
        _gameState = state;
    }

    private void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}

public enum GameState
{
    Playing,
    Paused,
    GameOver,
    MainMenu,
    Systems,
}
