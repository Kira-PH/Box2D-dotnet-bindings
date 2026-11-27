using JetBrains.Annotations;
using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// A solid circle
/// </summary>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public partial struct Circle
{
    /// <summary>
    /// The local center
    /// </summary>
    public Vec2 Center;

    /// <summary>
    /// The radius
    /// </summary>
    public float Radius;

    /// <summary>
    /// Construct a circle shape with a center and radius
    /// </summary>
    public Circle(Vec2 center, float radius)
    {
        Center = center;
        Radius = radius;
    }

    /// <summary>
    /// Compute mass properties of this circle
    /// </summary>
    /// <param name="density">The density.</param>
    public MassData ComputeMass(float density) => b2ComputeCircleMass(this, density);

    /// <summary>
    /// Compute the bounding box of this circle after applying a transform
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="ComputeBounds"/> instead.</para>
    /// </remarks>
    /// <param name="transform">The transform.</param>
    [Obsolete("Use ComputeBounds instead.", false)]
    public AABB ComputeAABB(in Transform transform) => b2ComputeCircleBounds(this, transform);

    /// <summary>
    /// Test a point for overlap with this circle in local space
    /// </summary>
    /// <param name="point">The point.</param>
    public bool TestPoint(in Vec2 point) => b2PointInCircle(this, point) != 0;

    /// <summary>
    /// Ray cast against this circle in local space.
    /// </summary>
    /// <param name="input">Cast geometry, origin or relative transform, translation, and maximum translation fraction in the query's coordinate frame.</param>
    public CastOutput RayCast(in RayCastInput input) => b2CastRayCircle(this, input);

    /// <summary>
    /// <see cref="Shape"/> cast versus this circle.
    /// </summary>
    /// <param name="input">Cast geometry, origin or relative transform, translation, and maximum translation fraction in the query's coordinate frame.</param>
    public CastOutput ShapeCast(in ShapeCastInput input) => b2CastShapeCircle(this, input);
    /// <summary>Compute the world bounds of this circle after applying a transform.</summary>
    public AABB ComputeBounds(in Transform transform) => ComputeAABB(transform);
}
