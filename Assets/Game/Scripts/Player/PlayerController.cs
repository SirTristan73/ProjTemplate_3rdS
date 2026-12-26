using UnityEngine;

// Головний скрипт гравця: ввід, перевірка землі та взаємодія
public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerMovement _playerMovement;
    [SerializeField] private Transform _groundCheckPoint;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private InteractionDetector _interactionDetector;

    private float _groundCheckTimer = 0f;
    private float _groundCheckInterval = 0.2f;
    private float _groundCheckDistance = 0.3f;
    private bool _isGrounded = false;
    private PlayerCameraController _playerCameraController;
    private EventBus _eventBus;

    public void Initialize(PlayerCameraController cameraController, EventBus eventBus)
    {
        _playerCameraController = cameraController;
        _eventBus = eventBus;
        _eventBus.OnMove += HandleMove;
        _eventBus.OnJump += HandleJump;
    }

    private void OnDisable()
    {
        _eventBus.OnMove -= HandleMove;
        _eventBus.OnJump -= HandleJump;
    }

    private void FixedUpdate()
    {
        // Землю перевіряємо не щокадру, а з інтервалом
        _groundCheckTimer += Time.fixedDeltaTime;
        if (_groundCheckTimer >= _groundCheckInterval)
        {
            CheckGround();
            _groundCheckTimer = 0f;
        }
    }

    private void Update()
    {
        if (_playerCameraController == null) return;

        _playerCameraController.SetPlayerPosition(transform.position);

        if (_interactionDetector.HasInteractable)
        {
            InteractWith(_interactionDetector.CurrentInteractable);
        }
    }

    private void HandleMove(Vector2 moveInput)
    {
        _playerMovement.SetMoveInput(moveInput);
    }

    private void HandleJump()
    {
        _playerMovement.Jump();
    }

    // Промінь вниз від ніг гравця
    private void CheckGround()
    {
        _isGrounded = Physics2D.Raycast(_groundCheckPoint.position, Vector2.down, _groundCheckDistance, _groundLayer);
        _playerMovement.SetGrounded(_isGrounded);
    }

    private void InteractWith(IInteractable interactable)
    {
        interactable.Interact(gameObject);
    }
}
