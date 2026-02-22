using UnityEngine;
using UnityEngine.AI;

public class MoveToTargetEnemyState : IState
{
    private Enemy _enemy;
    private NavMeshAgent _navMeshAgent;

    public MoveToTargetEnemyState(Enemy enemy, NavMeshAgent navMeshAgent)
    {
        _enemy = enemy;
        _navMeshAgent = navMeshAgent;
    }

    public void StartState()
    {
    }

    public void UpdateState()
    {
        _enemy.ChangeMoveState(Enemy.EnemyCommand.Wander);
    }

    public void EndState()
    {
        if (_navMeshAgent.isActiveAndEnabled)
        {
            _navMeshAgent.ResetPath();
        }
    }
}
