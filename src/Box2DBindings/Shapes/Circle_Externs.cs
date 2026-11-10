using System.Runtime.InteropServices;

namespace Box2D;
public partial struct Circle
{
#if NET5_0_OR_GREATER
    private static unsafe MassData b2ComputeCircleMass(in Circle shape, float density) => b2ComputeCircleMassFunction.Pointer(shape, density);

    private static unsafe class b2ComputeCircleMassFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Circle, float, MassData> Pointer =
            (delegate* unmanaged[Cdecl]<in Circle, float, MassData>)NativeInterop.GetExport("b2ComputeCircleMass");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputeCircleMass", ExactSpelling = true)]
    private static extern MassData b2ComputeCircleMass(in Circle shape, float density);
#endif

#if NET5_0_OR_GREATER
    private static unsafe AABB b2ComputeCircleAABB(in Circle shape, in Transform transform) => b2ComputeCircleAABBFunction.Pointer(shape, transform);

    private static unsafe class b2ComputeCircleAABBFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Circle, in Transform, AABB> Pointer =
            (delegate* unmanaged[Cdecl]<in Circle, in Transform, AABB>)NativeInterop.GetExport("b2ComputeCircleAABB");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputeCircleAABB", ExactSpelling = true)]
    private static extern AABB b2ComputeCircleAABB(in Circle shape, in Transform transform);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2PointInCircle(in Vec2 point, in Circle shape) => b2PointInCircleFunction.Pointer(point, shape);

    private static unsafe class b2PointInCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Vec2, in Circle, byte> Pointer =
            (delegate* unmanaged[Cdecl]<in Vec2, in Circle, byte>)NativeInterop.GetExport("b2PointInCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PointInCircle", ExactSpelling = true)]
    private static extern byte b2PointInCircle(in Vec2 point, in Circle shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput b2RayCastCircle(in RayCastInput input, in Circle shape) => b2RayCastCircleFunction.Pointer(input, shape);

    private static unsafe class b2RayCastCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in RayCastInput, in Circle, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in RayCastInput, in Circle, CastOutput>)NativeInterop.GetExport("b2RayCastCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RayCastCircle", ExactSpelling = true)]
    private static extern CastOutput b2RayCastCircle(in RayCastInput input, in Circle shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput b2ShapeCastCircle(in ShapeCastInput input, in Circle shape) => b2ShapeCastCircleFunction.Pointer(input, shape);

    private static unsafe class b2ShapeCastCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in ShapeCastInput, in Circle, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in ShapeCastInput, in Circle, CastOutput>)NativeInterop.GetExport("b2ShapeCastCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ShapeCastCircle", ExactSpelling = true)]
    private static extern CastOutput b2ShapeCastCircle(in ShapeCastInput input, in Circle shape);
#endif
}
