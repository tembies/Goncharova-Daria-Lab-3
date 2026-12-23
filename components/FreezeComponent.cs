using Godot;

// Дополнительный эффект действует только при наличии MoveComponent
[GlobalClass]
public partial class FreezeComponent : DamagingComponent
{
    [Export] public float Duration = 1.4f;

    protected override void OnHit(Node3D target)
    {
        target.GetNodeOrNull<MoveComponent>("MoveComponent")?.Freeze(Duration);
    }
}
