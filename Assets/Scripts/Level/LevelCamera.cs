using Cinemachine;
using UnityEngine;
using VContainer;

public class LevelCamera : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera _virtualCamera;
    private Player _player;

    [Inject]
    public void Construct(Player player)
    {
        _player = player;
    }

    public void Init()
    {
        _virtualCamera.Follow = _player.transform;
        _virtualCamera.LookAt = _player.transform;
    }
}
