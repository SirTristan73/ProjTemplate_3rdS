using UnityEngine;

// NPC: ходить і шукає об'єкти для взаємодії
public class NPC : Character
{
    private const float InteractionRadius = 1f;

    private IInteractable _currentInteractable;

    protected override void TickAI(float deltaTime)
    {
        FindInteractable();
    }

    protected override void TickPhysics(float fixedDeltaTime)
    {
        if (IsActionReady())
        {
            Move(new Vector2(GetDirection(), 0));
        }
    }

    protected override void TickAnimation(float deltaTime)
    {
        Vector2 velocity = _rigidbody.linearVelocity;
        _npcAnimator.UpdateAnimation(velocity.x, velocity.y);

        // Повертаємо спрайти в бік руху
        if (velocity.x > 0)
        {
            _npcAnimator.SetDirection(true);
        }
        else if (velocity.x < 0)
        {
            _npcAnimator.SetDirection(false);
        }
    }

    // Запам'ятовує перший інтерактивний об'єкт поруч
    private void FindInteractable()
    {
        _currentInteractable = null;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, InteractionRadius);
        foreach (Collider2D hit in colliders)
        {
            if (hit.TryGetComponent(out IInteractable interactable))
            {
                _currentInteractable = interactable;
                break;
            }
        }
    }

    private void Interact()
    {
        if (_currentInteractable != null)
        {
            _currentInteractable.Interact(gameObject);
        }
    }
}
