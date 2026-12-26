using System.Collections.Generic;
using UnityEngine;

// Передає швидкість NPC в Animator і розвертає частини тіла
public class NPCAnimator : MonoBehaviour
{
    // Назви параметрів мають збігатися з Animator Controller
    private const string SpeedXParameter = "SpeedX";
    private const string SpeedYParameter = "SpeedY";
    private const string StateParameter = "State";

    [SerializeField] private Animator _animator;
    [SerializeField] private List<SpriteRenderer> _bodyParts;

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

    public void SetDirection(bool isRight)
    {
        foreach (SpriteRenderer part in _bodyParts)
        {
            part.flipX = !isRight;
        }
    }
}
