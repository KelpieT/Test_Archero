using UnityEngine;
using VContainer;

public class MainEnterPoint : MonoBehaviour
{
    private Player _player;
    private Level _level;
    private LevelCamera _levelCamera;
    private MainUI _mainUI;

    [Inject]
    public void Construct(Player player, Level level, LevelCamera levelCamera, MainUI mainUI)
    {
        _player = player;
        _level = level;
        _levelCamera = levelCamera;
        _mainUI = mainUI;
    }

    public void Init()
    {
        _player.Init();
        _level.Init();
        _levelCamera.Init();
        _mainUI.Init();
        Debug.Log("<color=#4aed6a><b>Hi! Hire me;)</b></color>");
    }
}
