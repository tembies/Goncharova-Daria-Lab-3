using Godot;

// Вне зоны обнаружения враг идёт к ядру в центре поля
[GlobalClass]
public partial class MoveComponent : Node
{
    [Export] public float Speed = 1.4f;
    [Export] public float StopRadius = 3;
    private CharacterBody3D _body;
    private Node3D _target;
    private float _frozen;

    public override void _Ready()
    {
        _body = GetParent<CharacterBody3D>();
    }
    public void SetTarget(Node3D target)
    {
        _target = target;
    }
    public void Freeze(float duration)
    {
        _frozen = Mathf.Max(_frozen, duration);
    }

    public override void _PhysicsProcess(double delta)
    {
        _frozen -= (float)delta;
        Vector3 destination = Vector3.Zero;
        if (IsInstanceValid(_target))
            destination = _target.GlobalPosition;

        Vector3 offset = destination - _body.GlobalPosition;
        offset.Y = 0;
        if (_frozen > 0 || offset.Length() <= StopRadius)
            _body.Velocity = Vector3.Zero;
        else
            _body.Velocity = offset.Normalized() * Speed;

        _body.MoveAndSlide();
    }
}
