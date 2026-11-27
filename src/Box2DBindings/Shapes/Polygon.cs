using JetBrains.Annotations;
using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// A solid convex polygon. It is assumed that the interior of the polygon is to
/// the left of each edge.
/// Polygons have a maximum number of vertices equal to B2_MAX_POLYGON_VERTICES.
/// In most cases you should not need many vertices for a convex polygon.
/// <b>Warning: DO NOT fill this out manually, instead use a helper function like
/// <see cref="MakePolygon(in Hull, float)"/> or <see cref="MakeBox(float, float)"/>.</b>
/// </summary>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public unsafe partial struct Polygon
{
    
    private fixed float vertices[MAX_POLYGON_VERTICES * 2];

    private fixed float normals[MAX_POLYGON_VERTICES * 2];

    /// <summary>
    /// The centroid of this polygon
    /// </summary>
    public Vec2 Centroid;

    /// <summary>
    /// The external radius for rounded polygons
    /// </summary>
    public float Radius;

    /// <summary>
    /// The number of polygon vertices
    /// </summary>
    private int count;

    /// <summary>
    /// Construct a polygon shape with a set of vertices and an optional radius
    /// </summary>
    /// <remarks>
    /// This constructor implicitly creates a <see cref="Hull"/> from the points. The hull is
    /// computed in the order of the points. The hull is assumed to be convex.<br/>
    /// A radius greater than 0 will create a rounded polygon. A negative radius
    /// is invalid.
    /// </remarks>
    public Polygon(ReadOnlySpan<Vec2> points, float radius = 0f)
    {
        if (points.Length > MAX_POLYGON_VERTICES)
            throw new ArgumentOutOfRangeException(nameof(points), $"Count must be less than {MAX_POLYGON_VERTICES}");
        
        this = MakePolygon(points, radius);
    }

    /// <summary>
    /// This polygon's vertices
    /// </summary>
    public ReadOnlySpan<Vec2> Vertices
    {
        get
        {
            fixed (float* ptr = vertices)
                return new(ptr,count);
        }
    }

    /// <summary>
    /// The outward normal vectors of this polygon's sides
    /// </summary>
    public ReadOnlySpan<Vec2> Normals
    {
        get
        {
            fixed (float* ptr = normals)
                return new(ptr,count);
        }
    }

    /// <summary>
    /// Copies vertices.
    /// </summary>
    /// <remarks>
    /// <para>Useful in the case that original memory is invalid.</para>
    /// </remarks>
    public Vec2[] CopyVertices()
    {
        Vec2[] result = new Vec2[count];
        fixed (float* ptr = vertices)
            new ReadOnlySpan<Vec2>(ptr, count).CopyTo(result);
        return result;
    }

    /// <summary>
    /// Make a convex polygon from a convex hull.
    /// </summary>
    /// <remarks>
    /// <para>This will assert if the hull is not valid.</para>
    /// <para>Warning: Do not manually fill in the hull data, it must come directly from <see cref="Hull.Compute"/></para>
    /// </remarks>
    /// <param name="points">The points.</param>
    /// <param name="radius">Shape radius, usually in meters.</param>
    public static Polygon MakePolygon(ReadOnlySpan<Vec2> points, float radius)
    {
        if (points.Length > MAX_POLYGON_VERTICES)
            throw new ArgumentOutOfRangeException(nameof(points), $"Count must be less than {MAX_POLYGON_VERTICES}");
        var hull = Hull.Compute(points);
        return b2MakePolygon(hull, radius);
    }

    /// <summary>
    /// Make a convex polygon from a convex hull.
    /// </summary>
    /// <remarks>
    /// <para>This will assert if the hull is not valid.</para>
    /// <para><b>Warning: Do not manually fill in the hull data, it must come directly from <see cref="Hull.Compute"/></b></para>
    /// </remarks>
    /// <param name="hull">The hull.</param>
    /// <param name="radius">Shape radius, usually in meters.</param>
    public static Polygon MakePolygon(in Hull hull, float radius) => b2MakePolygon(in hull, radius);
    
    /// <summary>
    /// Make an offset convex polygon from a convex hull.
    /// </summary>
    /// <remarks>
    /// <para>This will assert if the hull is not valid.</para>
    /// <para>Warning: Do not manually fill in the hull data, it must come directly from <see cref="Hull.Compute"/></para>
    /// </remarks>
    /// <param name="points">The points.</param>
    /// <param name="position">The position.</param>
    /// <param name="rotation">The rotation.</param>
    public static  Polygon MakeOffsetPolygon(Span<Vec2> points, Vec2 position, Rotation rotation)
    {
        if (points.Length > MAX_POLYGON_VERTICES)
            throw new ArgumentOutOfRangeException(nameof(points), $"Count must be less than {MAX_POLYGON_VERTICES}");
        var hull = Hull.Compute(points);
        return b2MakeOffsetPolygon(hull, position, rotation);
    }

    /// <summary>
    /// Make an offset convex polygon from a convex hull.
    /// </summary>
    /// <remarks>
    /// <para>This will assert if the hull is not valid.</para>
    /// <para><b>Warning: Do not manually fill in the hull data, it must come directly from <see cref="Hull.Compute"/></b></para>
    /// </remarks>
    /// <param name="hull">The hull.</param>
    /// <param name="position">The position.</param>
    /// <param name="rotation">The rotation.</param>
    public static Polygon MakeOffsetPolygon(in Hull hull, Vec2 position, Rotation rotation) => b2MakeOffsetPolygon(in hull, position, rotation);
    
    /// <summary>
    /// Make an offset convex polygon from a set of points.
    /// </summary>
    /// <remarks>
    /// <para>This will create a hull and assert if it is not valid.</para>
    /// </remarks>
    public static  Polygon MakeOffsetRoundedPolygon(Span<Vec2> points, Vec2 position, Rotation rotation, float radius)
    {
        if (points.Length > MAX_POLYGON_VERTICES)
            throw new ArgumentOutOfRangeException(nameof(points), $"Count must be less than {MAX_POLYGON_VERTICES}");
        var hull = Hull.Compute(points);
        return MakeOffsetRoundedPolygon(hull, position, rotation, radius);
    }
    
    /// <summary>
    /// Make a square polygon, bypassing the need for a convex hull.
    /// </summary>
    /// <param name="halfWidth">the half-width</param>
    public static Polygon MakeSquare(float halfWidth) => b2MakeSquare(halfWidth);
    
    /// <summary>
    /// Make a box (rectangle) polygon, bypassing the need for a convex hull.
    /// </summary>
    /// <param name="halfWidth">the half-width (x-axis)</param>
    /// <param name="halfHeight">the half-height (y-axis)</param>
    public static Polygon MakeBox(float halfWidth, float halfHeight) => b2MakeBox(halfWidth, halfHeight);
    
    /// <summary>
    /// Make a rounded box, bypassing the need for a convex hull.
    /// </summary>
    /// <param name="halfWidth">the half-width (x-axis)</param>
    /// <param name="halfHeight">the half-height (y-axis)</param>
    /// <param name="radius">the radius of the rounded extension</param>
    public static Polygon MakeRoundedBox(float halfWidth, float halfHeight, float radius) => b2MakeRoundedBox(halfWidth, halfHeight, radius);
    
    /// <summary>
    /// Make an offset box, bypassing the need for a convex hull.
    /// </summary>
    /// <param name="halfWidth">the half-width (x-axis)</param>
    /// <param name="halfHeight">the half-height (y-axis)</param>
    /// <param name="center">the local center of the box</param>
    /// <param name="rotation">the local rotation of the box</param>
    public static Polygon MakeOffsetBox(float halfWidth, float halfHeight, Vec2 center, Rotation rotation) => b2MakeOffsetBox(halfWidth, halfHeight, center, rotation);
    
    /// <summary>
    /// Make an offset rounded box, bypassing the need for a convex hull.
    /// </summary>
    /// <param name="halfWidth">the half-width (x-axis)</param>
    /// <param name="halfHeight">the half-height (y-axis)</param>
    /// <param name="center">the local center of the box</param>
    /// <param name="rotation">the local rotation of the box</param>
    /// <param name="radius">the radius of the rounded extension</param>
    public static Polygon MakeOffsetRoundedBox(float halfWidth, float halfHeight, Vec2 center, Rotation rotation, float radius) => b2MakeOffsetRoundedBox(halfWidth, halfHeight, center, rotation, radius);
    
    /// <summary>
    /// Make an offset convex polygon from a convex hull with a radius.
    /// </summary>
    /// <remarks>
    /// <para>This will assert if the hull is not valid.</para>
    /// <para><b>Warning: Do not manually fill in the hull data, it must come directly from <see cref="Hull.Compute"/></b></para>
    /// </remarks>
    /// <param name="hull">The hull.</param>
    /// <param name="position">The position.</param>
    /// <param name="rotation">The rotation.</param>
    /// <param name="radius">Shape radius, usually in meters.</param>
    public static Polygon MakeOffsetRoundedPolygon(in Hull hull, Vec2 position, Rotation rotation, float radius) => b2MakeOffsetRoundedPolygon(in hull, position, rotation, radius);

    /// <summary>
    /// Compute mass properties of this polygon
    /// </summary>
    /// <param name="density">The density.</param>
    public MassData ComputeMass(float density) => b2ComputePolygonMass(in this, density);

    /// <summary>
    /// Compute the bounding box of this polygon after applying a transform
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="ComputeBounds"/> instead.</para>
    /// </remarks>
    /// <param name="transform">The transform.</param>
    [Obsolete("Use ComputeBounds instead.", false)]
    public AABB ComputeAABB(in Transform transform) => b2ComputePolygonBounds(in this, transform);

    /// <summary>
    /// Test a point for overlap with this convex polygon in local space
    /// </summary>
    /// <param name="point">The point.</param>
    public bool TestPoint(in Vec2 point) => b2PointInPolygon(in this, point) != 0;
  
    /// <summary>
    /// Ray cast against this polygon in local space.
    /// </summary>
    /// <param name="input">Cast geometry, origin or relative transform, translation, and maximum translation fraction in the query's coordinate frame.</param>
    public CastOutput RayCast(in RayCastInput input) => b2CastRayPolygon(in this, in input);

    /// <summary>
    /// <see cref="Shape"/> cast versus this convex polygon.
    /// </summary>
    /// <param name="input">Cast geometry, origin or relative transform, translation, and maximum translation fraction in the query's coordinate frame.</param>
    public CastOutput ShapeCast(in ShapeCastInput input) => b2CastShapePolygon(in this, in input);

    /// <summary>Compute the world bounds of this polygon after applying a transform.</summary>
    public AABB ComputeBounds(in Transform transform) => ComputeAABB(transform);
}