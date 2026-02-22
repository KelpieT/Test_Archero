using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    public enum AttackStatus
    {
        Success,
        EmptyCage,
        Reload
    }

    private float _lastAttackTime;
    private float _timeBeetwenAttack;
    private float _range;
    protected float _damage;
    protected IDamageble _target;

    public void Init(float damage, float timeBeetwenAttack, float range)
    {
        this._damage = damage;
        this._timeBeetwenAttack = timeBeetwenAttack;
    }

    public AttackStatus TryAttack(IDamageble target, float distance)
    {
        this._target = target;
        bool readyToAttack = Time.time - _lastAttackTime >= _timeBeetwenAttack;
        bool inRange = distance < _range;
        if (readyToAttack)
        {
            Attack();
            ResetAttackTime();
            return AttackStatus.Success;
        }
        else
        {
            return AttackStatus.Reload;
        }
    }

    protected abstract void Attack();

    private void ResetAttackTime()
    {
        _lastAttackTime = Time.time;
    }
}
