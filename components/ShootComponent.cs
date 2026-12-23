using Godot;

// Одинаковая перезарядка для автоматического и ручного огня
[GlobalClass]
public partial class ShootComponent : Node3D
{
    [Export] public PackedScene BulletScene;
    [Export] public float FireRate = 2;
    private Node3D _target;
    private double _cooldown;
    private float _disabled;

    public void SetTarget(Node3D target)
    {
        _target = target;
    }
    public void DisableFire(float duration)
    {
        _disabled = Mathf.Max(_disabled, duration);
    }

    public override void _PhysicsProcess(double delta)
    {
        _cooldown -= delta;
        _disabled -= (float)delta;
        if (!IsInstanceValid(_target) || _target.IsQueuedForDeletion()) return;
        FireAt(_target.GlobalPosition);
    }

    // Направление ствола совпадает с локальной осью -Z пули
    public void FireAt(Vector3 point)
    {
        point.Y = GlobalPosition.Y;
        if (point.IsEqualApprox(GlobalPosition)) return;
        LookAt(point);
        if (_cooldown > 0 || _disabled > 0 || FireRate <= 0) return;
        var bullet = BulletScene.Instantiate<Bullet>();
        GetTree().CurrentScene.AddChild(bullet);
        bullet.GlobalTransform = GlobalTransform;
        _cooldown = 1.0 / FireRate;
    }
}
