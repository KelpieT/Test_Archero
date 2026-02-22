using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;
using VContainer;
using Random = UnityEngine.Random;

public class EnemiesContainer : MonoBehaviour
{

    [SerializeField] private Transform _minPosition;
    [SerializeField] private Transform _maxPosition;
    private Func<Enemy> _enemyFactory;
    private List<Enemy> _enemies = new List<Enemy>();
    private SpawnEnemiesData _spawnEnemiesData;

    public ReactiveProperty<int> CountDeadEnemies { get; private set; }

    [Inject]
    public void Construct(Func<Enemy> enemyFactory, SpawnEnemiesData spawnEnemiesData)
    {
        _enemyFactory = enemyFactory;
        _spawnEnemiesData = spawnEnemiesData;
        CountDeadEnemies = new ReactiveProperty<int>(0);
    }
    public void SpawnEnemies(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Spawn();
        }
    }

    private void Spawn()
    {
        Enemy enemy = _enemyFactory?.Invoke();
        enemy.Init();
        enemy.transform.position = RandomPosition();
        _enemies.Add(enemy);
        enemy.IsDead.Where(x => x).Subscribe(_ =>
        {
            ClearEnemiesList();
            SpawnAfterDeath();
            CountDeadEnemies.Value++;
        });
    }

    private Vector3 RandomPosition()
    {
        return new Vector3(Random.Range(
            _minPosition.position.x, _maxPosition.position.x),
            0,
            Random.Range(_minPosition.position.z, _maxPosition.position.z));
    }

    private void ClearEnemiesList()
    {
        _enemies = _enemies.Where(x => x != null).ToList();
    }

    private async void SpawnAfterDeath()
    {
        await UniTask.Delay(Random.Range(_spawnEnemiesData.MinTimeSpawnAfterDeath.ToMilliseconds(), _spawnEnemiesData.MaxTimeSpawnAfterDeath.ToMilliseconds()));
        Spawn();
    }

    public Enemy GetNearestEnemy(Vector3 position)
    {
        var ordered = _enemies
            .Where(x => x != null)
            .Where(x => x.IsDead.Value == false)
            .OrderBy(x => (x.transform.position - position).magnitude);
        return ordered.FirstOrDefault();
    }

    public void PlayerInZone(bool inZone)
    {
        ClearEnemiesList();
    }
}
