using UnityEngine;

[CreateAssetMenu(menuName = "GameData/UnitSettings")]
public class UnitSettings : ScriptableObject
{
    [SerializeField] private float _maxHealth;
    [SerializeField] private float _damage;
    [SerializeField] private float _range;
    [SerializeField] private float _timeBeetwenAttack;

    public float MaxHealth { get => _maxHealth; }
    public float Damage { get => _damage; }
    public float Range { get => _range; }
    public float TimeBeetwenAttack { get => _timeBeetwenAttack; }
}