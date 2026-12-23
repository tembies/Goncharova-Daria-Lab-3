using Godot;

// Управляет запасом металла и завершением игры
public partial class GameManager : Node3D
{
    public static GameManager Instance { get; private set; }
    [Export] public int Metal = 90;

    private Label _metalLabel;
    private Label _message;

    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _Ready()
    {
        _metalLabel = GetNode<Label>("HUD/Metal");
        _message = GetNode<Label>("HUD/Message");
        UpdateMetal();

        // Подписываемся на уничтожение объектов, уже стоящих на поле.
        foreach (Node unit in GetTree().GetNodesInGroup("Unit"))
        {
            Register(unit);
        }
    }

    public void Register(Node unit)
    {
        HealthComponent health = unit.GetNode<HealthComponent>("HealthComponent");
        health.Died += OnDeath;
    }

    // Только уничтожение ядра завершает игру
    private void OnDeath(Node unit, int reward)
    {
        if (unit.IsInGroup("Core"))
        {
            _message.Text = "Core broken. Game over (not sugoi)";
            GetTree().Paused = true;
        }
        else if (unit.IsInGroup("Tower") || unit.IsInGroup("Enemy"))
        {
            Metal += reward;
            UpdateMetal();
        }
        else if (unit.IsInGroup("Player"))
        {
            _message.Text = "Player-chan dead nya :(";
        }
    }

    public void UpdateMetal()
    {
        _metalLabel.Text = "Metal " + Metal;
    }

    public void ShowMessage(string text)
    {
        _message.Text = text;
    }
}
