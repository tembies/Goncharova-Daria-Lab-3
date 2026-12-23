using Godot;

// Дополнительный эффект действует только при наличии ShootComponent
[GlobalClass]
public partial class WeakenComponent : DamagingComponent
{
    [Export] public float Duration = 1.4f;

    protected override void OnHit(Node3D target)
    {
        target.GetNodeOrNull<ShootComponent>("ShootComponent")?.DisableFire(Duration);
    }
}
