using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class IdlePlayerState : IState
{
    private readonly Player _player;
    private readonly Animator _animator;
    private readonly InputAction _moveAction;

    public IdlePlayerState(Player player, Animator animator)
    {
        _moveAction = InputSystem.actions.FindAction("Move");
        _player = player;
        _animator = animator;
    }

    public void StartState()
    {
        _moveAction.performed += Move;
        _animator.SetTrigger(ConstParams.ANIM_TRIGGER_IDLE);
        _player.ChangeAttackState(Player.PlayerCommand.Attack);
    }

    private void Move(InputAction.CallbackContext context)
    {
        _player.ChangeMoveState(Player.PlayerCommand.Move);
    }

    public void UpdateState()
    {
    }

    public void EndState()
    {
        _moveAction.performed -= Move;
        _player.ChangeAttackState(Player.PlayerCommand.Idle);
    }
}
