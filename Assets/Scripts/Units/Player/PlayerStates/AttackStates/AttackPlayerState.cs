using UnityEngine;

public class AttackPlayerState : IState
{
    private readonly Player _player;
    private readonly Animator _animator;
    private readonly WeaponOwner _weaponOwner;
    private readonly Level _level;

    public AttackPlayerState(Player player, Animator animator, WeaponOwner weaponOwner, Level level)
    {
        _player = player;
        _animator = animator;
        _weaponOwner = weaponOwner;
        _level = level;

    }

    public void StartState()
    {
        _animator.SetTrigger(ConstParams.ANIM_TRIGGER_RIFFLE_WALK);

    }

    public void UpdateState()
    {
        Enemy enemy = _level.GetNearestEnemy(_player.transform.position);
        if (enemy != null)
        {
            Vector3 dir = enemy.transform.position - _player.transform.position;
            if (dir.magnitude > 15)
            {
                return;
            }
            _player.transform.rotation = Quaternion.LookRotation(dir);
            _weaponOwner?.TryAttack(enemy, dir.magnitude);
        }
    }

    public void EndState()
    {
    }

}
