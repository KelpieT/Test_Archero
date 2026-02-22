using System.Collections.Generic;
using UniRx;
using UnityEngine;
using VContainer;

public class Player : Unit<Player.PlayerMoveStateEnum, Player.PlayerAttackStateEnum, Player.PlayerCommand>
{
    public enum PlayerMoveStateEnum
    {
        Idle,
        Move,
        Dead
    }

    public enum PlayerAttackStateEnum
    {
        Idle,
        Attack,
    }

    public enum PlayerCommand
    {
        Idle,
        Move,
        Attack,
        Dead,
    }
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private Animator _animator;
    [SerializeField] private WeaponOwner _weaponOwner;
    private Level _level;


    public void SetLevel(Level level)
    {
        _level = level;
    }

    public override void Init()
    {
        base.Init();
        _weaponOwner.Init(_unitSettings.Damage, _unitSettings.TimeBeetwenAttack, _unitSettings.Range);
        ChangeMoveState(PlayerCommand.Idle);
        ChangeAttackState(PlayerCommand.Idle);
        IsDead.Where(x => x == true).Subscribe(_ =>
        {
            ChangeMoveState(PlayerCommand.Dead);
            ChangeAttackState(PlayerCommand.Dead);
        });
    }

    private void Update()
    {
        _currentMoveState?.UpdateState();
        _currentAttackState?.UpdateState();
    }

    public void Revive()
    {
        IsDead.Value = false;
        Health.Value = MaxHealth;
        ChangeMoveState(PlayerCommand.Idle);
        ChangeAttackState(PlayerCommand.Idle);
    }

    protected override void InitMoveStateMachine()
    {
        List<Transition<PlayerMoveStateEnum, PlayerCommand>> transitions = new List<Transition<PlayerMoveStateEnum, PlayerCommand>>()
        {
            new Transition<PlayerMoveStateEnum, PlayerCommand>(PlayerMoveStateEnum.Idle,PlayerMoveStateEnum.Idle,PlayerCommand.Idle),
            new Transition<PlayerMoveStateEnum, PlayerCommand>(PlayerMoveStateEnum.Move,PlayerMoveStateEnum.Idle,PlayerCommand.Idle),
            new Transition<PlayerMoveStateEnum, PlayerCommand>(PlayerMoveStateEnum.Dead,PlayerMoveStateEnum.Idle,PlayerCommand.Idle),

            new Transition<PlayerMoveStateEnum, PlayerCommand>(PlayerMoveStateEnum.Idle,PlayerMoveStateEnum.Move,PlayerCommand.Move),

            new Transition<PlayerMoveStateEnum, PlayerCommand>(PlayerMoveStateEnum.Idle,PlayerMoveStateEnum.Dead,PlayerCommand.Dead),
            new Transition<PlayerMoveStateEnum, PlayerCommand>(PlayerMoveStateEnum.Move,PlayerMoveStateEnum.Dead,PlayerCommand.Dead),

        };

        Dictionary<PlayerMoveStateEnum, IState> states = new Dictionary<PlayerMoveStateEnum, IState>
        {
            { PlayerMoveStateEnum.Idle, new IdlePlayerState(this, _animator) },
            { PlayerMoveStateEnum.Move, new MovePlayerState(this, _animator, _characterController) },
            { PlayerMoveStateEnum.Dead, new DeadPlayerState(_animator) }
        };

        _moveLayerStateMachine = new StateMachine<PlayerMoveStateEnum, PlayerCommand>(states, transitions);
    }

    protected override void InitAttackStateMachine()
    {
        List<Transition<PlayerAttackStateEnum, PlayerCommand>> transitions = new List<Transition<PlayerAttackStateEnum, PlayerCommand>>()
        {
            new Transition<PlayerAttackStateEnum, PlayerCommand>(PlayerAttackStateEnum.Attack,PlayerAttackStateEnum.Idle,PlayerCommand.Idle),
            new Transition<PlayerAttackStateEnum, PlayerCommand>(PlayerAttackStateEnum.Idle,PlayerAttackStateEnum.Attack,PlayerCommand.Attack),
            new Transition<PlayerAttackStateEnum, PlayerCommand>(PlayerAttackStateEnum.Attack,PlayerAttackStateEnum.Idle,PlayerCommand.Dead),
        };

        Dictionary<PlayerAttackStateEnum, IState> states = new Dictionary<PlayerAttackStateEnum, IState>
        {
            { PlayerAttackStateEnum.Idle, new IdleAttackPlayerState(_animator) },
            { PlayerAttackStateEnum.Attack, new AttackPlayerState(this, _animator, _weaponOwner, _level) }
        };

        _attackLayerStatemachine = new StateMachine<PlayerAttackStateEnum, PlayerCommand>(states, transitions);
    }

}
