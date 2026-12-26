using UnityEngine;

// Спільна основа для NPC та ворогів
public abstract class Character : CharacterMovement
{
    [SerializeField] protected int _health = 100;
    [SerializeField] protected float _actionInterval = 1f;
    [SerializeField] protected NPCAnimator _npcAnimator;

    protected float _actionTimer = 0f;

    // Логіка поведінки, фізика та анімація — у нащадках
    protected abstract void TickAI(float deltaTime);
    protected abstract void TickPhysics(float fixedDeltaTime);
    protected virtual void TickAnimation(float deltaTime) { }

    private void Update()
    {
        TickAI(Time.deltaTime);
    }

    private void FixedUpdate()
    {
        TickPhysics(Time.fixedDeltaTime);
    }

    private void LateUpdate()
    {
        TickAnimation(Time.deltaTime);
    }

    // Повертає true раз на _actionInterval секунд
    protected bool IsActionReady()
    {
        _actionTimer += Time.deltaTime;
        if (_actionTimer >= _actionInterval)
        {
            _actionTimer = 0f;
            return true;
        }
        return false;
    }

    // Напрямок руху: 1 — вправо, -1 — вліво
    protected int GetDirection()
    {
        return 1;
    }
}
