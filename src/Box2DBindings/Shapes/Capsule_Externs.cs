using System.Runtime.InteropServices;

namespace Box2D;

partial struct Capsule
{
#if NET5_0_OR_GREATER
    private static unsafe MassData ComputeCapsuleMass(in Capsule shape, float density) => b2ComputeCapsuleMassFunction.Pointer(shape, density);

    private static unsafe class b2ComputeCapsuleMassFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Capsule, float, MassData> Pointer =
            (delegate* unmanaged[Cdecl]<in Capsule, float, MassData>)NativeInterop.GetExport("b2ComputeCapsuleMass");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputeCapsuleMass", ExactSpelling = true)]
    private static extern MassData ComputeCapsuleMass(in Capsule shape, float density);
#endif

#if NET5_0_OR_GREATER
    private static unsafe AABB ComputeCapsuleAABB(in Capsule shape, Transform transform) => b2ComputeCapsuleAABBFunction.Pointer(shape, transform);

    private static unsafe class b2ComputeCapsuleAABBFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Capsule, Transform, AABB> Pointer =
            (delegate* unmanaged[Cdecl]<in Capsule, Transform, AABB>)NativeInterop.GetExport("b2ComputeCapsuleAABB");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputeCapsuleAABB", ExactSpelling = true)]
    private static extern AABB ComputeCapsuleAABB(in Capsule shape, Transform transform);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte PointInCapsule(Vec2 point, in Capsule shape) => b2PointInCapsuleFunction.Pointer(point, shape);

    private static unsafe class b2PointInCapsuleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Vec2, in Capsule, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Vec2, in Capsule, byte>)NativeInterop.GetExport("b2PointInCapsule");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PointInCapsule", ExactSpelling = true)]
    private static extern byte PointInCapsule(Vec2 point, in Capsule shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput RayCastCapsule(in RayCastInput input, in Capsule shape) => b2RayCastCapsuleFunction.Pointer(input, shape);

    private static unsafe class b2RayCastCapsuleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in RayCastInput, in Capsule, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in RayCastInput, in Capsule, CastOutput>)NativeInterop.GetExport("b2RayCastCapsule");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RayCastCapsule", ExactSpelling = true)]
    private static extern CastOutput RayCastCapsule(in RayCastInput input, in Capsule shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput ShapeCastCapsule(in ShapeCastInput input, in Capsule shape) => b2ShapeCastCapsuleFunction.Pointer(input, shape);

    private static unsafe class b2ShapeCastCapsuleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in ShapeCastInput, in Capsule, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in ShapeCastInput, in Capsule, CastOutput>)NativeInterop.GetExport("b2ShapeCastCapsule");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ShapeCastCapsule", ExactSpelling = true)]
    private static extern CastOutput ShapeCastCapsule(in ShapeCastInput input, in Capsule shape);
#endif
}
