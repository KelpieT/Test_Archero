using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UniRx;
using UnityEngine;
using UnityEngine.AI;

public sealed class Enemy : Unit<Enemy.EnemyMoveStateEnum, Enemy.EnemyAttackStateEnum, Enemy.EnemyCommand>
{
    public enum EnemyMoveStateEnum
    {
        Idle,
        Move,
        Wander,
        Dead
    }

    public enum EnemyAttackStateEnum
    {
        Idle,
        Attack,
    }

    public enum EnemyCommand
    {
        Idle,
        Move,
        Wander,
        Attack,
        Dead,
    }

    [SerializeField] private Animator _animator;
    [SerializeField] private NavMeshAgent _navMeshAgent;
    [SerializeField] private WeaponOwner _weaponOwner;

    public override void Init()
    {
        base.Init();
        _weaponOwner.Init(_unitSettings.Damage, _unitSettings.TimeBeetwenAttack, _unitSettings.Range);
        _weaponOwner.OnAttackSucces += AttackAnimation;
        IsDead.Where(x => x == true).Subscribe(_ => ChangeMoveState(EnemyCommand.Dead));
    }

    private async void Start()
    {
        transform.localScale = Vector3.zero;
        transform.DOScale(Vector3.one, 1);
        await UniTask.Delay(1000);
        ChangeMoveState(EnemyCommand.Wander);

    }

    private void Update()
    {
        _currentMoveState?.UpdateState();
        _currentAttackState?.UpdateState();
        _animator.SetFloat(ConstParams.ANIM_PARAM_RUN_SPEED, _navMeshAgent.velocity.magnitude);
    }

    protected override void InitMoveStateMachine()
    {
        List<Transition<EnemyMoveStateEnum, EnemyCommand>> transitions = new List<Transition<EnemyMoveStateEnum, EnemyCommand>>()
        {
            new Transition<EnemyMoveStateEnum, EnemyCommand>(EnemyMoveStateEnum.Idle,EnemyMoveStateEnum.Idle,EnemyCommand.Idle),
            new Transition<EnemyMoveStateEnum, EnemyCommand>(EnemyMoveStateEnum.Move,EnemyMoveStateEnum.Idle,EnemyCommand.Idle),
            new Transition<EnemyMoveStateEnum, EnemyCommand>(EnemyMoveStateEnum.Dead,EnemyMoveStateEnum.Idle,EnemyCommand.Idle),

            new Transition<EnemyMoveStateEnum, EnemyCommand>(EnemyMoveStateEnum.Idle,EnemyMoveStateEnum.Move,EnemyCommand.Move),

            new Transition<EnemyMoveStateEnum, EnemyCommand>(EnemyMoveStateEnum.Idle,EnemyMoveStateEnum.Dead,EnemyCommand.Dead),
            new Transition<EnemyMoveStateEnum, EnemyCommand>(EnemyMoveStateEnum.Move,EnemyMoveStateEnum.Dead,EnemyCommand.Dead),
            new Transition<EnemyMoveStateEnum, EnemyCommand>(EnemyMoveStateEnum.Wander,EnemyMoveStateEnum.Dead,EnemyCommand.Dead),

            new Transition<EnemyMoveStateEnum, EnemyCommand>(EnemyMoveStateEnum.Idle,EnemyMoveStateEnum.Wander,EnemyCommand.Wander),
            new Transition<EnemyMoveStateEnum, EnemyCommand>(EnemyMoveStateEnum.Move,EnemyMoveStateEnum.Wander,EnemyCommand.Wander),

        };

        Dictionary<EnemyMoveStateEnum, IState> states = new Dictionary<EnemyMoveStateEnum, IState>
        {
            { EnemyMoveStateEnum.Idle, new IdleEnemyState() },
            { EnemyMoveStateEnum.Move, new MoveToTargetEnemyState(this, _navMeshAgent) },
            { EnemyMoveStateEnum.Dead, new DeadEnemyState(this, _animator) },
            { EnemyMoveStateEnum.Wander, new WanderEnemyState(this, _navMeshAgent) }
        };

        _moveLayerStateMachine = new StateMachine<EnemyMoveStateEnum, EnemyCommand>(states, transitions);
    }

    protected override void InitAttackStateMachine() { }

    private void AttackAnimation()
    {
        _animator.SetTrigger(ConstParams.ANIM_TRIGGER_ATTACK);
    }
}
