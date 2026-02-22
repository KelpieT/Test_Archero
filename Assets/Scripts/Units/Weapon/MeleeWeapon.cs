using UnityEngine;

public class MeleeWeapon : WeaponBase
{
    protected override void Attack()
    {
        _target.TakeDamage(_damage);
    }
}
