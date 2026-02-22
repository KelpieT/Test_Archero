using UnityEngine;

public class DeadEnemyState : IState
{
    private const float TIME_DESTROY_AFTER_DEATH = 1f;
    private Animator _animator;
    private Enemy _enemy;
    private float _timer;
    private float _destroyTime;

    public DeadEnemyState(Enemy enemy, Animator animator)
    {
        _enemy = enemy;
        _animator = animator;
    }

    public void StartState()
    {
        _destroyTime = Time.time + TIME_DESTROY_AFTER_DEATH;
        _animator.SetTrigger(ConstParams.ANIM_TRIGGER_DEAD);
    }

    public void UpdateState()
    {
        _timer += Time.deltaTime;
        if (Time.time + _timer > _destroyTime)
        {
            Object.Destroy(_enemy.gameObject);
        }
    }

    public void EndState()
    {
    }
}
