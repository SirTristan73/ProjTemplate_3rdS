using UnityEngine;

// Двері: приклад інтерактивного об'єкта
public class Door : BaseInteractable
{
    protected override void OnInteract()
    {
        Debug.Log("Door interacted with " + gameObject.name);
    }
}
