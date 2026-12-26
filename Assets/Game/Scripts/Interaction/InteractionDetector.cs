using UnityEngine;

// Шукає інтерактивні об'єкти в колі біля гравця
public class InteractionDetector : MonoBehaviour
{
    [SerializeField] private Transform _checkPoint;
    [SerializeField] private float _checkRadius = 0.1f;
    [SerializeField] private LayerMask _interactableLayers;

    public IInteractable CurrentInteractable { get; private set; }
    public bool HasInteractable => CurrentInteractable != null;

    private void Update()
    {
        CheckForInteractable();
    }

    private void CheckForInteractable()
    {
        // Якщо точку не задано, перевіряємо від самого об'єкта
        Transform origin = _checkPoint != null ? _checkPoint : transform;
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin.position, _checkRadius, _interactableLayers);

        if (hits.Length > 0 && hits[0].TryGetComponent(out IInteractable interactable))
        {
            CurrentInteractable = interactable;
        }
        else
        {
            CurrentInteractable = null;
        }

        Debug.DrawRay(origin.position, origin.right * _checkRadius, HasInteractable ? Color.green : Color.red);
    }
}
