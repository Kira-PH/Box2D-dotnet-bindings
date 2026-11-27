using System.Runtime.InteropServices;
namespace Box2D;

partial struct Capsule
{
#if NET5_0_OR_GREATER
    private static unsafe MassData b2ComputeCapsuleMass(in Capsule shape, float density) => b2ComputeCapsuleMassFunction.Pointer(shape, density);

    private static class b2ComputeCapsuleMassFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Capsule, float, MassData> Pointer =
            (delegate* unmanaged[Cdecl]<in Capsule, float, MassData>)NativeInterop.GetExport("b2ComputeCapsuleMass");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputeCapsuleMass", ExactSpelling = true)]
    private static extern MassData b2ComputeCapsuleMass(in Capsule shape, float density);
#endif

#if NET5_0_OR_GREATER
    private static unsafe AABB b2ComputeCapsuleBounds(in Capsule shape, Transform transform) => b2ComputeCapsuleBoundsFunction.Pointer(shape, transform);

    private static class b2ComputeCapsuleBoundsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Capsule, Transform, AABB> Pointer =
            (delegate* unmanaged[Cdecl]<in Capsule, Transform, AABB>)NativeInterop.GetExport("b2ComputeCapsuleBounds");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputeCapsuleBounds", ExactSpelling = true)]
    private static extern AABB b2ComputeCapsuleBounds(in Capsule shape, Transform transform);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2PointInCapsule(in Capsule shape, Vec2 point) => b2PointInCapsuleFunction.Pointer(shape, point);

    private static class b2PointInCapsuleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Capsule, Vec2, byte> Pointer =
            (delegate* unmanaged[Cdecl]<in Capsule, Vec2, byte>)NativeInterop.GetExport("b2PointInCapsule");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PointInCapsule", ExactSpelling = true)]
    private static extern byte b2PointInCapsule(in Capsule shape, Vec2 point);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput b2CastRayCapsule(in Capsule shape, in RayCastInput input) => b2CastRayCapsuleFunction.Pointer(shape, input);

    private static class b2CastRayCapsuleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Capsule, in RayCastInput, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in Capsule, in RayCastInput, CastOutput>)NativeInterop.GetExport("b2CastRayCapsule");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CastRayCapsule", ExactSpelling = true)]
    private static extern CastOutput b2CastRayCapsule(in Capsule shape, in RayCastInput input);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput b2CastShapeCapsule(in Capsule shape, in ShapeCastInput input) => b2CastShapeCapsuleFunction.Pointer(shape, input);

    private static class b2CastShapeCapsuleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Capsule, in ShapeCastInput, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in Capsule, in ShapeCastInput, CastOutput>)NativeInterop.GetExport("b2CastShapeCapsule");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CastShapeCapsule", ExactSpelling = true)]
    private static extern CastOutput b2CastShapeCapsule(in Capsule shape, in ShapeCastInput input);
#endif
}
