using UnityEngine;

public class RangeWeapon : WeaponBase
{
    [SerializeField] private Projectile _projectilePrefab;
    [SerializeField] private float _speedProjectile;

    protected override void Attack()
    {
        Projectile projectile = Instantiate<Projectile>(_projectilePrefab, transform.position, transform.rotation);
        projectile.Init(_speedProjectile, _damage);
    }
}
