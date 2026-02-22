using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovePlayerState : IState
{
    private readonly CharacterController _controller;
    private readonly Animator _animator;
    private readonly Player _player;
    private float _moveSpeed = 10f;
    private InputAction _moveAction;

    public MovePlayerState(Player player, Animator animator, CharacterController controller)
    {
        _moveAction = InputSystem.actions.FindAction("Move");
        _animator = animator;
        _controller = controller;
        _player = player;
    }

    public void StartState()
    {
        _animator.SetTrigger(ConstParams.ANIM_TRIGGER_RUN);
        _moveAction.canceled += StopMoveing;
    }

    private void StopMoveing(InputAction.CallbackContext context)
    {
        _player.ChangeMoveState(Player.PlayerCommand.Idle);
    }

    public void UpdateState()
    {
        Vector2 move = _moveAction.ReadValue<Vector2>();
        Vector3 input = new Vector3(move.x, 0, move.y);
        _controller.Move(input * _moveSpeed * Time.deltaTime + Physics.gravity * Time.deltaTime);
        Quaternion rotation = Quaternion.LookRotation(input);
        _controller.transform.rotation = rotation;
        _animator.SetFloat(ConstParams.ANIM_PARAM_RUN_SPEED, input.magnitude);
    }

    public void EndState()
    {
        _moveAction.canceled -= StopMoveing;
    }

}
