using UnityEngine;

// Базовий рух персонажа через Rigidbody2D
public class CharacterMovement : MonoBehaviour
{
    [SerializeField] protected float _moveSpeed = 3f;
    [SerializeField] protected Rigidbody2D _rigidbody;

    protected void Move(Vector2 direction)
    {
        _rigidbody.linearVelocity = direction * _moveSpeed;
    }
}
