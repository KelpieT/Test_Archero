using System;
using UnityEngine;

public class WeaponOwner : MonoBehaviour
{

    public event Action OnEmptyCage;
    public event Action OnAttackSucces;
    [SerializeField] private WeaponBase _currentWeapon;

    public WeaponBase CurrentWeapon { get => _currentWeapon; }

    public void Init(float damage, float timeBeetwenAttack, float range)
    {
        _currentWeapon?.Init(damage, timeBeetwenAttack, range);
    }

    public void TryAttack(IDamageble target, float distance)
    {
        if (_currentWeapon == null)
        {
            Debug.Log("weapon null");
            return;
        }
        WeaponBase.AttackStatus status = _currentWeapon.TryAttack(target, distance);
        switch (status)
        {
            case WeaponBase.AttackStatus.EmptyCage:
                OnEmptyCage?.Invoke();
                break;
            case WeaponBase.AttackStatus.Success:
                OnAttackSucces?.Invoke();
                break;

        }

    }

}
