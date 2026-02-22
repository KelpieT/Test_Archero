using UniRx;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] private MainEnterPoint _mainEnterPoint;
    [SerializeField] private Player _playerPrefab;
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private LevelCamera _levelCamera;
    [SerializeField] private EnemiesContainer _enemiesContainer;
    [SerializeField] private Level _level;
    [SerializeField] private MainUI _mainUI;
    [SerializeField] private SpawnEnemiesData _spawnEnemiesData;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponentInNewPrefab<Player>(_playerPrefab, Lifetime.Singleton);
        RegisterServices(builder);
        RegisterEnemyFactory(builder);
        builder.RegisterComponent<MainEnterPoint>(_mainEnterPoint);
        InitMainEnterPoint();
    }

    private void RegisterServices(IContainerBuilder builder)
    {
        builder.RegisterComponent<SpawnEnemiesData>(_spawnEnemiesData);
        builder.RegisterComponent<LevelCamera>(_levelCamera);
        builder.RegisterComponent<EnemiesContainer>(_enemiesContainer);
        builder.RegisterComponent<Level>(_level);
        builder.RegisterComponent<MainUI>(_mainUI);

    }

    private void RegisterEnemyFactory(IContainerBuilder builder)
    {
        builder.RegisterFactory<Enemy>(container =>
        {
            var player = container.Resolve<Player>();
            return () =>
            {
                var enemy = Instantiate(_enemyPrefab);
                return enemy;
            };
        }, Lifetime.Scoped);
    }


    private async void InitMainEnterPoint()
    {
        await Cysharp.Threading.Tasks.UniTask.Delay(1);
        _mainEnterPoint.Init();
    }
}
