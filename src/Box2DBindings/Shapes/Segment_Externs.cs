using System.Runtime.InteropServices;
namespace Box2D;

partial struct Segment
{
#if NET5_0_OR_GREATER
    private static unsafe AABB b2ComputeSegmentBounds(in Segment shape, Transform transform) => b2ComputeSegmentBoundsFunction.Pointer(shape, transform);

    private static class b2ComputeSegmentBoundsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Segment, Transform, AABB> Pointer =
            (delegate* unmanaged[Cdecl]<in Segment, Transform, AABB>)NativeInterop.GetExport("b2ComputeSegmentBounds");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputeSegmentBounds", ExactSpelling = true)]
    private static extern AABB b2ComputeSegmentBounds(in Segment shape, Transform transform);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput b2CastRaySegment(in Segment shape, in RayCastInput input, byte oneSided) => b2CastRaySegmentFunction.Pointer(shape, input, oneSided);

    private static class b2CastRaySegmentFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Segment, in RayCastInput, byte, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in Segment, in RayCastInput, byte, CastOutput>)NativeInterop.GetExport("b2CastRaySegment");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CastRaySegment", ExactSpelling = true)]
    private static extern CastOutput b2CastRaySegment(in Segment shape, in RayCastInput input, byte oneSided);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput b2CastShapeSegment(in Segment shape, in ShapeCastInput input) => b2CastShapeSegmentFunction.Pointer(shape, input);

    private static class b2CastShapeSegmentFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Segment, in ShapeCastInput, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in Segment, in ShapeCastInput, CastOutput>)NativeInterop.GetExport("b2CastShapeSegment");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CastShapeSegment", ExactSpelling = true)]
    private static extern CastOutput b2CastShapeSegment(in Segment shape, in ShapeCastInput input);
#endif

#if NET5_0_OR_GREATER
    private static unsafe SegmentDistanceResult b2ComputeSegmentDistance(Vec2 p1, Vec2 q1, Vec2 p2, Vec2 q2) => b2ComputeSegmentDistanceFunction.Pointer(p1, q1, p2, q2);

    private static class b2ComputeSegmentDistanceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Vec2, Vec2, Vec2, Vec2, SegmentDistanceResult> Pointer =
            (delegate* unmanaged[Cdecl]<Vec2, Vec2, Vec2, Vec2, SegmentDistanceResult>)NativeInterop.GetExport("b2ComputeSegmentDistance");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputeSegmentDistance", ExactSpelling = true)]
    private static extern SegmentDistanceResult b2ComputeSegmentDistance(Vec2 p1, Vec2 q1, Vec2 p2, Vec2 q2);
#endif
}
