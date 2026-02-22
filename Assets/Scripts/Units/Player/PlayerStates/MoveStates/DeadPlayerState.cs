using UnityEngine;

public class DeadPlayerState : IState
{
    private Animator _animator;

    public DeadPlayerState(Animator animator)
    {
        _animator = animator;
    }

    public void EndState()
    {
    }

    public void StartState()
    {
        _animator.SetTrigger(ConstParams.ANIM_TRIGGER_DEAD);
    }

    public void UpdateState()
    {
    }

}
