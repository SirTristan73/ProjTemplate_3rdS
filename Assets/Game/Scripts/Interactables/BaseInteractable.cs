using UnityEngine;

// Основа для інтерактивних об'єктів: перевизнач OnInteract у нащадку
public abstract class BaseInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] protected BoxCollider2D _boxCollider;

    protected bool _isInteracting = false;

    public void Interact(GameObject interactor)
    {
        OnInteract();
    }

    public bool CanInteract(GameObject interactor)
    {
        return _isInteracting;
    }

    protected virtual void OnInteract()
    {
        Debug.Log("Interacted with " + gameObject.name);
    }
}
