using System.Runtime.InteropServices;

namespace Box2D;

partial struct Shape
{
#if NET5_0_OR_GREATER
    private static unsafe void b2DestroyShape(Shape shape, byte updateBodyMass) => b2DestroyShapeFunction.Pointer(shape, updateBodyMass);

    private static unsafe class b2DestroyShapeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, byte, void>)NativeInterop.GetExport("b2DestroyShape");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DestroyShape", ExactSpelling = true)]
    private static extern void b2DestroyShape(Shape shape, byte updateBodyMass);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Shape_IsValid(Shape shape) => b2Shape_IsValidFunction.Pointer(shape);

    private static unsafe class b2Shape_IsValidFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, byte>)NativeInterop.GetExport("b2Shape_IsValid");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_IsValid", ExactSpelling = true)]
    private static extern byte b2Shape_IsValid(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe ShapeType b2Shape_GetType(Shape shape) => b2Shape_GetTypeFunction.Pointer(shape);

    private static unsafe class b2Shape_GetTypeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, ShapeType> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, ShapeType>)NativeInterop.GetExport("b2Shape_GetType");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetType", ExactSpelling = true)]
    private static extern ShapeType b2Shape_GetType(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Body b2Shape_GetBody(Shape shape) => b2Shape_GetBodyFunction.Pointer(shape);

    private static unsafe class b2Shape_GetBodyFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, Body> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, Body>)NativeInterop.GetExport("b2Shape_GetBody");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetBody", ExactSpelling = true)]
    private static extern Body b2Shape_GetBody(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe WorldId b2Shape_GetWorld(Shape shape) => b2Shape_GetWorldFunction.Pointer(shape);

    private static unsafe class b2Shape_GetWorldFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, WorldId> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, WorldId>)NativeInterop.GetExport("b2Shape_GetWorld");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetWorld", ExactSpelling = true)]
    private static extern WorldId b2Shape_GetWorld(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Shape_IsSensor(Shape shape) => b2Shape_IsSensorFunction.Pointer(shape);

    private static unsafe class b2Shape_IsSensorFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, byte>)NativeInterop.GetExport("b2Shape_IsSensor");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_IsSensor", ExactSpelling = true)]
    private static extern byte b2Shape_IsSensor(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Shape_EnableSensorEvents(Shape shape, byte flag) => b2Shape_EnableSensorEventsFunction.Pointer(shape, flag);

    private static unsafe class b2Shape_EnableSensorEventsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, byte, void>)NativeInterop.GetExport("b2Shape_EnableSensorEvents");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_EnableSensorEvents", ExactSpelling = true)]
    private static extern void b2Shape_EnableSensorEvents(Shape shape, byte flag);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Shape_AreSensorEventsEnabled(Shape shape) => b2Shape_AreSensorEventsEnabledFunction.Pointer(shape);

    private static unsafe class b2Shape_AreSensorEventsEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, byte>)NativeInterop.GetExport("b2Shape_AreSensorEventsEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_AreSensorEventsEnabled", ExactSpelling = true)]
    private static extern byte b2Shape_AreSensorEventsEnabled(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Shape_SetUserData(Shape shape, nint userData) => b2Shape_SetUserDataFunction.Pointer(shape, userData);

    private static unsafe class b2Shape_SetUserDataFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, nint, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, nint, void>)NativeInterop.GetExport("b2Shape_SetUserData");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_SetUserData", ExactSpelling = true)]
    private static extern void b2Shape_SetUserData(Shape shape, nint userData);
#endif

#if NET5_0_OR_GREATER
    private static unsafe nint b2Shape_GetUserData(Shape shape) => b2Shape_GetUserDataFunction.Pointer(shape);

    private static unsafe class b2Shape_GetUserDataFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, nint> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, nint>)NativeInterop.GetExport("b2Shape_GetUserData");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetUserData", ExactSpelling = true)]
    private static extern nint b2Shape_GetUserData(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Shape_SetDensity(Shape shape, float density, byte updateBodyMass) => b2Shape_SetDensityFunction.Pointer(shape, density, updateBodyMass);

    private static unsafe class b2Shape_SetDensityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, float, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, float, byte, void>)NativeInterop.GetExport("b2Shape_SetDensity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_SetDensity", ExactSpelling = true)]
    private static extern void b2Shape_SetDensity(Shape shape, float density, byte updateBodyMass);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Shape_GetDensity(Shape shape) => b2Shape_GetDensityFunction.Pointer(shape);

    private static unsafe class b2Shape_GetDensityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, float> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, float>)NativeInterop.GetExport("b2Shape_GetDensity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetDensity", ExactSpelling = true)]
    private static extern float b2Shape_GetDensity(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Shape_SetFriction(Shape shape, float friction) => b2Shape_SetFrictionFunction.Pointer(shape, friction);

    private static unsafe class b2Shape_SetFrictionFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, float, void>)NativeInterop.GetExport("b2Shape_SetFriction");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_SetFriction", ExactSpelling = true)]
    private static extern void b2Shape_SetFriction(Shape shape, float friction);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Shape_GetFriction(Shape shape) => b2Shape_GetFrictionFunction.Pointer(shape);

    private static unsafe class b2Shape_GetFrictionFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, float> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, float>)NativeInterop.GetExport("b2Shape_GetFriction");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetFriction", ExactSpelling = true)]
    private static extern float b2Shape_GetFriction(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Shape_SetRestitution(Shape shape, float restitution) => b2Shape_SetRestitutionFunction.Pointer(shape, restitution);

    private static unsafe class b2Shape_SetRestitutionFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, float, void>)NativeInterop.GetExport("b2Shape_SetRestitution");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_SetRestitution", ExactSpelling = true)]
    private static extern void b2Shape_SetRestitution(Shape shape, float restitution);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Shape_GetRestitution(Shape shape) => b2Shape_GetRestitutionFunction.Pointer(shape);

    private static unsafe class b2Shape_GetRestitutionFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, float> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, float>)NativeInterop.GetExport("b2Shape_GetRestitution");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetRestitution", ExactSpelling = true)]
    private static extern float b2Shape_GetRestitution(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Shape_SetMaterial(Shape shape, int material) => b2Shape_SetMaterialFunction.Pointer(shape, material);

    private static unsafe class b2Shape_SetMaterialFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, int, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, int, void>)NativeInterop.GetExport("b2Shape_SetMaterial");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_SetMaterial", ExactSpelling = true)]
    private static extern void b2Shape_SetMaterial(Shape shape, int material);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2Shape_GetMaterial(Shape shape) => b2Shape_GetMaterialFunction.Pointer(shape);

    private static unsafe class b2Shape_GetMaterialFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, int> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, int>)NativeInterop.GetExport("b2Shape_GetMaterial");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetMaterial", ExactSpelling = true)]
    private static extern int b2Shape_GetMaterial(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Filter b2Shape_GetFilter(Shape shape) => b2Shape_GetFilterFunction.Pointer(shape);

    private static unsafe class b2Shape_GetFilterFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, Filter> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, Filter>)NativeInterop.GetExport("b2Shape_GetFilter");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetFilter", ExactSpelling = true)]
    private static extern Filter b2Shape_GetFilter(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Shape_SetFilter(Shape shape, Filter filter) => b2Shape_SetFilterFunction.Pointer(shape, filter);

    private static unsafe class b2Shape_SetFilterFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, Filter, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, Filter, void>)NativeInterop.GetExport("b2Shape_SetFilter");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_SetFilter", ExactSpelling = true)]
    private static extern void b2Shape_SetFilter(Shape shape, Filter filter);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Shape_EnableContactEvents(Shape shape, byte flag) => b2Shape_EnableContactEventsFunction.Pointer(shape, flag);

    private static unsafe class b2Shape_EnableContactEventsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, byte, void>)NativeInterop.GetExport("b2Shape_EnableContactEvents");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_EnableContactEvents", ExactSpelling = true)]
    private static extern void b2Shape_EnableContactEvents(Shape shape, byte flag);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Shape_AreContactEventsEnabled(Shape shape) => b2Shape_AreContactEventsEnabledFunction.Pointer(shape);

    private static unsafe class b2Shape_AreContactEventsEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, byte>)NativeInterop.GetExport("b2Shape_AreContactEventsEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_AreContactEventsEnabled", ExactSpelling = true)]
    private static extern byte b2Shape_AreContactEventsEnabled(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Shape_EnablePreSolveEvents(Shape shape, byte flag) => b2Shape_EnablePreSolveEventsFunction.Pointer(shape, flag);

    private static unsafe class b2Shape_EnablePreSolveEventsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, byte, void>)NativeInterop.GetExport("b2Shape_EnablePreSolveEvents");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_EnablePreSolveEvents", ExactSpelling = true)]
    private static extern void b2Shape_EnablePreSolveEvents(Shape shape, byte flag);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Shape_ArePreSolveEventsEnabled(Shape shape) => b2Shape_ArePreSolveEventsEnabledFunction.Pointer(shape);

    private static unsafe class b2Shape_ArePreSolveEventsEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, byte>)NativeInterop.GetExport("b2Shape_ArePreSolveEventsEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_ArePreSolveEventsEnabled", ExactSpelling = true)]
    private static extern byte b2Shape_ArePreSolveEventsEnabled(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Shape_EnableHitEvents(Shape shape, byte flag) => b2Shape_EnableHitEventsFunction.Pointer(shape, flag);

    private static unsafe class b2Shape_EnableHitEventsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, byte, void>)NativeInterop.GetExport("b2Shape_EnableHitEvents");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_EnableHitEvents", ExactSpelling = true)]
    private static extern void b2Shape_EnableHitEvents(Shape shape, byte flag);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Shape_AreHitEventsEnabled(Shape shape) => b2Shape_AreHitEventsEnabledFunction.Pointer(shape);

    private static unsafe class b2Shape_AreHitEventsEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, byte>)NativeInterop.GetExport("b2Shape_AreHitEventsEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_AreHitEventsEnabled", ExactSpelling = true)]
    private static extern byte b2Shape_AreHitEventsEnabled(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Shape_TestPoint(Shape shape, Vec2 point) => b2Shape_TestPointFunction.Pointer(shape, point);

    private static unsafe class b2Shape_TestPointFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, Vec2, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, Vec2, byte>)NativeInterop.GetExport("b2Shape_TestPoint");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_TestPoint", ExactSpelling = true)]
    private static extern byte b2Shape_TestPoint(Shape shape, Vec2 point);
#endif

#if NET5_0_OR_GREATER
    private static unsafe CastOutput b2Shape_RayCast(Shape shape, in RayCastInput input) => b2Shape_RayCastFunction.Pointer(shape, input);

    private static unsafe class b2Shape_RayCastFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, in RayCastInput, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, in RayCastInput, CastOutput>)NativeInterop.GetExport("b2Shape_RayCast");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_RayCast", ExactSpelling = true)]
    private static extern CastOutput b2Shape_RayCast(Shape shape, in RayCastInput input);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Circle b2Shape_GetCircle(Shape shape) => b2Shape_GetCircleFunction.Pointer(shape);

    private static unsafe class b2Shape_GetCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, Circle> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, Circle>)NativeInterop.GetExport("b2Shape_GetCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetCircle", ExactSpelling = true)]
    private static extern Circle b2Shape_GetCircle(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Segment b2Shape_GetSegment(Shape shape) => b2Shape_GetSegmentFunction.Pointer(shape);

    private static unsafe class b2Shape_GetSegmentFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, Segment> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, Segment>)NativeInterop.GetExport("b2Shape_GetSegment");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetSegment", ExactSpelling = true)]
    private static extern Segment b2Shape_GetSegment(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe ChainSegment b2Shape_GetChainSegment(Shape shape) => b2Shape_GetChainSegmentFunction.Pointer(shape);

    private static unsafe class b2Shape_GetChainSegmentFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, ChainSegment> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, ChainSegment>)NativeInterop.GetExport("b2Shape_GetChainSegment");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetChainSegment", ExactSpelling = true)]
    private static extern ChainSegment b2Shape_GetChainSegment(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Capsule b2Shape_GetCapsule(Shape shape) => b2Shape_GetCapsuleFunction.Pointer(shape);

    private static unsafe class b2Shape_GetCapsuleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, Capsule> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, Capsule>)NativeInterop.GetExport("b2Shape_GetCapsule");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetCapsule", ExactSpelling = true)]
    private static extern Capsule b2Shape_GetCapsule(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Polygon b2Shape_GetPolygon(Shape shape) => b2Shape_GetPolygonFunction.Pointer(shape);

    private static unsafe class b2Shape_GetPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, Polygon> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, Polygon>)NativeInterop.GetExport("b2Shape_GetPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetPolygon", ExactSpelling = true)]
    private static extern Polygon b2Shape_GetPolygon(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Shape_SetCircle(Shape shape, in Circle circle) => b2Shape_SetCircleFunction.Pointer(shape, circle);

    private static unsafe class b2Shape_SetCircleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, in Circle, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, in Circle, void>)NativeInterop.GetExport("b2Shape_SetCircle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_SetCircle", ExactSpelling = true)]
    private static extern void b2Shape_SetCircle(Shape shape, in Circle circle);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Shape_SetCapsule(Shape shape, in Capsule capsule) => b2Shape_SetCapsuleFunction.Pointer(shape, capsule);

    private static unsafe class b2Shape_SetCapsuleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, in Capsule, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, in Capsule, void>)NativeInterop.GetExport("b2Shape_SetCapsule");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_SetCapsule", ExactSpelling = true)]
    private static extern void b2Shape_SetCapsule(Shape shape, in Capsule capsule);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Shape_SetSegment(Shape shape, in Segment segment) => b2Shape_SetSegmentFunction.Pointer(shape, segment);

    private static unsafe class b2Shape_SetSegmentFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, in Segment, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, in Segment, void>)NativeInterop.GetExport("b2Shape_SetSegment");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_SetSegment", ExactSpelling = true)]
    private static extern void b2Shape_SetSegment(Shape shape, in Segment segment);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Shape_SetPolygon(Shape shape, in Polygon polygon) => b2Shape_SetPolygonFunction.Pointer(shape, polygon);

    private static unsafe class b2Shape_SetPolygonFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, in Polygon, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, in Polygon, void>)NativeInterop.GetExport("b2Shape_SetPolygon");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_SetPolygon", ExactSpelling = true)]
    private static extern void b2Shape_SetPolygon(Shape shape, in Polygon polygon);
#endif

#if NET5_0_OR_GREATER
    private static unsafe ChainShapeId b2Shape_GetParentChain(Shape shape) => b2Shape_GetParentChainFunction.Pointer(shape);

    private static unsafe class b2Shape_GetParentChainFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, ChainShapeId> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, ChainShapeId>)NativeInterop.GetExport("b2Shape_GetParentChain");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetParentChain", ExactSpelling = true)]
    private static extern ChainShapeId b2Shape_GetParentChain(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2Shape_GetContactCapacity(Shape shape) => b2Shape_GetContactCapacityFunction.Pointer(shape);

    private static unsafe class b2Shape_GetContactCapacityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, int> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, int>)NativeInterop.GetExport("b2Shape_GetContactCapacity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetContactCapacity", ExactSpelling = true)]
    private static extern int b2Shape_GetContactCapacity(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2Shape_GetContactData(Shape shape, ContactData* contactData, int capacity) => b2Shape_GetContactDataFunction.Pointer(shape, contactData, capacity);

    private static unsafe class b2Shape_GetContactDataFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, ContactData*, int, int> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, ContactData*, int, int>)NativeInterop.GetExport("b2Shape_GetContactData");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetContactData", ExactSpelling = true)]
    private static extern unsafe int b2Shape_GetContactData(Shape shape, ContactData* contactData, int capacity);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2Shape_GetSensorCapacity(Shape shape) => b2Shape_GetSensorCapacityFunction.Pointer(shape);

    private static unsafe class b2Shape_GetSensorCapacityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, int> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, int>)NativeInterop.GetExport("b2Shape_GetSensorCapacity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetSensorCapacity", ExactSpelling = true)]
    private static extern int b2Shape_GetSensorCapacity(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2Shape_GetSensorOverlaps(Shape shape, Shape* overlaps, int capacity) => b2Shape_GetSensorOverlapsFunction.Pointer(shape, overlaps, capacity);

    private static unsafe class b2Shape_GetSensorOverlapsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, Shape*, int, int> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, Shape*, int, int>)NativeInterop.GetExport("b2Shape_GetSensorOverlaps");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetSensorOverlaps", ExactSpelling = true)]
    private static extern unsafe int b2Shape_GetSensorOverlaps(Shape shape, Shape* overlaps, int capacity);
#endif

#if NET5_0_OR_GREATER
    private static unsafe AABB b2Shape_GetAABB(Shape shape) => b2Shape_GetAABBFunction.Pointer(shape);

    private static unsafe class b2Shape_GetAABBFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, AABB> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, AABB>)NativeInterop.GetExport("b2Shape_GetAABB");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetAABB", ExactSpelling = true)]
    private static extern AABB b2Shape_GetAABB(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe MassData b2Shape_GetMassData(Shape shape) => b2Shape_GetMassDataFunction.Pointer(shape);

    private static unsafe class b2Shape_GetMassDataFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, MassData> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, MassData>)NativeInterop.GetExport("b2Shape_GetMassData");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetMassData", ExactSpelling = true)]
    private static extern MassData b2Shape_GetMassData(Shape shape);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2Shape_GetClosestPoint(Shape shape, Vec2 target) => b2Shape_GetClosestPointFunction.Pointer(shape, target);

    private static unsafe class b2Shape_GetClosestPointFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, Vec2, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, Vec2, Vec2>)NativeInterop.GetExport("b2Shape_GetClosestPoint");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetClosestPoint", ExactSpelling = true)]
    private static extern Vec2 b2Shape_GetClosestPoint(Shape shape, Vec2 target);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Shape_SetSurfaceMaterial(Shape shape, SurfaceMaterial surfaceMaterial) => b2Shape_SetSurfaceMaterialFunction.Pointer(shape, surfaceMaterial);

    private static unsafe class b2Shape_SetSurfaceMaterialFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, SurfaceMaterial, void> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, SurfaceMaterial, void>)NativeInterop.GetExport("b2Shape_SetSurfaceMaterial");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_SetSurfaceMaterial", ExactSpelling = true)]
    private static extern void b2Shape_SetSurfaceMaterial(Shape shape, SurfaceMaterial surfaceMaterial);
#endif

#if NET5_0_OR_GREATER
    private static unsafe SurfaceMaterial b2Shape_GetSurfaceMaterial(Shape shape) => b2Shape_GetSurfaceMaterialFunction.Pointer(shape);

    private static unsafe class b2Shape_GetSurfaceMaterialFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Shape, SurfaceMaterial> Pointer =
            (delegate* unmanaged[Cdecl]<Shape, SurfaceMaterial>)NativeInterop.GetExport("b2Shape_GetSurfaceMaterial");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Shape_GetSurfaceMaterial", ExactSpelling = true)]
    private static extern SurfaceMaterial b2Shape_GetSurfaceMaterial(Shape shape);
#endif
}
