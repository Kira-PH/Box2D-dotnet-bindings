using System.Runtime.InteropServices;
namespace Box2D;

partial struct Polygon
{
#if NET5_0_OR_GREATER
    private static unsafe Polygon b2MakePolygon(in Hull hull, float radius) => b2MakePolygonFunction.Pointer(hull, radius);

    private static class b2MakePolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Hull, float, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<in Hull, float, Polygon>)NativeInterop.GetExport("b2MakePolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakePolygon", ExactSpelling = true)]
    private static extern Polygon b2MakePolygon(in Hull hull, float radius);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon b2MakeOffsetPolygon(in Hull hull, Vec2 position, Rotation rotation) => b2MakeOffsetPolygonFunction.Pointer(hull, position, rotation);

    private static class b2MakeOffsetPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Hull, Vec2, Rotation, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<in Hull, Vec2, Rotation, Polygon>)NativeInterop.GetExport("b2MakeOffsetPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakeOffsetPolygon", ExactSpelling = true)]
    private static extern Polygon b2MakeOffsetPolygon(in Hull hull, Vec2 position, Rotation rotation);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon b2MakeOffsetRoundedPolygon(in Hull hull, Vec2 position, Rotation rotation, float radius) => b2MakeOffsetRoundedPolygonFunction.Pointer(hull, position, rotation, radius);

    private static class b2MakeOffsetRoundedPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Hull, Vec2, Rotation, float, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<in Hull, Vec2, Rotation, float, Polygon>)NativeInterop.GetExport("b2MakeOffsetRoundedPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakeOffsetRoundedPolygon", ExactSpelling = true)]
    private static extern Polygon b2MakeOffsetRoundedPolygon(in Hull hull, Vec2 position, Rotation rotation, float radius);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon b2MakeSquare(float halfWidth) => b2MakeSquareFunction.Pointer(halfWidth);

    private static class b2MakeSquareFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<float, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<float, Polygon>)NativeInterop.GetExport("b2MakeSquare");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakeSquare", ExactSpelling = true)]
    private static extern Polygon b2MakeSquare(float halfWidth);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon b2MakeBox(float halfWidth, float halfHeight) => b2MakeBoxFunction.Pointer(halfWidth, halfHeight);

    private static class b2MakeBoxFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<float, float, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<float, float, Polygon>)NativeInterop.GetExport("b2MakeBox");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakeBox", ExactSpelling = true)]
    private static extern Polygon b2MakeBox(float halfWidth, float halfHeight);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon b2MakeRoundedBox(float halfWidth, float halfHeight, float radius) => b2MakeRoundedBoxFunction.Pointer(halfWidth, halfHeight, radius);

    private static class b2MakeRoundedBoxFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<float, float, float, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<float, float, float, Polygon>)NativeInterop.GetExport("b2MakeRoundedBox");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakeRoundedBox", ExactSpelling = true)]
    private static extern Polygon b2MakeRoundedBox(float halfWidth, float halfHeight, float radius);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon b2MakeOffsetBox(float halfWidth, float halfHeight, Vec2 center, Rotation rotation) => b2MakeOffsetBoxFunction.Pointer(halfWidth, halfHeight, center, rotation);

    private static class b2MakeOffsetBoxFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<float, float, Vec2, Rotation, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<float, float, Vec2, Rotation, Polygon>)NativeInterop.GetExport("b2MakeOffsetBox");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakeOffsetBox", ExactSpelling = true)]
    private static extern Polygon b2MakeOffsetBox(float halfWidth, float halfHeight, Vec2 center, Rotation rotation);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon b2MakeOffsetRoundedBox(float halfWidth, float halfHeight, Vec2 center, Rotation rotation, float radius) => b2MakeOffsetRoundedBoxFunction.Pointer(halfWidth, halfHeight, center, rotation, radius);

    private static class b2MakeOffsetRoundedBoxFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<float, float, Vec2, Rotation, float, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<float, float, Vec2, Rotation, float, Polygon>)NativeInterop.GetExport("b2MakeOffsetRoundedBox");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakeOffsetRoundedBox", ExactSpelling = true)]
    private static extern Polygon b2MakeOffsetRoundedBox(float halfWidth, float halfHeight, Vec2 center, Rotation rotation, float radius);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon b2TransformPolygon(Transform transform, in Polygon polygon) => b2TransformPolygonFunction.Pointer(transform, polygon);

    private static class b2TransformPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Transform, in Polygon, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<Transform, in Polygon, Polygon>)NativeInterop.GetExport("b2TransformPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2TransformPolygon", ExactSpelling = true)]
    private static extern Polygon b2TransformPolygon(Transform transform, in Polygon polygon);
#endif

#if NET5_0_OR_GREATER
    private static unsafe MassData b2ComputePolygonMass(in Polygon shape, float density) => b2ComputePolygonMassFunction.Pointer(shape, density);

    private static class b2ComputePolygonMassFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Polygon, float, MassData> Pointer =
            (delegate* unmanaged[Cdecl]<in Polygon, float, MassData>)NativeInterop.GetExport("b2ComputePolygonMass");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputePolygonMass", ExactSpelling = true)]
    private static extern MassData b2ComputePolygonMass(in Polygon shape, float density);
#endif

#if NET5_0_OR_GREATER
    private static unsafe AABB b2ComputePolygonBounds(in Polygon shape, Transform transform) => b2ComputePolygonBoundsFunction.Pointer(shape, transform);

    private static class b2ComputePolygonBoundsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Polygon, Transform, AABB> Pointer =
            (delegate* unmanaged[Cdecl]<in Polygon, Transform, AABB>)NativeInterop.GetExport("b2ComputePolygonBounds");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputePolygonBounds", ExactSpelling = true)]
    private static extern AABB b2ComputePolygonBounds(in Polygon shape, Transform transform);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2PointInPolygon(in Polygon shape, Vec2 point) => b2PointInPolygonFunction.Pointer(shape, point);

    private static class b2PointInPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Polygon, Vec2, byte> Pointer =
            (delegate* unmanaged[Cdecl]<in Polygon, Vec2, byte>)NativeInterop.GetExport("b2PointInPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PointInPolygon", ExactSpelling = true)]
    private static extern byte b2PointInPolygon(in Polygon shape, Vec2 point);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput b2CastRayPolygon(in Polygon shape, in RayCastInput input) => b2CastRayPolygonFunction.Pointer(shape, input);

    private static class b2CastRayPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Polygon, in RayCastInput, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in Polygon, in RayCastInput, CastOutput>)NativeInterop.GetExport("b2CastRayPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CastRayPolygon", ExactSpelling = true)]
    private static extern CastOutput b2CastRayPolygon(in Polygon shape, in RayCastInput input);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput b2CastShapePolygon(in Polygon shape, in ShapeCastInput input) => b2CastShapePolygonFunction.Pointer(shape, input);

    private static class b2CastShapePolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Polygon, in ShapeCastInput, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in Polygon, in ShapeCastInput, CastOutput>)NativeInterop.GetExport("b2CastShapePolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CastShapePolygon", ExactSpelling = true)]
    private static extern CastOutput b2CastShapePolygon(in Polygon shape, in ShapeCastInput input);
#endif
}
