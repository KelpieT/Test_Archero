using UnityEngine;

[CreateAssetMenu(menuName = "GameData/SpawnEnemiesData", fileName = "SpawnEnemiesData")]
public class SpawnEnemiesData : ScriptableObject
{
    [SerializeField] private int _minTimeSpawnAfterDeath = 5;
    [SerializeField] private int _maxTimeSpawnAfterDeath = 10;
    [SerializeField] private int _delaySpawnEnemiesStart = 3;
    [SerializeField] private int _delaySpawnEnemies = 5;
    [SerializeField] private int _startCountEnemies = 5;
    [SerializeField] private int _spawnCountEnemiesPerWave = 2;
    [SerializeField] private int _countSpawnWaves = 10;

    public int MinTimeSpawnAfterDeath { get => _minTimeSpawnAfterDeath; }
    public int MaxTimeSpawnAfterDeath { get => _maxTimeSpawnAfterDeath; }
    public int DelaySpawnEnemiesStart { get => _delaySpawnEnemiesStart; }
    public int DelaySpawnEnemies { get => _delaySpawnEnemies; }
    public int StartCountEnemies { get => _startCountEnemies; }
    public int SpawnCountEnemiesPerWave { get => _spawnCountEnemiesPerWave; }
    public int CountSpawnWaves { get => _countSpawnWaves; }
}
