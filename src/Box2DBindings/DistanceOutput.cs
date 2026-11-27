using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Results of a closest-point GJK distance query.
/// </summary>
/// <remarks>
/// <para><see cref="Core.ComputeShapeDistance(in ShapeDistanceInput, ref SimplexCache, System.ReadOnlySpan{Simplex})"/> returns points and normal in shape A's frame. The obsolete <see cref="Core.ShapeDistance(in DistanceInput, ref SimplexCache, System.ReadOnlySpan{Simplex})"/> overload converts them to world coordinates. The normal is invalid when <see cref="DistanceOutput.Distance"/> is zero.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct DistanceOutput
{
    /// <summary>
    /// Closest point on shape A
    /// </summary>
    public readonly Vec2 PointA;

    /// <summary>
    /// Closest point on shape B
    /// </summary>
    public readonly Vec2 PointB;

    /// <summary>
    /// <see cref="DistanceOutput.Normal"/> vector that points from A to B.
    /// </summary>
    /// <remarks>
    /// <para>Invalid if distance is zero.</para>
    /// </remarks>
    public readonly Vec2 Normal;
    
    /// <summary>
    /// The final distance, zero if overlapped
    /// </summary>
    public readonly float Distance;

    /// <summary>
    /// Number of GJK iterations used
    /// </summary>
    public readonly int Iterations;

    /// <summary>
    /// The number of simplexes stored in the simplex array
    /// </summary>
    public readonly int SimplexCount;
    internal DistanceOutput(scoped DistanceOutput local, Transform frame)
    {
        PointA = TransformPoint(frame, local.PointA); PointB = TransformPoint(frame, local.PointB);
        Normal = Rotate(frame.Rotation, local.Normal); Distance = local.Distance;
        Iterations = local.Iterations; SimplexCount = local.SimplexCount;
    }
}