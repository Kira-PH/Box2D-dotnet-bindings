using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>A contact point expressed in shape A's local frame.</summary>
[StructLayout(LayoutKind.Sequential)]
public readonly struct LocalManifoldPoint
{
    /// <summary>
    /// Contact point expressed in shape A's local frame.
    /// </summary>
    public readonly Vec2 Point;
    /// <summary>
    /// Signed separation between the shapes, usually in meters.
    /// </summary>
    /// <remarks>
    /// <para>Negative values indicate penetration; speculative points can have positive separation.</para>
    /// </remarks>
    public readonly float Separation;
    /// <summary>
    /// Contact feature identifier distinguishing this point from other points in the manifold.
    /// </summary>
    public readonly ushort Id;
}

/// <summary>
/// Standalone collision manifold expressed in shape A's local coordinate frame.
/// </summary>
/// <remarks>
/// <para>The normal points from A to B. There are at most two contact points. The span returned by <see cref="Points"/> aliases this value and must not outlive it.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe struct LocalManifold
{
    /// <summary>
    /// The unit normal vector in frame A, points from shape A to shape B
    /// </summary>
    public readonly Vec2 Normal;
    private readonly LocalManifoldPoint point0, point1;
    /// <summary>
    /// The number of contact points, will be 0, 1, or 2
    /// </summary>
    public readonly int PointCount;
    /// <summary>
    /// The manifold points, up to two are possible in 2D
    /// </summary>
    public ReadOnlySpan<LocalManifoldPoint> Points
    {
        get { fixed (LocalManifoldPoint* points = &point0) return new(points, Math.Clamp(PointCount, 0, 2)); }
    }
}
