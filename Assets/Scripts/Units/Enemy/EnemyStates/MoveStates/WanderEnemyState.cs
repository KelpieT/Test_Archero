using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;

public class WanderEnemyState : IState
{
    private const float POSITION_OFFSET_CHECK = 0.1f;
    private NavMeshAgent _navMeshAgent;
    private Enemy _enemy;
    private Vector3 _selectedPosition;
    private float _minRange = 1f;
    private float _maxRange = 10f;
    private float _minWaitTime = 0.2f;
    private float _maxWaitTime = 2f;
    private float _currentWaitTime;
    private bool _waitTaskSet;
    private CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

    public WanderEnemyState(Enemy enemy, NavMeshAgent navMeshAgent)
    {
        _enemy = enemy;
        _navMeshAgent = navMeshAgent;
    }

    public void StartState()
    {
        _cancellationTokenSource = new CancellationTokenSource();
        SetRandomDestination();
    }

    private async void SetRandomDestination()
    {
        try
        {
            _currentWaitTime = Random.Range(_minWaitTime, _maxWaitTime);
            _waitTaskSet = true;
            await UniTask.Delay(_currentWaitTime.ToMilliseconds(), cancellationToken: _cancellationTokenSource.Token);
            if (_cancellationTokenSource.Token.IsCancellationRequested)
            {
                return;
            }
            float distance = Random.Range(_minRange, _maxRange);
            Vector3 pos = _navMeshAgent.transform.position + Tools.RandomVectorXZ().normalized * distance;
            NavMeshHit hit;
            NavMesh.SamplePosition(pos, out hit, distance, NavMesh.AllAreas);
            _selectedPosition = hit.position;
            _navMeshAgent.SetDestination(_selectedPosition);
            _waitTaskSet = false;
        }
        catch
        {
            _waitTaskSet = false;
        }
    }

    public void UpdateState()
    {
        if ((_waitTaskSet == false) && (_navMeshAgent.transform.position - _selectedPosition).magnitude < POSITION_OFFSET_CHECK)
        {
            SetRandomDestination();
        }
    }

    public void EndState()
    {
        if (_navMeshAgent.isActiveAndEnabled)
        {
            _navMeshAgent.ResetPath();
        }
        _cancellationTokenSource.Cancel();
    }
}
