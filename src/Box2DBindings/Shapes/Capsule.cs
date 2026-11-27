using JetBrains.Annotations;
using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// A solid capsule can be viewed as two semicircles connected
/// by a rectangle.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public partial struct Capsule
{
    /// <summary>
    /// Local center of the first semicircle
    /// </summary>
    public Vec2 Center1;

    /// <summary>
    /// Local center of the second semicircle
    /// </summary>
    public Vec2 Center2;

    /// <summary>
    /// The radius of the semicircles
    /// </summary>
    public float Radius;

    /// <summary>
    /// Returns the total length of this capsule, which is the distance between
    /// the two centers plus twice the radius.
    /// </summary>
    public float Length => (Vec2.Distance(Center1, Center2) + 2 * Radius);
    
    /// <summary>
    /// Construct a capsule shape with two centers and a radius
    /// </summary>
    public Capsule(Vec2 center1, Vec2 center2, float radius)
    {
        Center1 = center1;
        Center2 = center2;
        Radius = radius;
    }
    
    /// <summary>
    /// Compute mass properties of this capsule
    /// </summary>
    /// <param name="density">The density.</param>
    public MassData ComputeMass(float density) => b2ComputeCapsuleMass(in this, density);
    
    /// <summary>
    /// Compute the bounding box of this capsule after applying a transform
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="ComputeBounds"/> instead.</para>
    /// </remarks>
    /// <param name="transform">The transform.</param>
    [Obsolete("Use ComputeBounds instead.", false)]
    public AABB ComputeAABB(in Transform transform) => b2ComputeCapsuleBounds(in this, transform);
    
    /// <summary>
    /// Test a point for overlap with this capsule in local space
    /// </summary>
    /// <param name="point">The point.</param>
    public bool TestPoint(in Vec2 point) => b2PointInCapsule(in this, point) != 0;
    
    /// <summary>
    /// Ray cast against this capsule in local space.
    /// </summary>
    /// <param name="input">Cast geometry, origin or relative transform, translation, and maximum translation fraction in the query's coordinate frame.</param>
    public CastOutput RayCast(in RayCastInput input) => b2CastRayCapsule(in this, in input);

    /// <summary>
    /// <see cref="Shape"/> cast versus this capsule.
    /// </summary>
    /// <param name="input">Cast geometry, origin or relative transform, translation, and maximum translation fraction in the query's coordinate frame.</param>
    public CastOutput ShapeCast(in ShapeCastInput input) => b2CastShapeCapsule(in this, in input);

    /// <summary>Compute the world bounds of this capsule after applying a transform.</summary>
    public AABB ComputeBounds(in Transform transform) => ComputeAABB(transform);
}