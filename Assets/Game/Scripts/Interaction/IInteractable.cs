using UnityEngine;

// Усе, з чим можна взаємодіяти
public interface IInteractable
{
    void Interact(GameObject interactor);
    bool CanInteract(GameObject interactor);
}
