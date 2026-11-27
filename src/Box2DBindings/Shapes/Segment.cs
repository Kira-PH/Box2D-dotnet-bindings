using JetBrains.Annotations;
using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// A line segment with two-sided collision.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public partial struct Segment : IEquatable<Segment>
{
    /// <summary>
    /// The first point
    /// </summary>
    public Vec2 Point1;

    /// <summary>
    /// The second point
    /// </summary>
    public Vec2 Point2;

    /// <summary>
    /// Construct a segment shape with two points
    /// </summary>
    public Segment(Vec2 point1, Vec2 point2)
    {
        Point1 = point1;
        Point2 = point2;
    }
    
    /// <summary>
    /// Implicitly convert a segment to an array of two points
    /// </summary>
    public static implicit operator Vec2[](Segment segment) => [segment.Point1, segment.Point2];
    
    /// <summary>
    /// Compute the bounding box of a transformed line segment
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="ComputeBounds"/> instead.</para>
    /// </remarks>
    /// <param name="transform">The transform.</param>
    [Obsolete("Use ComputeBounds instead.", false)]
    public AABB ComputeAABB(in Transform transform) => b2ComputeSegmentBounds(in this, transform);
    
    /// <summary>
    /// Ray cast versus segment shape in local space.
    /// </summary>
    /// <remarks>
    /// <para>Optionally treat the segment as one-sided with hits from the left side being treated as a miss.</para>
    /// </remarks>
    /// <param name="input">Cast geometry, origin or relative transform, translation, and maximum translation fraction in the query's coordinate frame.</param>
    /// <param name="oneSided">The one sided.</param>
    public CastOutput RayCast(in RayCastInput input, bool oneSided) => b2CastRaySegment(in this, in input, oneSided ? (byte)1 : (byte)0);

    /// <summary>
    /// <see cref="Shape"/> cast versus a line segment.
    /// </summary>
    /// <param name="input">Cast geometry, origin or relative transform, translation, and maximum translation fraction in the query's coordinate frame.</param>
    public CastOutput ShapeCast(in ShapeCastInput input) => b2CastShapeSegment(in this, in input);
 
    /// <summary>
    /// Compute the distance between two line segments, clamping at the end points if needed.
    /// </summary>
    /// <param name="segmentB">The segment b.</param>
    public SegmentDistanceResult SegmentDistance(in Segment segmentB) => b2ComputeSegmentDistance(Point1, Point2, segmentB.Point1, segmentB.Point2);
    
    // Equals:
    /// <summary>
    /// Check if two segments are equal.
    /// </summary>
    public bool Equals(Segment other) => Point1.Equals(other.Point1) && Point2.Equals(other.Point2);
    
    /// <summary>
    /// Check if an object is equal to this segment.
    /// </summary>
    public override bool Equals(object? obj) => obj is Segment other && Equals(other);
    
    /// <summary>
    /// Returns a hash code for this segment.
    /// </summary>
    public override int GetHashCode() => HashCode.Combine(Point1, Point2);
    /// <summary>Compute transformed world bounds.</summary>
    public AABB ComputeBounds(in Transform transform) => ComputeAABB(transform);
}