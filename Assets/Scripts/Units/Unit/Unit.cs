using System;
using UniRx;
using UnityEngine;

public abstract class Unit<TMoveEnum, TAttackEnum, TComand> : MonoBehaviour, IHealth
{
    public event Action OnTakeDamage;

    [SerializeField] protected UnitSettings _unitSettings;
    protected IState _currentMoveState;
    protected IState _currentAttackState;
    protected StateMachine<TMoveEnum, TComand> _moveLayerStateMachine;
    protected StateMachine<TAttackEnum, TComand> _attackLayerStatemachine;

    public float MaxHealth { get; private set; }
    public ReactiveProperty<float> Health { get; protected set; }
    public ReactiveProperty<bool> IsDead { get; private set; }

    public virtual void Init()
    {
        MaxHealth = _unitSettings.MaxHealth;
        Health = new ReactiveProperty<float>(MaxHealth);
        IsDead = new ReactiveProperty<bool>(false);
        Health.Subscribe(x =>
        {
            if (x <= 0 && IsDead.Value == false)
            {
                IsDead.Value = true;
            }
        });
        InitStateMachines();
    }


    public virtual void TakeDamage(float damage)
    {
        if (IsDead.Value)
        {
            return;
        }
        Health.Value -= damage;
        OnTakeDamage?.Invoke();
    }

    protected void InitStateMachines()
    {
        InitMoveStateMachine();
        InitAttackStateMachine();
    }

    public void ChangeMoveState(TComand command)
    {
        _currentMoveState?.EndState();
        _currentMoveState = _moveLayerStateMachine?.GetNextStateByCommand(command);
        _currentMoveState?.StartState();
    }

    public void ChangeAttackState(TComand command)
    {
        _currentAttackState?.EndState();
        _currentAttackState = _attackLayerStatemachine.GetNextStateByCommand(command);
        _currentAttackState?.StartState();
    }

    protected abstract void InitMoveStateMachine();
    protected abstract void InitAttackStateMachine();

    private void OnDestroy()
    {
        _currentMoveState?.EndState();
        _currentAttackState?.EndState();
    }

}
