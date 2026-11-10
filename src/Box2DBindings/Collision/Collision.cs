using JetBrains.Annotations;
using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Functions for computing contact manifolds.
/// </summary>
[PublicAPI]
public static class Collision
{
    /// <summary>
    /// Compute the contact manifold between two circles
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe Manifold Collide(in Circle circleA, Transform xfA, in Circle circleB, Transform xfB) => b2CollideCirclesFunction.Pointer(circleA, xfA, circleB, xfB);

    private static unsafe class b2CollideCirclesFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Circle, Transform, in Circle, Transform, Manifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Circle, Transform, in Circle, Transform, Manifold>)NativeInterop.GetExport("b2CollideCircles");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideCircles", ExactSpelling = true)]
    public static extern Manifold Collide(in Circle circleA, Transform xfA, in Circle circleB, Transform xfB);
#endif

    /// <summary>
    /// Compute the contact manifold between a capsule and circle
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe Manifold Collide(in Capsule capsuleA, Transform xfA, in Circle circleB, Transform xfB) => b2CollideCapsuleAndCircleFunction.Pointer(capsuleA, xfA, circleB, xfB);

    private static unsafe class b2CollideCapsuleAndCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Capsule, Transform, in Circle, Transform, Manifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Capsule, Transform, in Circle, Transform, Manifold>)NativeInterop.GetExport("b2CollideCapsuleAndCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideCapsuleAndCircle", ExactSpelling = true)]
    public static extern Manifold Collide(in Capsule capsuleA, Transform xfA, in Circle circleB, Transform xfB);
#endif

    /// <summary>
    /// Compute the contact manifold between an segment and a circle
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe Manifold Collide(in Segment segmentA, Transform xfA, in Circle circleB, Transform xfB) => b2CollideSegmentAndCircleFunction.Pointer(segmentA, xfA, circleB, xfB);

    private static unsafe class b2CollideSegmentAndCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Segment, Transform, in Circle, Transform, Manifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Segment, Transform, in Circle, Transform, Manifold>)NativeInterop.GetExport("b2CollideSegmentAndCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideSegmentAndCircle", ExactSpelling = true)]
    public static extern Manifold Collide(in Segment segmentA, Transform xfA, in Circle circleB, Transform xfB);
#endif

    /// <summary>
    /// Compute the contact manifold between a polygon and a circle
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe Manifold Collide(in Polygon polygonA, Transform xfA, in Circle circleB, Transform xfB) => b2CollidePolygonAndCircleFunction.Pointer(polygonA, xfA, circleB, xfB);

    private static unsafe class b2CollidePolygonAndCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Polygon, Transform, in Circle, Transform, Manifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Polygon, Transform, in Circle, Transform, Manifold>)NativeInterop.GetExport("b2CollidePolygonAndCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollidePolygonAndCircle", ExactSpelling = true)]
    public static extern Manifold Collide(in Polygon polygonA, Transform xfA, in Circle circleB, Transform xfB);
#endif

    /// <summary>
    /// Compute the contact manifold between a capsule and circle
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe Manifold Collide(in Capsule capsuleA, Transform xfA, in Capsule capsuleB, Transform xfB) => b2CollideCapsulesFunction.Pointer(capsuleA, xfA, capsuleB, xfB);

    private static unsafe class b2CollideCapsulesFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Capsule, Transform, in Capsule, Transform, Manifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Capsule, Transform, in Capsule, Transform, Manifold>)NativeInterop.GetExport("b2CollideCapsules");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideCapsules", ExactSpelling = true)]
    public static extern Manifold Collide(in Capsule capsuleA, Transform xfA, in Capsule capsuleB, Transform xfB);
#endif

    /// <summary>
    /// Compute the contact manifold between an segment and a capsule
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe Manifold Collide(in Segment segmentA, Transform xfA, in Capsule capsuleB, Transform xfB) => b2CollideSegmentAndCapsuleFunction.Pointer(segmentA, xfA, capsuleB, xfB);

    private static unsafe class b2CollideSegmentAndCapsuleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Segment, Transform, in Capsule, Transform, Manifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Segment, Transform, in Capsule, Transform, Manifold>)NativeInterop.GetExport("b2CollideSegmentAndCapsule");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideSegmentAndCapsule", ExactSpelling = true)]
    public static extern Manifold Collide(in Segment segmentA, Transform xfA, in Capsule capsuleB, Transform xfB);
#endif

    /// <summary>
    /// Compute the contact manifold between a polygon and capsule
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe Manifold Collide(in Polygon polygonA, Transform xfA, in Capsule capsuleB, Transform xfB) => b2CollidePolygonAndCapsuleFunction.Pointer(polygonA, xfA, capsuleB, xfB);

    private static unsafe class b2CollidePolygonAndCapsuleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Polygon, Transform, in Capsule, Transform, Manifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Polygon, Transform, in Capsule, Transform, Manifold>)NativeInterop.GetExport("b2CollidePolygonAndCapsule");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollidePolygonAndCapsule", ExactSpelling = true)]
    public static extern Manifold Collide(in Polygon polygonA, Transform xfA, in Capsule capsuleB, Transform xfB);
#endif

    /// <summary>
    /// Compute the contact manifold between two polygons
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe Manifold Collide(in Polygon polygonA, Transform xfA, in Polygon polygonB, Transform xfB) => b2CollidePolygonsFunction.Pointer(polygonA, xfA, polygonB, xfB);

    private static unsafe class b2CollidePolygonsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Polygon, Transform, in Polygon, Transform, Manifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Polygon, Transform, in Polygon, Transform, Manifold>)NativeInterop.GetExport("b2CollidePolygons");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollidePolygons", ExactSpelling = true)]
    public static extern Manifold Collide(in Polygon polygonA, Transform xfA, in Polygon polygonB, Transform xfB);
#endif

    /// <summary>
    /// Compute the contact manifold between a segment and a polygon
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe Manifold Collide(in Segment segmentA, Transform xfA, in Polygon polygonB, Transform xfB) => b2CollideSegmentAndPolygonFunction.Pointer(segmentA, xfA, polygonB, xfB);

    private static unsafe class b2CollideSegmentAndPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Segment, Transform, in Polygon, Transform, Manifold> Pointer =
            (delegate* unmanaged[Cdecl]<in Segment, Transform, in Polygon, Transform, Manifold>)NativeInterop.GetExport("b2CollideSegmentAndPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideSegmentAndPolygon", ExactSpelling = true)]
    public static extern Manifold Collide(in Segment segmentA, Transform xfA, in Polygon polygonB, Transform xfB);
#endif

    /// <summary>
    /// Compute the contact manifold between a chain segment and a circle
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe Manifold Collide(in ChainSegment segmentA, Transform xfA, in Circle circleB, Transform xfB) => b2CollideChainSegmentAndCircleFunction.Pointer(segmentA, xfA, circleB, xfB);

    private static unsafe class b2CollideChainSegmentAndCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in ChainSegment, Transform, in Circle, Transform, Manifold> Pointer =
            (delegate* unmanaged[Cdecl]<in ChainSegment, Transform, in Circle, Transform, Manifold>)NativeInterop.GetExport("b2CollideChainSegmentAndCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideChainSegmentAndCircle", ExactSpelling = true)]
    public static extern Manifold Collide(in ChainSegment segmentA, Transform xfA, in Circle circleB, Transform xfB);
#endif

    /// <summary>
    /// Compute the contact manifold between a chain segment and a capsule
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe Manifold Collide(in ChainSegment segmentA, Transform xfA, in Capsule capsuleB, Transform xfB, ref SimplexCache cache) => b2CollideChainSegmentAndCapsuleFunction.Pointer(segmentA, xfA, capsuleB, xfB, ref cache);

    private static unsafe class b2CollideChainSegmentAndCapsuleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in ChainSegment, Transform, in Capsule, Transform, ref SimplexCache, Manifold> Pointer =
            (delegate* unmanaged[Cdecl]<in ChainSegment, Transform, in Capsule, Transform, ref SimplexCache, Manifold>)NativeInterop.GetExport("b2CollideChainSegmentAndCapsule");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideChainSegmentAndCapsule", ExactSpelling = true)]
    public static extern Manifold Collide(in ChainSegment segmentA, Transform xfA, in Capsule capsuleB, Transform xfB, ref SimplexCache cache);
#endif

    /// <summary>
    /// Compute the contact manifold between a chain segment and a rounded polygon
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe Manifold Collide(in ChainSegment segmentA, in Transform xfA, in Polygon polygonB, in Transform xfB, ref SimplexCache cache) => b2CollideChainSegmentAndPolygonFunction.Pointer(segmentA, xfA, polygonB, xfB, ref cache);

    private static unsafe class b2CollideChainSegmentAndPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in ChainSegment, in Transform, in Polygon, in Transform, ref SimplexCache, Manifold> Pointer =
            (delegate* unmanaged[Cdecl]<in ChainSegment, in Transform, in Polygon, in Transform, ref SimplexCache, Manifold>)NativeInterop.GetExport("b2CollideChainSegmentAndPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CollideChainSegmentAndPolygon", ExactSpelling = true)]
    public static extern Manifold Collide(in ChainSegment segmentA, in Transform xfA, in Polygon polygonB, in Transform xfB, ref SimplexCache cache);
#endif
}
