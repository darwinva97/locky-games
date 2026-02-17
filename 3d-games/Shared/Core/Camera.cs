using System.Numerics;

namespace Shared.Core;

public class Camera
{
    public Vector3 Position { get; set; }
    public Vector3 Target { get; set; }
    public Vector3 Up { get; set; } = Vector3.UnitY;
    public float Fov { get; set; } = 60f;
    public float Near { get; set; } = 0.1f;
    public float Far { get; set; } = 100f;

    public Camera(Vector3 position, Vector3 target)
    {
        Position = position;
        Target = target;
    }

    public Matrix4x4 GetViewMatrix()
        => Matrix4x4.CreateLookAt(Position, Target, Up);

    public Matrix4x4 GetProjectionMatrix(float aspectRatio)
        => Matrix4x4.CreatePerspectiveFieldOfView(
            Fov * MathF.PI / 180f, aspectRatio, Near, Far);
}
