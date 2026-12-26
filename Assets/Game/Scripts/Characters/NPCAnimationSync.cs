using UnityEngine;

// Синхронізує анімації волосся, одягу та зброї з анімацією тіла (працює і в редакторі)
[ExecuteAlways]
public class NPCAnimationSync : MonoBehaviour
{
    [SerializeField] private Animator _bodyAnimator;
    [SerializeField] private Animator _hairAnimator;
    [SerializeField] private Animator _outfitAnimator;
    [SerializeField] private Animator _weaponAnimator;

    private void Update()
    {
        if (_bodyAnimator == null) return;

        // Поточний стан анімації тіла
        AnimatorStateInfo stateInfo = _bodyAnimator.GetCurrentAnimatorStateInfo(0);
        int stateHash = stateInfo.fullPathHash;
        float normalizedTime = stateInfo.normalizedTime;
        float speed = _bodyAnimator.speed;

        SyncAnimator(_hairAnimator, stateHash, normalizedTime, speed);
        SyncAnimator(_outfitAnimator, stateHash, normalizedTime, speed);
        SyncAnimator(_weaponAnimator, stateHash, normalizedTime, speed);
    }

    // Вмикає ту саму анімацію на тому самому кадрі
    private void SyncAnimator(Animator targetAnimator, int stateHash, float normalizedTime, float speed)
    {
        if (targetAnimator == null || targetAnimator.runtimeAnimatorController == null) return;

        targetAnimator.Play(stateHash, 0, normalizedTime);
        targetAnimator.speed = speed;
    }
}
