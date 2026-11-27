using System.Runtime.InteropServices;
namespace Box2D;
public partial struct Circle
{
#if NET5_0_OR_GREATER
    private static unsafe MassData b2ComputeCircleMass(in Circle shape, float density) => b2ComputeCircleMassFunction.Pointer(shape, density);

    private static class b2ComputeCircleMassFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Circle, float, MassData> Pointer =
            (delegate* unmanaged[Cdecl]<in Circle, float, MassData>)NativeInterop.GetExport("b2ComputeCircleMass");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputeCircleMass", ExactSpelling = true)]
    private static extern MassData b2ComputeCircleMass(in Circle shape, float density);
#endif

#if NET5_0_OR_GREATER
    private static unsafe AABB b2ComputeCircleBounds(in Circle shape, Transform transform) => b2ComputeCircleBoundsFunction.Pointer(shape, transform);

    private static class b2ComputeCircleBoundsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Circle, Transform, AABB> Pointer =
            (delegate* unmanaged[Cdecl]<in Circle, Transform, AABB>)NativeInterop.GetExport("b2ComputeCircleBounds");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputeCircleBounds", ExactSpelling = true)]
    private static extern AABB b2ComputeCircleBounds(in Circle shape, Transform transform);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2PointInCircle(in Circle shape, Vec2 point) => b2PointInCircleFunction.Pointer(shape, point);

    private static class b2PointInCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Circle, Vec2, byte> Pointer =
            (delegate* unmanaged[Cdecl]<in Circle, Vec2, byte>)NativeInterop.GetExport("b2PointInCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PointInCircle", ExactSpelling = true)]
    private static extern byte b2PointInCircle(in Circle shape, Vec2 point);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput b2CastRayCircle(in Circle shape, in RayCastInput input) => b2CastRayCircleFunction.Pointer(shape, input);

    private static class b2CastRayCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Circle, in RayCastInput, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in Circle, in RayCastInput, CastOutput>)NativeInterop.GetExport("b2CastRayCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CastRayCircle", ExactSpelling = true)]
    private static extern CastOutput b2CastRayCircle(in Circle shape, in RayCastInput input);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput b2CastShapeCircle(in Circle shape, in ShapeCastInput input) => b2CastShapeCircleFunction.Pointer(shape, input);

    private static class b2CastShapeCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Circle, in ShapeCastInput, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in Circle, in ShapeCastInput, CastOutput>)NativeInterop.GetExport("b2CastShapeCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CastShapeCircle", ExactSpelling = true)]
    private static extern CastOutput b2CastShapeCircle(in Circle shape, in ShapeCastInput input);
#endif
}
