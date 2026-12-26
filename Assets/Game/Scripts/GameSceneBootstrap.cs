using UnityEngine;

// Точка входу ігрової сцени: передає залежності гравцю та камері
public class GameSceneBootstrap : MonoBehaviour
{
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private PlayerCameraController _playerCameraController;

    private EventBus _eventBus;

    private void Awake()
    {
        _eventBus = GameManager.Instance.EventBus;
        _playerCameraController.Initialize(_eventBus);
        _playerController.Initialize(_playerCameraController, _eventBus);
    }
}
