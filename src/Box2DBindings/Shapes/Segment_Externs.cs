using System.Runtime.InteropServices;

namespace Box2D;

partial struct Segment
{
#if NET5_0_OR_GREATER
    private static unsafe AABB b2ComputeSegmentAABB(in Segment shape, Transform transform) => b2ComputeSegmentAABBFunction.Pointer(shape, transform);

    private static unsafe class b2ComputeSegmentAABBFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Segment, Transform, AABB> Pointer =
            (delegate* unmanaged[Cdecl]<in Segment, Transform, AABB>)NativeInterop.GetExport("b2ComputeSegmentAABB");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputeSegmentAABB", ExactSpelling = true)]
    private static extern AABB b2ComputeSegmentAABB(in Segment shape, Transform transform);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput b2RayCastSegment(in RayCastInput input, in Segment shape, byte oneSided) => b2RayCastSegmentFunction.Pointer(input, shape, oneSided);

    private static unsafe class b2RayCastSegmentFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in RayCastInput, in Segment, byte, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in RayCastInput, in Segment, byte, CastOutput>)NativeInterop.GetExport("b2RayCastSegment");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RayCastSegment", ExactSpelling = true)]
    private static extern CastOutput b2RayCastSegment(in RayCastInput input, in Segment shape, byte oneSided);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput b2ShapeCastSegment(in ShapeCastInput input, in Segment shape) => b2ShapeCastSegmentFunction.Pointer(input, shape);

    private static unsafe class b2ShapeCastSegmentFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in ShapeCastInput, in Segment, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in ShapeCastInput, in Segment, CastOutput>)NativeInterop.GetExport("b2ShapeCastSegment");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ShapeCastSegment", ExactSpelling = true)]
    private static extern CastOutput b2ShapeCastSegment(in ShapeCastInput input, in Segment shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe SegmentDistanceResult b2SegmentDistance(Vec2 p1, Vec2 q1, Vec2 p2, Vec2 q2) => b2SegmentDistanceFunction.Pointer(p1, q1, p2, q2);

    private static unsafe class b2SegmentDistanceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Vec2, Vec2, Vec2, Vec2, SegmentDistanceResult> Pointer =
            (delegate* unmanaged[Cdecl]<Vec2, Vec2, Vec2, Vec2, SegmentDistanceResult>)NativeInterop.GetExport("b2SegmentDistance");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2SegmentDistance", ExactSpelling = true)]
    private static extern SegmentDistanceResult b2SegmentDistance(Vec2 p1, Vec2 q1, Vec2 p2, Vec2 q2);
#endif
}
