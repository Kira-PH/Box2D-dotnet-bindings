using System.Runtime.InteropServices;
using System;

namespace Box2D;

/// <summary>Standalone narrow-phase collision queries.</summary>
public static class Collision
{
#if NET5_0_OR_GREATER
    private static unsafe LocalManifold b2CollideCircles(in Circle circleA, in Circle circleB, Transform transform) => b2CollideCirclesFunction.Pointer(circleA, circleB, transform);

    private static class b2CollideCirclesFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Circle, in Circle, Transform, LocalManifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Circle, in Circle, Transform, LocalManifold>)NativeInterop.GetExport("b2CollideCircles");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideCircles", ExactSpelling = true)]
    private static extern LocalManifold b2CollideCircles(in Circle circleA, in Circle circleB, Transform transform);
#endif

    /// <summary>
    /// Compute the contact manifold between two circles
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>The returned normal and contact points are expressed in frame A, not world space. Transform a returned point by shape A's world transform to obtain its world position.</para>
    /// </remarks>
    /// <param name="circleA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="circleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="transform">Pose of shape B relative to shape A's local frame.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    public static LocalManifold Collide(in Circle circleA, in Circle circleB, Transform transform) => b2CollideCircles(circleA, circleB, transform);

    /// <summary>
    /// Compute the contact manifold between two circles
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>Compatibility overload accepting two world transforms. It converts the query to frame A, rotates the normal into world axes, and returns anchors relative to each supplied transform's position. The obsolete <see cref="ManifoldPoint.Point"/> is unavailable; prefer the relative-transform overload and <see cref="LocalManifold"/>.</para>
    /// </remarks>
    /// <param name="circleA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfA"><see cref="World"/> transform of shape A.</param>
    /// <param name="circleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfB"><see cref="World"/> transform of shape B.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    [Obsolete("Use Collide(shapeA, shapeB, relativeTransform) and LocalManifold instead.", false)]
    public static Manifold Collide(in Circle circleA, Transform xfA, in Circle circleB, Transform xfB) => new(b2CollideCircles(circleA, circleB, RelativeTransform(xfA, xfB)), xfA, xfB);

#if NET5_0_OR_GREATER
    private static unsafe LocalManifold b2CollideCapsuleAndCircle(in Capsule capsuleA, in Circle circleB, Transform transform) => b2CollideCapsuleAndCircleFunction.Pointer(capsuleA, circleB, transform);

    private static class b2CollideCapsuleAndCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Capsule, in Circle, Transform, LocalManifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Capsule, in Circle, Transform, LocalManifold>)NativeInterop.GetExport("b2CollideCapsuleAndCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideCapsuleAndCircle", ExactSpelling = true)]
    private static extern LocalManifold b2CollideCapsuleAndCircle(in Capsule capsuleA, in Circle circleB, Transform transform);
#endif

    /// <summary>
    /// Compute the contact manifold between a capsule and circle
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>The returned normal and contact points are expressed in frame A, not world space. Transform a returned point by shape A's world transform to obtain its world position.</para>
    /// </remarks>
    /// <param name="capsuleA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="circleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="transform">Pose of shape B relative to shape A's local frame.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    public static LocalManifold Collide(in Capsule capsuleA, in Circle circleB, Transform transform) => b2CollideCapsuleAndCircle(capsuleA, circleB, transform);

    /// <summary>
    /// Compute the contact manifold between a capsule and circle
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>Compatibility overload accepting two world transforms. It converts the query to frame A, rotates the normal into world axes, and returns anchors relative to each supplied transform's position. The obsolete <see cref="ManifoldPoint.Point"/> is unavailable; prefer the relative-transform overload and <see cref="LocalManifold"/>.</para>
    /// </remarks>
    /// <param name="capsuleA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfA"><see cref="World"/> transform of shape A.</param>
    /// <param name="circleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfB"><see cref="World"/> transform of shape B.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    [Obsolete("Use Collide(shapeA, shapeB, relativeTransform) and LocalManifold instead.", false)]
    public static Manifold Collide(in Capsule capsuleA, Transform xfA, in Circle circleB, Transform xfB) => new(b2CollideCapsuleAndCircle(capsuleA, circleB, RelativeTransform(xfA, xfB)), xfA, xfB);

#if NET5_0_OR_GREATER
    private static unsafe LocalManifold b2CollideSegmentAndCircle(in Segment segmentA, in Circle circleB, Transform transform) => b2CollideSegmentAndCircleFunction.Pointer(segmentA, circleB, transform);

    private static class b2CollideSegmentAndCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Segment, in Circle, Transform, LocalManifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Segment, in Circle, Transform, LocalManifold>)NativeInterop.GetExport("b2CollideSegmentAndCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideSegmentAndCircle", ExactSpelling = true)]
    private static extern LocalManifold b2CollideSegmentAndCircle(in Segment segmentA, in Circle circleB, Transform transform);
#endif

    /// <summary>
    /// Compute the contact manifold between a segment and a circle
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>The returned normal and contact points are expressed in frame A, not world space. Transform a returned point by shape A's world transform to obtain its world position.</para>
    /// </remarks>
    /// <param name="segmentA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="circleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="transform">Pose of shape B relative to shape A's local frame.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    public static LocalManifold Collide(in Segment segmentA, in Circle circleB, Transform transform) => b2CollideSegmentAndCircle(segmentA, circleB, transform);

    /// <summary>
    /// Compute the contact manifold between a segment and a circle
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>Compatibility overload accepting two world transforms. It converts the query to frame A, rotates the normal into world axes, and returns anchors relative to each supplied transform's position. The obsolete <see cref="ManifoldPoint.Point"/> is unavailable; prefer the relative-transform overload and <see cref="LocalManifold"/>.</para>
    /// </remarks>
    /// <param name="segmentA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfA"><see cref="World"/> transform of shape A.</param>
    /// <param name="circleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfB"><see cref="World"/> transform of shape B.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    [Obsolete("Use Collide(shapeA, shapeB, relativeTransform) and LocalManifold instead.", false)]
    public static Manifold Collide(in Segment segmentA, Transform xfA, in Circle circleB, Transform xfB) => new(b2CollideSegmentAndCircle(segmentA, circleB, RelativeTransform(xfA, xfB)), xfA, xfB);

#if NET5_0_OR_GREATER
    private static unsafe LocalManifold b2CollidePolygonAndCircle(in Polygon polygonA, in Circle circleB, Transform transform) => b2CollidePolygonAndCircleFunction.Pointer(polygonA, circleB, transform);

    private static class b2CollidePolygonAndCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Polygon, in Circle, Transform, LocalManifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Polygon, in Circle, Transform, LocalManifold>)NativeInterop.GetExport("b2CollidePolygonAndCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollidePolygonAndCircle", ExactSpelling = true)]
    private static extern LocalManifold b2CollidePolygonAndCircle(in Polygon polygonA, in Circle circleB, Transform transform);
#endif

    /// <summary>
    /// Compute the contact manifold between a polygon and a circle
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>The returned normal and contact points are expressed in frame A, not world space. Transform a returned point by shape A's world transform to obtain its world position.</para>
    /// </remarks>
    /// <param name="polygonA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="circleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="transform">Pose of shape B relative to shape A's local frame.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    public static LocalManifold Collide(in Polygon polygonA, in Circle circleB, Transform transform) => b2CollidePolygonAndCircle(polygonA, circleB, transform);

    /// <summary>
    /// Compute the contact manifold between a polygon and a circle
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>Compatibility overload accepting two world transforms. It converts the query to frame A, rotates the normal into world axes, and returns anchors relative to each supplied transform's position. The obsolete <see cref="ManifoldPoint.Point"/> is unavailable; prefer the relative-transform overload and <see cref="LocalManifold"/>.</para>
    /// </remarks>
    /// <param name="polygonA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfA"><see cref="World"/> transform of shape A.</param>
    /// <param name="circleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfB"><see cref="World"/> transform of shape B.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    [Obsolete("Use Collide(shapeA, shapeB, relativeTransform) and LocalManifold instead.", false)]
    public static Manifold Collide(in Polygon polygonA, Transform xfA, in Circle circleB, Transform xfB) => new(b2CollidePolygonAndCircle(polygonA, circleB, RelativeTransform(xfA, xfB)), xfA, xfB);

#if NET5_0_OR_GREATER
    private static unsafe LocalManifold b2CollideCapsules(in Capsule capsuleA, in Capsule capsuleB, Transform transform) => b2CollideCapsulesFunction.Pointer(capsuleA, capsuleB, transform);

    private static class b2CollideCapsulesFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Capsule, in Capsule, Transform, LocalManifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Capsule, in Capsule, Transform, LocalManifold>)NativeInterop.GetExport("b2CollideCapsules");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideCapsules", ExactSpelling = true)]
    private static extern LocalManifold b2CollideCapsules(in Capsule capsuleA, in Capsule capsuleB, Transform transform);
#endif

    /// <summary>
    /// Compute the contact manifold between two capsules
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>The returned normal and contact points are expressed in frame A, not world space. Transform a returned point by shape A's world transform to obtain its world position.</para>
    /// </remarks>
    /// <param name="capsuleA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="capsuleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="transform">Pose of shape B relative to shape A's local frame.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    public static LocalManifold Collide(in Capsule capsuleA, in Capsule capsuleB, Transform transform) => b2CollideCapsules(capsuleA, capsuleB, transform);

    /// <summary>
    /// Compute the contact manifold between two capsules
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>Compatibility overload accepting two world transforms. It converts the query to frame A, rotates the normal into world axes, and returns anchors relative to each supplied transform's position. The obsolete <see cref="ManifoldPoint.Point"/> is unavailable; prefer the relative-transform overload and <see cref="LocalManifold"/>.</para>
    /// </remarks>
    /// <param name="capsuleA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfA"><see cref="World"/> transform of shape A.</param>
    /// <param name="capsuleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfB"><see cref="World"/> transform of shape B.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    [Obsolete("Use Collide(shapeA, shapeB, relativeTransform) and LocalManifold instead.", false)]
    public static Manifold Collide(in Capsule capsuleA, Transform xfA, in Capsule capsuleB, Transform xfB) => new(b2CollideCapsules(capsuleA, capsuleB, RelativeTransform(xfA, xfB)), xfA, xfB);

#if NET5_0_OR_GREATER
    private static unsafe LocalManifold b2CollideSegmentAndCapsule(in Segment segmentA, in Capsule capsuleB, Transform transform) => b2CollideSegmentAndCapsuleFunction.Pointer(segmentA, capsuleB, transform);

    private static class b2CollideSegmentAndCapsuleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Segment, in Capsule, Transform, LocalManifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Segment, in Capsule, Transform, LocalManifold>)NativeInterop.GetExport("b2CollideSegmentAndCapsule");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideSegmentAndCapsule", ExactSpelling = true)]
    private static extern LocalManifold b2CollideSegmentAndCapsule(in Segment segmentA, in Capsule capsuleB, Transform transform);
#endif

    /// <summary>
    /// Compute the contact manifold between a segment and a capsule
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>The returned normal and contact points are expressed in frame A, not world space. Transform a returned point by shape A's world transform to obtain its world position.</para>
    /// </remarks>
    /// <param name="segmentA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="capsuleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="transform">Pose of shape B relative to shape A's local frame.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    public static LocalManifold Collide(in Segment segmentA, in Capsule capsuleB, Transform transform) => b2CollideSegmentAndCapsule(segmentA, capsuleB, transform);

    /// <summary>
    /// Compute the contact manifold between a segment and a capsule
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>Compatibility overload accepting two world transforms. It converts the query to frame A, rotates the normal into world axes, and returns anchors relative to each supplied transform's position. The obsolete <see cref="ManifoldPoint.Point"/> is unavailable; prefer the relative-transform overload and <see cref="LocalManifold"/>.</para>
    /// </remarks>
    /// <param name="segmentA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfA"><see cref="World"/> transform of shape A.</param>
    /// <param name="capsuleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfB"><see cref="World"/> transform of shape B.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    [Obsolete("Use Collide(shapeA, shapeB, relativeTransform) and LocalManifold instead.", false)]
    public static Manifold Collide(in Segment segmentA, Transform xfA, in Capsule capsuleB, Transform xfB) => new(b2CollideSegmentAndCapsule(segmentA, capsuleB, RelativeTransform(xfA, xfB)), xfA, xfB);

#if NET5_0_OR_GREATER
    private static unsafe LocalManifold b2CollidePolygonAndCapsule(in Polygon polygonA, in Capsule capsuleB, Transform transform) => b2CollidePolygonAndCapsuleFunction.Pointer(polygonA, capsuleB, transform);

    private static class b2CollidePolygonAndCapsuleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Polygon, in Capsule, Transform, LocalManifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Polygon, in Capsule, Transform, LocalManifold>)NativeInterop.GetExport("b2CollidePolygonAndCapsule");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollidePolygonAndCapsule", ExactSpelling = true)]
    private static extern LocalManifold b2CollidePolygonAndCapsule(in Polygon polygonA, in Capsule capsuleB, Transform transform);
#endif

    /// <summary>
    /// Compute the contact manifold between a polygon and capsule
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>The returned normal and contact points are expressed in frame A, not world space. Transform a returned point by shape A's world transform to obtain its world position.</para>
    /// </remarks>
    /// <param name="polygonA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="capsuleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="transform">Pose of shape B relative to shape A's local frame.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    public static LocalManifold Collide(in Polygon polygonA, in Capsule capsuleB, Transform transform) => b2CollidePolygonAndCapsule(polygonA, capsuleB, transform);

    /// <summary>
    /// Compute the contact manifold between a polygon and capsule
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>Compatibility overload accepting two world transforms. It converts the query to frame A, rotates the normal into world axes, and returns anchors relative to each supplied transform's position. The obsolete <see cref="ManifoldPoint.Point"/> is unavailable; prefer the relative-transform overload and <see cref="LocalManifold"/>.</para>
    /// </remarks>
    /// <param name="polygonA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfA"><see cref="World"/> transform of shape A.</param>
    /// <param name="capsuleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfB"><see cref="World"/> transform of shape B.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    [Obsolete("Use Collide(shapeA, shapeB, relativeTransform) and LocalManifold instead.", false)]
    public static Manifold Collide(in Polygon polygonA, Transform xfA, in Capsule capsuleB, Transform xfB) => new(b2CollidePolygonAndCapsule(polygonA, capsuleB, RelativeTransform(xfA, xfB)), xfA, xfB);

#if NET5_0_OR_GREATER
    private static unsafe LocalManifold b2CollidePolygons(in Polygon polygonA, in Polygon polygonB, Transform transform) => b2CollidePolygonsFunction.Pointer(polygonA, polygonB, transform);

    private static class b2CollidePolygonsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Polygon, in Polygon, Transform, LocalManifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Polygon, in Polygon, Transform, LocalManifold>)NativeInterop.GetExport("b2CollidePolygons");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollidePolygons", ExactSpelling = true)]
    private static extern LocalManifold b2CollidePolygons(in Polygon polygonA, in Polygon polygonB, Transform transform);
#endif

    /// <summary>
    /// Compute the contact manifold between two polygons
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>The returned normal and contact points are expressed in frame A, not world space. Transform a returned point by shape A's world transform to obtain its world position.</para>
    /// </remarks>
    /// <param name="polygonA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="polygonB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="transform">Pose of shape B relative to shape A's local frame.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    public static LocalManifold Collide(in Polygon polygonA, in Polygon polygonB, Transform transform) => b2CollidePolygons(polygonA, polygonB, transform);

    /// <summary>
    /// Compute the contact manifold between two polygons
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>Compatibility overload accepting two world transforms. It converts the query to frame A, rotates the normal into world axes, and returns anchors relative to each supplied transform's position. The obsolete <see cref="ManifoldPoint.Point"/> is unavailable; prefer the relative-transform overload and <see cref="LocalManifold"/>.</para>
    /// </remarks>
    /// <param name="polygonA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfA"><see cref="World"/> transform of shape A.</param>
    /// <param name="polygonB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfB"><see cref="World"/> transform of shape B.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    [Obsolete("Use Collide(shapeA, shapeB, relativeTransform) and LocalManifold instead.", false)]
    public static Manifold Collide(in Polygon polygonA, Transform xfA, in Polygon polygonB, Transform xfB) => new(b2CollidePolygons(polygonA, polygonB, RelativeTransform(xfA, xfB)), xfA, xfB);

#if NET5_0_OR_GREATER
    private static unsafe LocalManifold b2CollideSegmentAndPolygon(in Segment segmentA, in Polygon polygonB, Transform transform) => b2CollideSegmentAndPolygonFunction.Pointer(segmentA, polygonB, transform);

    private static class b2CollideSegmentAndPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Segment, in Polygon, Transform, LocalManifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Segment, in Polygon, Transform, LocalManifold>)NativeInterop.GetExport("b2CollideSegmentAndPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideSegmentAndPolygon", ExactSpelling = true)]
    private static extern LocalManifold b2CollideSegmentAndPolygon(in Segment segmentA, in Polygon polygonB, Transform transform);
#endif

    /// <summary>
    /// Compute the contact manifold between a segment and a polygon
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>The returned normal and contact points are expressed in frame A, not world space. Transform a returned point by shape A's world transform to obtain its world position.</para>
    /// </remarks>
    /// <param name="segmentA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="polygonB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="transform">Pose of shape B relative to shape A's local frame.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    public static LocalManifold Collide(in Segment segmentA, in Polygon polygonB, Transform transform) => b2CollideSegmentAndPolygon(segmentA, polygonB, transform);

    /// <summary>
    /// Compute the contact manifold between a segment and a polygon
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>Compatibility overload accepting two world transforms. It converts the query to frame A, rotates the normal into world axes, and returns anchors relative to each supplied transform's position. The obsolete <see cref="ManifoldPoint.Point"/> is unavailable; prefer the relative-transform overload and <see cref="LocalManifold"/>.</para>
    /// </remarks>
    /// <param name="segmentA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfA"><see cref="World"/> transform of shape A.</param>
    /// <param name="polygonB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfB"><see cref="World"/> transform of shape B.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    [Obsolete("Use Collide(shapeA, shapeB, relativeTransform) and LocalManifold instead.", false)]
    public static Manifold Collide(in Segment segmentA, Transform xfA, in Polygon polygonB, Transform xfB) => new(b2CollideSegmentAndPolygon(segmentA, polygonB, RelativeTransform(xfA, xfB)), xfA, xfB);

#if NET5_0_OR_GREATER
    private static unsafe LocalManifold b2CollideChainSegmentAndCircle(in ChainSegment segmentA, in Circle circleB, Transform transform) => b2CollideChainSegmentAndCircleFunction.Pointer(segmentA, circleB, transform);

    private static class b2CollideChainSegmentAndCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in ChainSegment, in Circle, Transform, LocalManifold> Pointer =
            (delegate* unmanaged[Cdecl]<in ChainSegment, in Circle, Transform, LocalManifold>)NativeInterop.GetExport("b2CollideChainSegmentAndCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideChainSegmentAndCircle", ExactSpelling = true)]
    private static extern LocalManifold b2CollideChainSegmentAndCircle(in ChainSegment segmentA, in Circle circleB, Transform transform);
#endif

    /// <summary>
    /// Compute the contact manifold between a chain segment and a circle
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>The returned normal and contact points are expressed in frame A, not world space. Transform a returned point by shape A's world transform to obtain its world position.</para>
    /// </remarks>
    /// <param name="segmentA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="circleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="transform">Pose of shape B relative to shape A's local frame.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    public static LocalManifold Collide(in ChainSegment segmentA, in Circle circleB, Transform transform) => b2CollideChainSegmentAndCircle(segmentA, circleB, transform);

    /// <summary>
    /// Compute the contact manifold between a chain segment and a circle
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>Compatibility overload accepting two world transforms. It converts the query to frame A, rotates the normal into world axes, and returns anchors relative to each supplied transform's position. The obsolete <see cref="ManifoldPoint.Point"/> is unavailable; prefer the relative-transform overload and <see cref="LocalManifold"/>.</para>
    /// </remarks>
    /// <param name="segmentA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfA"><see cref="World"/> transform of shape A.</param>
    /// <param name="circleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfB"><see cref="World"/> transform of shape B.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    [Obsolete("Use Collide(shapeA, shapeB, relativeTransform) and LocalManifold instead.", false)]
    public static Manifold Collide(in ChainSegment segmentA, Transform xfA, in Circle circleB, Transform xfB) => new(b2CollideChainSegmentAndCircle(segmentA, circleB, RelativeTransform(xfA, xfB)), xfA, xfB);

#if NET5_0_OR_GREATER
    private static unsafe LocalManifold b2CollideChainSegmentAndCapsule(in ChainSegment segmentA, in Capsule capsuleB, Transform transform, ref SimplexCache cache) => b2CollideChainSegmentAndCapsuleFunction.Pointer(segmentA, capsuleB, transform, ref cache);

    private static class b2CollideChainSegmentAndCapsuleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in ChainSegment, in Capsule, Transform, ref SimplexCache, LocalManifold> Pointer =
            (delegate* unmanaged[Cdecl]<in ChainSegment, in Capsule, Transform, ref SimplexCache, LocalManifold>)NativeInterop.GetExport("b2CollideChainSegmentAndCapsule");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideChainSegmentAndCapsule", ExactSpelling = true)]
    private static extern LocalManifold b2CollideChainSegmentAndCapsule(in ChainSegment segmentA, in Capsule capsuleB, Transform transform, ref SimplexCache cache);
#endif

    /// <summary>
    /// Compute the contact manifold between a chain segment and a capsule
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>The returned normal and contact points are expressed in frame A, not world space. Transform a returned point by shape A's world transform to obtain its world position.</para>
    /// </remarks>
    /// <param name="segmentA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="capsuleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="transform">Pose of shape B relative to shape A's local frame.</param>
    /// <param name="cache">Input/output warm-start cache. Initialize to zero on the first query and reuse only for the same shape pair.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    public static LocalManifold Collide(in ChainSegment segmentA, in Capsule capsuleB, Transform transform, ref SimplexCache cache) => b2CollideChainSegmentAndCapsule(segmentA, capsuleB, transform, ref cache);

    /// <summary>
    /// Compute the contact manifold between a chain segment and a capsule
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>Compatibility overload accepting two world transforms. It converts the query to frame A, rotates the normal into world axes, and returns anchors relative to each supplied transform's position. The obsolete <see cref="ManifoldPoint.Point"/> is unavailable; prefer the relative-transform overload and <see cref="LocalManifold"/>.</para>
    /// </remarks>
    /// <param name="segmentA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfA"><see cref="World"/> transform of shape A.</param>
    /// <param name="capsuleB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfB"><see cref="World"/> transform of shape B.</param>
    /// <param name="cache">Input/output warm-start cache. Initialize to zero on the first query and reuse only for the same shape pair.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    [Obsolete("Use Collide(shapeA, shapeB, relativeTransform) and LocalManifold instead.", false)]
    public static Manifold Collide(in ChainSegment segmentA, Transform xfA, in Capsule capsuleB, Transform xfB, ref SimplexCache cache) => new(b2CollideChainSegmentAndCapsule(segmentA, capsuleB, RelativeTransform(xfA, xfB), ref cache), xfA, xfB);

#if NET5_0_OR_GREATER
    private static unsafe LocalManifold b2CollideChainSegmentAndPolygon(in ChainSegment segmentA, in Polygon polygonB, Transform transform, ref SimplexCache cache) => b2CollideChainSegmentAndPolygonFunction.Pointer(segmentA, polygonB, transform, ref cache);

    private static class b2CollideChainSegmentAndPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in ChainSegment, in Polygon, Transform, ref SimplexCache, LocalManifold> Pointer =
            (delegate* unmanaged[Cdecl]<in ChainSegment, in Polygon, Transform, ref SimplexCache, LocalManifold>)NativeInterop.GetExport("b2CollideChainSegmentAndPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideChainSegmentAndPolygon", ExactSpelling = true)]
    private static extern LocalManifold b2CollideChainSegmentAndPolygon(in ChainSegment segmentA, in Polygon polygonB, Transform transform, ref SimplexCache cache);
#endif

    /// <summary>
    /// Compute the contact manifold between a chain segment and a rounded polygon
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>The returned normal and contact points are expressed in frame A, not world space. Transform a returned point by shape A's world transform to obtain its world position.</para>
    /// </remarks>
    /// <param name="segmentA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="polygonB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="transform">Pose of shape B relative to shape A's local frame.</param>
    /// <param name="cache">Input/output warm-start cache. Initialize to zero on the first query and reuse only for the same shape pair.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    public static LocalManifold Collide(in ChainSegment segmentA, in Polygon polygonB, Transform transform, ref SimplexCache cache) => b2CollideChainSegmentAndPolygon(segmentA, polygonB, transform, ref cache);

    /// <summary>
    /// Compute the contact manifold between a chain segment and a rounded polygon
    /// </summary>
    /// <remarks>
    /// <para>This query is standalone and does not modify a simulation world.</para>
    /// <para>Compatibility overload accepting two world transforms. It converts the query to frame A, rotates the normal into world axes, and returns anchors relative to each supplied transform's position. The obsolete <see cref="ManifoldPoint.Point"/> is unavailable; prefer the relative-transform overload and <see cref="LocalManifold"/>.</para>
    /// </remarks>
    /// <param name="segmentA">Shape A with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfA"><see cref="World"/> transform of shape A.</param>
    /// <param name="polygonB">Shape B with geometry expressed in its local coordinate frame.</param>
    /// <param name="xfB"><see cref="World"/> transform of shape B.</param>
    /// <param name="cache">Input/output warm-start cache. Initialize to zero on the first query and reuse only for the same shape pair.</param>
    /// <returns>The contact manifold. It contains zero points when there is no contact.</returns>
    [Obsolete("Use Collide(shapeA, shapeB, relativeTransform) and LocalManifold instead.", false)]
    public static Manifold Collide(in ChainSegment segmentA, in Transform xfA, in Polygon polygonB, in Transform xfB, ref SimplexCache cache) => new(b2CollideChainSegmentAndPolygon(segmentA, polygonB, RelativeTransform(xfA, xfB), ref cache), xfA, xfB);
}
