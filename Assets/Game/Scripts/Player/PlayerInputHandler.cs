using UnityEngine;
using static UnityEngine.InputSystem.InputAction;

// Отримує ввід з Input System і передає його в EventBus
// Методи прив'язані в компоненті PlayerInput на сцені System
public class PlayerInputHandler : MonoBehaviour
{
    private const float LookThreshold = 3f;

    private EventBus _eventBus;

    public void Initialize(EventBus eventBus)
    {
        _eventBus = eventBus;
    }

    public void OnMove(CallbackContext context)
    {
        Vector2 direction = context.performed ? context.ReadValue<Vector2>() : Vector2.zero;
        _eventBus.TriggerMove(direction);
    }

    public void OnLook(CallbackContext context)
    {
        // Ігноруємо дрібні рухи миші
        Vector2 lookInput = context.ReadValue<Vector2>();
        _eventBus.TriggerLook(lookInput.sqrMagnitude > LookThreshold ? lookInput : Vector2.zero);
    }

    public void OnJump(CallbackContext context)
    {
        if (context.performed)
        {
            _eventBus.TriggerJump();
        }
    }

    public void OnDance(CallbackContext context)
    {
        if (context.performed)
        {
            _eventBus.TriggerDance();
        }
    }

    public void OnAttack(CallbackContext context)
    {
        if (context.performed)
        {
            _eventBus.TriggerAttack();
        }
    }
    public void OnEscape(CallbackContext context)
    {
        if (context.performed)
        {
            _eventBus.TriggerEscape();
        }
    }
    public void OnTab(CallbackContext context)
    {
        if (context.performed)
        {
            _eventBus.TriggerTab();
        }
    }

    // Біг триває, поки кнопку затиснуто
    public void OnRun(CallbackContext context)
    {
        if (context.started)
        {
            _eventBus.TriggerRun(true);
        }
        else if (context.canceled)
        {
            _eventBus.TriggerRun(false);
        }
    }
}
