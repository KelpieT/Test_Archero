using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class GameHUD : MonoBehaviour
{
    private const string ENEMY_COUNT = "Enemy count: {0}";
    [SerializeField] private Button _restartButton;
    [SerializeField] private TMP_Text _enemyCountText;
    private MainUI _mainUI;
    private EnemiesContainer _enemiesContainer;

    [Inject]
    public void Construct(MainUI mainUI, EnemiesContainer enemiesContainer)
    {
        _mainUI = mainUI;
        _enemiesContainer = enemiesContainer;
    }

    public void Init()
    {
        _restartButton.onClick.AddListener(_mainUI.ShowRestartWindow);
        _enemiesContainer.CountDeadEnemies.Subscribe(x => _enemyCountText.text = string.Format(ENEMY_COUNT, x.ToString()));
    }

}
