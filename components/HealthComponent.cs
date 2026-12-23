using Godot;

// Один и тот же компонент здоровья у всех объектов на поле
[GlobalClass]
public partial class HealthComponent : Node
{
    [Export] public float MaxHealth = 100;
    [Export] public int Reward = 0;
    private float _currentHealth;

    // Передаём менеджеру погибший объект и количество металла
    public event System.Action<Node, int> Died;

    public override void _Ready()
    {
        _currentHealth = MaxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (_currentHealth <= 0)
            return;

        _currentHealth -= damage;
        if (_currentHealth <= 0)
        {
            Died?.Invoke(GetParent(), Reward);
            GetParent().QueueFree();
        }
    }
}
