using System.Runtime.InteropServices;

namespace Box2D;

partial class World
{
#if NET5_0_OR_GREATER
    private static unsafe RayResult b2World_CastRayClosest(WorldId worldId, Pos2 origin, Vec2 translation, QueryFilter filter) => b2World_CastRayClosestFunction.Pointer(worldId, origin, translation, filter);

    private static class b2World_CastRayClosestFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, Pos2, Vec2, QueryFilter, RayResult> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, Pos2, Vec2, QueryFilter, RayResult>)NativeInterop.GetExport("b2World_CastRayClosest");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_CastRayClosest", ExactSpelling = true)]
    private static extern RayResult b2World_CastRayClosest(WorldId worldId, Pos2 origin, Vec2 translation, QueryFilter filter);
#endif

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_CastRay", ExactSpelling = true)]
    private static extern TreeStats b2World_CastRay(WorldId worldId, Pos2 origin, Vec2 translation, QueryFilter filter, CastResultNintCallback fcn, nint context);

    private static TreeStats b2World_CastShape(WorldId worldId, in ShapeProxy proxy, Vec2 translation, QueryFilter filter, CastResultNintCallback callback, nint context) => b2World_CastShape(worldId, Pos2.Zero, proxy, translation, filter, callback, context);

    private static float b2World_CastMover(WorldId worldId, in Capsule mover, Vec2 translation, QueryFilter filter) => b2World_CastMover(worldId, Pos2.Zero, mover, translation, filter);

    private static void b2World_CollideMover(WorldId worldId, in Capsule mover, QueryFilter filter, PlaneResultNintCallback callback, nint context) => b2World_CollideMover(worldId, Pos2.Zero, mover, filter, callback, context);

    private static TreeStats b2World_OverlapAABB(WorldId worldId, AABB aabb, QueryFilter filter, OverlapResultNintCallback callback, nint context) => b2World_OverlapAABB(worldId, Pos2.Zero, aabb, filter, callback, context);

    private static TreeStats b2World_OverlapShape(WorldId worldId, in ShapeProxy proxy, QueryFilter filter, OverlapResultNintCallback callback, nint context) => b2World_OverlapShape(worldId, Pos2.Zero, proxy, filter, callback, context);


    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_CastShape", ExactSpelling = true)]
    private static extern TreeStats b2World_CastShape(WorldId worldId, Pos2 origin, in ShapeProxy proxy, Vec2 translation, QueryFilter filter, CastResultNintCallback callback, nint context);

#if NET5_0_OR_GREATER
    private static unsafe float b2World_CastMover(WorldId worldId, Pos2 origin, in Capsule mover, Vec2 translation, QueryFilter filter) => b2World_CastMoverFunction.Pointer(worldId, origin, mover, translation, filter);

    private static class b2World_CastMoverFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, Pos2, in Capsule, Vec2, QueryFilter, float> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, Pos2, in Capsule, Vec2, QueryFilter, float>)NativeInterop.GetExport("b2World_CastMover");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_CastMover", ExactSpelling = true)]
    private static extern float b2World_CastMover(WorldId worldId, Pos2 origin, in Capsule mover, Vec2 translation, QueryFilter filter);
#endif

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_CollideMover", ExactSpelling = true)]
    private static extern void b2World_CollideMover(WorldId worldId, Pos2 origin, in Capsule mover, QueryFilter filter, PlaneResultNintCallback callback, nint context);

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_OverlapAABB", ExactSpelling = true)]
    private static extern TreeStats b2World_OverlapAABB(WorldId worldId, Pos2 origin, AABB aabb, QueryFilter filter, OverlapResultNintCallback callback, nint context);

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_OverlapShape", ExactSpelling = true)]
    private static extern TreeStats b2World_OverlapShape(WorldId worldId, Pos2 origin, in ShapeProxy proxy, QueryFilter filter, OverlapResultNintCallback callback, nint context);
}
