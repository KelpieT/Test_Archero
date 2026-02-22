using UnityEngine;

public class IdleAttackPlayerState : IState
{
    private readonly Animator _animator;

    public IdleAttackPlayerState(Animator animator)
    {
        _animator = animator;
    }

    public void EndState()
    {
    }

    public void StartState()
    {
        _animator.SetTrigger(ConstParams.ANIM_TRIGGER_RIFFLE_IDLE);
    }

    public void UpdateState()
    {
    }
}
