using UnityEngine;

// Камера плавно слідує за гравцем
public class PlayerCameraController : MonoBehaviour
{
    private const float FollowSmoothness = 0.1f;

    [SerializeField] private Vector3 _offset = new Vector3(0f, 1f, -10f);
    private EventBus _eventBus;
    private Vector3 _targetPosition;

    public void Initialize(EventBus eventBus)
    {
        _eventBus = eventBus;
        _targetPosition = _offset;
    }

    public void SetPlayerPosition(Vector3 playerPosition)
    {
        _targetPosition = playerPosition + _offset;
    }

    private void LateUpdate()
    {   
        transform.position = Vector3.Lerp(transform.position, _targetPosition, FollowSmoothness);

    }
}
