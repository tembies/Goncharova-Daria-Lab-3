using Godot;

// Выбираем ближайшую живую цель в зоне и передаём её обоим компонентам
[GlobalClass]
public partial class VisibilityComponent : Area3D
{
    [Export] public string TargetGroup = "Enemy";
    private ShootComponent _gun;
    private MoveComponent _motor;

    public override void _Ready()
    {
        _gun = GetNodeOrNull<ShootComponent>("../ShootComponent");
        _motor = GetNodeOrNull<MoveComponent>("../MoveComponent");
    }

    public override void _PhysicsProcess(double delta)
    {
        Node3D closest = null;
        float best = float.MaxValue;
        foreach (var body in GetOverlappingBodies())
        {
            if (!body.IsInGroup(TargetGroup) || body.IsQueuedForDeletion()) continue;
            float distance = GlobalPosition.DistanceSquaredTo(body.GlobalPosition);
            if (distance >= best) continue;
            best = distance;
            closest = body;
        }
        _gun?.SetTarget(closest);
        _motor?.SetTarget(closest);
    }
}
