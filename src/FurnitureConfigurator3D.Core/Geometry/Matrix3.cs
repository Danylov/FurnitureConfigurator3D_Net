// Purpose: rotation of vectors around the vertical Y axis (Matrix3.RotationY(angle) * v),
// following the project's rotation convention x' = x·cosθ + z·sinθ, z' = −x·sinθ + z·cosθ.
// Usage: only in tests. Matrix3Tests checks the rotation itself; WallSnapperTests (commit 7) and SceneTests (commit 8)
// compute an object's "front" direction as Matrix3.RotationY(obj.RotationY) * Vec3.UnitZ.
// The production code in Core and Api does not use it: WallSnapper sets the angle directly via MathF.Atan2.

namespace FurnitureConfigurator3D.Core.Geometry;

/// <summary>Immutable 3x3 matrix with float elements stored row by row.</summary>
public readonly struct Matrix3
{
    private readonly float _m00;
    private readonly float _m01;
    private readonly float _m02;
    private readonly float _m10;
    private readonly float _m11;
    private readonly float _m12;
    private readonly float _m20;
    private readonly float _m21;
    private readonly float _m22;

    private Matrix3(
        float m00, float m01, float m02,
        float m10, float m11, float m12,
        float m20, float m21, float m22)
    {
        _m00 = m00;
        _m01 = m01;
        _m02 = m02;
        _m10 = m10;
        _m11 = m11;
        _m12 = m12;
        _m20 = m20;
        _m21 = m21;
        _m22 = m22;
    }

    public static Matrix3 Identity { get; } = new(
        1f, 0f, 0f,
        0f, 1f, 0f,
        0f, 0f, 1f);

    public static Matrix3 RotationY(float radians)
    {
        float cos = MathF.Cos(radians);
        float sin = MathF.Sin(radians);
        return new Matrix3(
            cos, 0f, sin,
            0f, 1f, 0f,
            -sin, 0f, cos);
    }

    public Matrix3 Transposed()
    {
        return new Matrix3(
            _m00, _m10, _m20,
            _m01, _m11, _m21,
            _m02, _m12, _m22);
    }

    public static Vec3 operator *(Matrix3 m, Vec3 v)
    {
        return m.Multiply(v);
    }

    private Vec3 Multiply(Vec3 v)
    {
        return new Vec3(
            (_m00 * v.X) + (_m01 * v.Y) + (_m02 * v.Z),
            (_m10 * v.X) + (_m11 * v.Y) + (_m12 * v.Z),
            (_m20 * v.X) + (_m21 * v.Y) + (_m22 * v.Z));
    }
}
