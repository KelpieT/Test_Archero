using UniRx;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class RestartMenu : Window
{
    [SerializeField] private Button _restartButton;
    private Level _level;
    private Player _player;

    [Inject]
    private void Construct(Level level, Player player)
    {
        _level = level;
        _player = player;
    }

    public void Init()
    {
        _player.IsDead.Where(x => x).Subscribe(_ => Show(true));
        _restartButton.OnClickAsObservable().Subscribe(_ => Restart());
    }

    private void Restart()
    {
        _level.RevivePlayer();
        Show(false);
    }
}
