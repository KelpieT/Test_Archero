using UnityEngine;

public class MainUI : MonoBehaviour
{
    [SerializeField] private RestartMenu _restartMenu;
    [SerializeField] private GameHUD _gameHUD;

    public void Init()
    {
        _restartMenu.Init();
        _gameHUD.Init();
    }

    public void ShowRestartWindow()
    {
        _restartMenu.Show(true);
    }
}
