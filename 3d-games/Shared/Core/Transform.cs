using System.Numerics;

namespace Shared.Core;

public class Transform
{
    public Vector3 Position { get; set; } = Vector3.Zero;
    public Vector3 Scale { get; set; } = Vector3.One;
    public float RotationY { get; set; }

    public Matrix4x4 GetMatrix()
        => Matrix4x4.CreateScale(Scale)
         * Matrix4x4.CreateRotationY(RotationY)
         * Matrix4x4.CreateTranslation(Position);
}
