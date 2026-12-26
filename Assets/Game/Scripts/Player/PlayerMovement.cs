using UnityEngine;

// Рух і стрибок гравця
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _walkSpeed = 5f;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private float _jumpForce = 5f;
    [SerializeField] private PlayerAnimator _playerAnimator;

    private Vector2 _moveDirection;
    private float _currentSpeed = 5f;
    private bool _isGrounded = false;

    public void SetMoveInput(Vector2 moveInput)
    {
        _moveDirection = transform.right * moveInput.x;
    }

    public void SetGrounded(bool isGrounded)
    {
        _isGrounded = isGrounded;
        Debug.Log("Grounded: " + _isGrounded);
    }

    // Стрибати можна лише із землі
    public void Jump()
    {
        Debug.Log("Jump pressed");
        if (!_isGrounded) return;

        _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpForce);
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void LateUpdate()
    {
        _playerAnimator.UpdateAnimation(_rigidbody.linearVelocity.x, _rigidbody.linearVelocity.y);
    }

    // Змінюємо лише горизонтальну швидкість, вертикальною керує фізика
    private void Move()
    {
        _currentSpeed = _moveDirection.sqrMagnitude > 0.1f ? _walkSpeed : 0f;
        float velocityX = _moveDirection.x * _currentSpeed * Time.fixedDeltaTime;
        _rigidbody.linearVelocity = new Vector2(velocityX, _rigidbody.linearVelocity.y);
    }
}
