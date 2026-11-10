using System.Runtime.InteropServices;

namespace Box2D;

partial struct Polygon
{
#if NET5_0_OR_GREATER
    private static unsafe Polygon MakePolygon_(in Hull hull, float radius) => b2MakePolygonFunction.Pointer(hull, radius);

    private static unsafe class b2MakePolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Hull, float, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<in Hull, float, Polygon>)NativeInterop.GetExport("b2MakePolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakePolygon", ExactSpelling = true)]
    private static extern Polygon MakePolygon_(in Hull hull, float radius);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon MakeOffsetPolygon_(in Hull hull, Vec2 position, Rotation rotation) => b2MakeOffsetPolygonFunction.Pointer(hull, position, rotation);

    private static unsafe class b2MakeOffsetPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Hull, Vec2, Rotation, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<in Hull, Vec2, Rotation, Polygon>)NativeInterop.GetExport("b2MakeOffsetPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakeOffsetPolygon", ExactSpelling = true)]
    private static extern Polygon MakeOffsetPolygon_(in Hull hull, Vec2 position, Rotation rotation);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon MakeOffsetRoundedPolygon_(in Hull hull, Vec2 position, Rotation rotation, float radius) => b2MakeOffsetRoundedPolygonFunction.Pointer(hull, position, rotation, radius);

    private static unsafe class b2MakeOffsetRoundedPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Hull, Vec2, Rotation, float, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<in Hull, Vec2, Rotation, float, Polygon>)NativeInterop.GetExport("b2MakeOffsetRoundedPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakeOffsetRoundedPolygon", ExactSpelling = true)]
    private static extern Polygon MakeOffsetRoundedPolygon_(in Hull hull, Vec2 position, Rotation rotation, float radius);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon MakeSquare_(float halfWidth) => b2MakeSquareFunction.Pointer(halfWidth);

    private static unsafe class b2MakeSquareFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<float, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<float, Polygon>)NativeInterop.GetExport("b2MakeSquare");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakeSquare", ExactSpelling = true)]
    private static extern Polygon MakeSquare_(float halfWidth);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon MakeBox_(float halfWidth, float halfHeight) => b2MakeBoxFunction.Pointer(halfWidth, halfHeight);

    private static unsafe class b2MakeBoxFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<float, float, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<float, float, Polygon>)NativeInterop.GetExport("b2MakeBox");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakeBox", ExactSpelling = true)]
    private static extern Polygon MakeBox_(float halfWidth, float halfHeight);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon MakeRoundedBox_(float halfWidth, float halfHeight, float radius) => b2MakeRoundedBoxFunction.Pointer(halfWidth, halfHeight, radius);

    private static unsafe class b2MakeRoundedBoxFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<float, float, float, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<float, float, float, Polygon>)NativeInterop.GetExport("b2MakeRoundedBox");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakeRoundedBox", ExactSpelling = true)]
    private static extern Polygon MakeRoundedBox_(float halfWidth, float halfHeight, float radius);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon MakeOffsetBox_(float halfWidth, float halfHeight, Vec2 center, Rotation rotation) => b2MakeOffsetBoxFunction.Pointer(halfWidth, halfHeight, center, rotation);

    private static unsafe class b2MakeOffsetBoxFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<float, float, Vec2, Rotation, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<float, float, Vec2, Rotation, Polygon>)NativeInterop.GetExport("b2MakeOffsetBox");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakeOffsetBox", ExactSpelling = true)]
    private static extern Polygon MakeOffsetBox_(float halfWidth, float halfHeight, Vec2 center, Rotation rotation);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon MakeOffsetRoundedBox_(float halfWidth, float halfHeight, Vec2 center, Rotation rotation, float radius) => b2MakeOffsetRoundedBoxFunction.Pointer(halfWidth, halfHeight, center, rotation, radius);

    private static unsafe class b2MakeOffsetRoundedBoxFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<float, float, Vec2, Rotation, float, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<float, float, Vec2, Rotation, float, Polygon>)NativeInterop.GetExport("b2MakeOffsetRoundedBox");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakeOffsetRoundedBox", ExactSpelling = true)]
    private static extern Polygon MakeOffsetRoundedBox_(float halfWidth, float halfHeight, Vec2 center, Rotation rotation, float radius);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon TransformPolygon_(Transform transform, in Polygon polygon) => b2TransformPolygonFunction.Pointer(transform, polygon);

    private static unsafe class b2TransformPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Transform, in Polygon, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<Transform, in Polygon, Polygon>)NativeInterop.GetExport("b2TransformPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2TransformPolygon", ExactSpelling = true)]
    private static extern Polygon TransformPolygon_(Transform transform, in Polygon polygon);
#endif

#if NET5_0_OR_GREATER
    private static unsafe MassData ComputePolygonMass_(in Polygon shape, float density) => b2ComputePolygonMassFunction.Pointer(shape, density);

    private static unsafe class b2ComputePolygonMassFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Polygon, float, MassData> Pointer =
            (delegate* unmanaged[Cdecl]<in Polygon, float, MassData>)NativeInterop.GetExport("b2ComputePolygonMass");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputePolygonMass", ExactSpelling = true)]
    private static extern MassData ComputePolygonMass_(in Polygon shape, float density);
#endif

#if NET5_0_OR_GREATER
    private static unsafe AABB ComputePolygonAABB_(in Polygon shape, Transform transform) => b2ComputePolygonAABBFunction.Pointer(shape, transform);

    private static unsafe class b2ComputePolygonAABBFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Polygon, Transform, AABB> Pointer =
            (delegate* unmanaged[Cdecl]<in Polygon, Transform, AABB>)NativeInterop.GetExport("b2ComputePolygonAABB");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputePolygonAABB", ExactSpelling = true)]
    private static extern AABB ComputePolygonAABB_(in Polygon shape, Transform transform);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte PointInPolygon_(Vec2 point, in Polygon shape) => b2PointInPolygonFunction.Pointer(point, shape);

    private static unsafe class b2PointInPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Vec2, in Polygon, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Vec2, in Polygon, byte>)NativeInterop.GetExport("b2PointInPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PointInPolygon", ExactSpelling = true)]
    private static extern byte PointInPolygon_(Vec2 point, in Polygon shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput RayCastPolygon_(in RayCastInput input, in Polygon shape) => b2RayCastPolygonFunction.Pointer(input, shape);

    private static unsafe class b2RayCastPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in RayCastInput, in Polygon, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in RayCastInput, in Polygon, CastOutput>)NativeInterop.GetExport("b2RayCastPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RayCastPolygon", ExactSpelling = true)]
    private static extern CastOutput RayCastPolygon_(in RayCastInput input, in Polygon shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput ShapeCastPolygon_(in ShapeCastInput input, in Polygon shape) => b2ShapeCastPolygonFunction.Pointer(input, shape);

    private static unsafe class b2ShapeCastPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in ShapeCastInput, in Polygon, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in ShapeCastInput, in Polygon, CastOutput>)NativeInterop.GetExport("b2ShapeCastPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ShapeCastPolygon", ExactSpelling = true)]
    private static extern CastOutput ShapeCastPolygon_(in ShapeCastInput input, in Polygon shape);
#endif
}
