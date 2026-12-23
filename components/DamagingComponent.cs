using Godot;

// Одна зона подходит и снаряду, и ползуну. Маска отсекает союзников
[GlobalClass]
public partial class DamagingComponent : Area3D
{
    [Export] public float Damage = 20;
    [Export] public string[] TargetGroups = new string[] { "Enemy" };
    [Export] public bool SingleUse = true;
    [Export] public float Interval = 0.8f;
    private double _cooldown;
    private bool _spent;

    public override void _Ready()
    {
        BodyEntered += ApplyDamage;
    }

    // Повторный контактный урон, пока тела соприкасаются
    public override void _PhysicsProcess(double delta)
    {
        _cooldown -= delta;
        if (SingleUse || _cooldown > 0) return;
        foreach (var body in GetOverlappingBodies())
            ApplyDamage(body);
    }

    public void ApplyDamage(Node3D target)
    {
        if (_spent || _cooldown > 0 || target.IsQueuedForDeletion()) return;
        bool allowed = false;
        foreach (string group in TargetGroups)
        {
            if (target.IsInGroup(group))
                allowed = true;
        }
        if (!allowed) return;
        var health = target.GetNodeOrNull<HealthComponent>("HealthComponent");
        if (health == null) return;
        _cooldown = Interval;
        health.TakeDamage(Damage);
        if (!target.IsQueuedForDeletion()) OnHit(target);
        if (SingleUse) DestroySource();
    }

    protected virtual void OnHit(Node3D target) { }

    private void DestroySource()
    {
        _spent = true;
        GetParent().QueueFree();
    }
}
