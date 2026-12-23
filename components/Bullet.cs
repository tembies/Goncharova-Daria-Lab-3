using Godot;

// Пуля отвечает только за полёт и удаление при промахе
[GlobalClass]
public partial class Bullet : Node3D
{
    [Export] public float Speed = 18;
    [Export] public double Lifetime = 2;

    public override void _PhysicsProcess(double delta)
    {
        GlobalPosition -= GlobalTransform.Basis.Z * Speed * (float)delta;
        Lifetime -= delta;
        if (Lifetime <= 0) QueueFree();
    }
}
