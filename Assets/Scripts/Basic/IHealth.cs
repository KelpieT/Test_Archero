using UniRx;

public interface IHealth : IDamageble
{
    float MaxHealth { get; }
    public ReactiveProperty<float> Health { get; }
    public ReactiveProperty<bool> IsDead { get; }
}