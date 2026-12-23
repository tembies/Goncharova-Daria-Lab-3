using Godot;

// Строительство перед игроком. Макет уже находится в сцене игрока
[GlobalClass]
public partial class BuildComponent : Node
{
    [Export] public PackedScene[] Types;
    [Export] public float Distance = 2;
    [Export] public float Limit = 9;
    [Export] public float Clearance = 1.2f;

    private Node3D _player;
    private Node3D _ghost;
    private int _index = 0;

    public override void _Ready()
    {
        _player = GetParent<Node3D>();
        _ghost = _player.GetNode<Node3D>("Ghost");
        _ghost.Position = Vector3.Forward * Distance;
        _ghost.Visible = false;
    }

    // Первое нажатие B показывает макет, второе ставит башню
    public override void _UnhandledKeyInput(InputEvent input)
    {
        InputEventKey key = input as InputEventKey;
        if (key == null || !key.Pressed || key.Echo)
            return;

        if (key.PhysicalKeycode == Key.B)
        {
            if (_ghost.Visible)
                Build();
            else
                _ghost.Visible = true;
            return;
        }

        if (!_ghost.Visible)
            return;

        if (key.PhysicalKeycode == Key.Key1)
            _index = 0;
        if (key.PhysicalKeycode == Key.Key2)
            _index = 1;
        if (key.PhysicalKeycode == Key.Key3)
            _index = 2;
        if (key.PhysicalKeycode == Key.Escape)
            _ghost.Visible = false;

        // Показывает только выбранную модель
        for (int i = 0; i < _ghost.GetChildCount(); i++)
        {
            _ghost.GetChild<Node3D>(i).Visible = (i == _index);
        }
        GameManager.Instance.ShowMessage("");
    }

    private bool IsFree(Vector3 point)
    {
        if (Mathf.Abs(point.X) > Limit || Mathf.Abs(point.Z) > Limit)
            return false;

        foreach (Node3D unit in GetTree().GetNodesInGroup("Unit"))
        {
            if (unit.GlobalPosition.DistanceTo(point) < Clearance)
                return false;
        }
        return true;
    }

    // Списывает металл только после проверки места и цены
    private void Build()
    {
        GameManager game = GameManager.Instance;
        Vector3 point = _ghost.GlobalPosition;
        if (!IsFree(point))
        {
            game.ShowMessage("U can't build here nya >.<");
            return;
        }

        Tower tower = Types[_index].Instantiate<Tower>();
        if (game.Metal < tower.Cost)
        {
            game.ShowMessage("Not enough metal dayo T^T");
            tower.Free();
            return;
        }

        game.AddChild(tower);
        tower.GlobalPosition = point;
        game.Register(tower);
        game.Metal -= tower.Cost;
        game.UpdateMetal();
        game.ShowMessage("");
        _ghost.Visible = false;
    }
}
