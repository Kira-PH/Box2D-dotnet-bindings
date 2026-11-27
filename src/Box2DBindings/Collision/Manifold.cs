using JetBrains.Annotations;
using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Contact manifold with a world-space normal and up to two contact points.
/// </summary>
/// <remarks>
/// <para>The normal points from shape A to B. Contact anchors are offsets from their bodies' centers of mass in world axes. Box2D uses speculative contacts, so some points can have positive separation. <see cref="Points"/> aliases this value and must not outlive it. Use <see cref="ManifoldPoint.GetWorldPoint"/> to reconstruct a world point.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public unsafe struct Manifold
{
    /// <summary>
    /// The unit normal vector in world space, points from shape A to bodyB
    /// </summary>
    public readonly Vec2 Normal;

    /// <summary>
    /// Angular impulse applied for rolling resistance.
    /// </summary>
    /// <remarks>
    /// <para>N * m * s = kg * m² / s</para>
    /// </remarks>
    public readonly float RollingImpulse;

    private readonly ManifoldPoint manifoldPoint0;
    private readonly ManifoldPoint manifoldPoint1;

    /// <summary>
    /// The number of contacts points, will be 0, 1, or 2
    /// </summary>
    private int pointCount;
    
    /// <summary>
    /// The manifold points, up to two are possible in 2D.
    /// </summary>
    public readonly ReadOnlySpan<ManifoldPoint> Points
    {
        get
        {
            fixed (ManifoldPoint* points = &manifoldPoint0)
                return new(points, Math.Clamp(pointCount, 0, 2));
        }
    }
    /// <summary>
    /// The number of contact points, will be 0, 1, or 2.
    /// </summary>
    public int PointCount
    {
        readonly get => pointCount;
        set
        {
            if ((uint)value > 2) throw new ArgumentOutOfRangeException(nameof(value));
            pointCount = value;
        }
    }

    internal Manifold(LocalManifold local, Transform frameA, Transform frameB)
    {
        Normal = Rotate(frameA.Rotation, local.Normal);
        RollingImpulse = 0;
        pointCount = local.PointCount;
        manifoldPoint0 = default; manifoldPoint1 = default;
        if (pointCount > 0) manifoldPoint0 = Convert(local.Points[0], frameA, frameB);
        if (pointCount > 1) manifoldPoint1 = Convert(local.Points[1], frameA, frameB);
    }

    private static ManifoldPoint Convert(LocalManifoldPoint point, Transform a, Transform b)
    {
        Pos2 world = TransformPoint(a, point.Point);
        return new ManifoldPoint(world - a.Position, world - b.Position, point.Separation, point.Id);
    }
}
