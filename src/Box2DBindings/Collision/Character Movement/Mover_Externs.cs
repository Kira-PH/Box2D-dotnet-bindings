using System.Runtime.InteropServices;

namespace Box2D.Character_Movement;

static partial class Mover
{
#if NET5_0_OR_GREATER
    private static unsafe PlaneSolverResult b2SolvePlanes(Vec2 position, CollisionPlane* planes, int count) => b2SolvePlanesFunction.Pointer(position, planes, count);

    private static unsafe class b2SolvePlanesFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Vec2, CollisionPlane*, int, PlaneSolverResult> Pointer =
            (delegate* unmanaged[Cdecl]<Vec2, CollisionPlane*, int, PlaneSolverResult>)NativeInterop.GetExport("b2SolvePlanes");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2SolvePlanes", ExactSpelling = true)]
    private static extern unsafe PlaneSolverResult b2SolvePlanes(Vec2 position, CollisionPlane* planes, int count);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2ClipVector(Vec2 vector, CollisionPlane* planes, int count) => b2ClipVectorFunction.Pointer(vector, planes, count);

    private static unsafe class b2ClipVectorFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Vec2, CollisionPlane*, int, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<Vec2, CollisionPlane*, int, Vec2>)NativeInterop.GetExport("b2ClipVector");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ClipVector", ExactSpelling = true)]
    private static extern unsafe Vec2 b2ClipVector(Vec2 vector, CollisionPlane* planes, int count);
#endif

}
