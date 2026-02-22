using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

public class Level : MonoBehaviour
{
    [SerializeField] private Transform _playerSpawnPoint;
    private Player _player;
    private EnemiesContainer _enemiesContainer;
    private SpawnEnemiesData _spawnEnemiesData;

    [Inject]
    public void Construct(Player player, EnemiesContainer enemiesContainer, SpawnEnemiesData spawnEnemiesData)
    {
        _player = player;
        _player.transform.SetPositionAndRotation(_playerSpawnPoint.position, _playerSpawnPoint.rotation);
        _player.SetLevel(this);
        _enemiesContainer = enemiesContainer;
        _spawnEnemiesData = spawnEnemiesData;
    }

    public async void Init()
    {
        await UniTask.Delay(_spawnEnemiesData.DelaySpawnEnemiesStart.ToMilliseconds());
        _enemiesContainer.SpawnEnemies(_spawnEnemiesData.StartCountEnemies);
        for (int i = 0; i < _spawnEnemiesData.CountSpawnWaves; i++)
        {
            await UniTask.Delay(_spawnEnemiesData.DelaySpawnEnemies.ToMilliseconds());
            _enemiesContainer.SpawnEnemies(_spawnEnemiesData.SpawnCountEnemiesPerWave);
        }
    }

    public Enemy GetNearestEnemy(Vector3 position)
    {
        return _enemiesContainer.GetNearestEnemy(position);
    }

    public void RevivePlayer()
    {
        _player.Revive();
        _player.transform.SetPositionAndRotation(_playerSpawnPoint.position, _playerSpawnPoint.rotation);
    }
}
