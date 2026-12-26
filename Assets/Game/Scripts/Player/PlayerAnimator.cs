using UnityEngine;

// Передає дані про рух гравця в Animator
public class PlayerAnimator : MonoBehaviour
{
    // Назви параметрів мають збігатися з Animator Controller
    private const string SpeedXParameter = "SpeedX";
    private const string SpeedYParameter = "SpeedY";
    private const string StateParameter = "State";

    [SerializeField] private Animator _animator;

    public void UpdateAnimation(float speedX, float speedY)
    {
        if (_animator == null) return;

        _animator.SetFloat(SpeedXParameter, speedX);
        _animator.SetFloat(SpeedYParameter, speedY);
    }

    public void SetState(float state)
    {
        if (_animator == null) return;

        _animator.SetFloat(StateParameter, state);
    }
}
