using Godot;

// Перемещение игрока и поворот к указателю мыши
public partial class Player : CharacterBody3D
{
    [Export] public float Speed = 5;
    [Export] public float Limit = 9.4f;
    private ShootComponent _gun;

    public override void _Ready()
    {
        _gun = GetNode<ShootComponent>("ShootComponent");
    }

    public override void _PhysicsProcess(double delta)
    {
        MovePlayer();
        Aim();
    }

    private void MovePlayer()
    {
        Vector3 direction = Vector3.Zero;
        if (Input.IsPhysicalKeyPressed(Key.W))
            direction.Z -= 1;
        if (Input.IsPhysicalKeyPressed(Key.S))
            direction.Z += 1;
        if (Input.IsPhysicalKeyPressed(Key.A))
            direction.X -= 1;
        if (Input.IsPhysicalKeyPressed(Key.D))
            direction.X += 1;

        Velocity = direction.Normalized() * Speed;
        MoveAndSlide();

        Vector3 point = GlobalPosition;
        point.X = Mathf.Clamp(point.X, -Limit, Limit);
        point.Z = Mathf.Clamp(point.Z, -Limit, Limit);
        point.Y = 0;
        GlobalPosition = point;
    }

    // Ищем точку пересечения луча камеры с плоскостью поля
    private void Aim()
    {
        Camera3D camera = GetViewport().GetCamera3D();
        Vector2 mouse = GetViewport().GetMousePosition();
        Vector3 origin = camera.ProjectRayOrigin(mouse);
        Vector3 ray = camera.ProjectRayNormal(mouse);
        Vector3 point = origin - ray * (origin.Y / ray.Y);

        if (point.IsEqualApprox(GlobalPosition))
            return;

        LookAt(point);
        if (Input.IsMouseButtonPressed(MouseButton.Left))
            _gun.FireAt(point);
    }
}
