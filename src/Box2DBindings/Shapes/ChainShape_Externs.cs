using System.Runtime.InteropServices;

namespace Box2D;

partial class ChainShape
{
#if NET5_0_OR_GREATER
    private static unsafe void b2DestroyChain(ChainShapeId chainId) => b2DestroyChainFunction.Pointer(chainId);

    private static class b2DestroyChainFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, void> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, void>)NativeInterop.GetExport("b2DestroyChain");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DestroyChain", ExactSpelling = true)]
    private static extern void b2DestroyChain(ChainShapeId chainId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe WorldId b2Chain_GetWorld(ChainShapeId chainId) => b2Chain_GetWorldFunction.Pointer(chainId);

    private static class b2Chain_GetWorldFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, WorldId> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, WorldId>)NativeInterop.GetExport("b2Chain_GetWorld");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Chain_GetWorld", ExactSpelling = true)]
    private static extern WorldId b2Chain_GetWorld(ChainShapeId chainId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2Chain_GetSegmentCount(ChainShapeId chainId) => b2Chain_GetSegmentCountFunction.Pointer(chainId);

    private static class b2Chain_GetSegmentCountFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, int> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, int>)NativeInterop.GetExport("b2Chain_GetSegmentCount");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Chain_GetSegmentCount", ExactSpelling = true)]
    private static extern int b2Chain_GetSegmentCount(ChainShapeId chainId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2Chain_GetSegments(ChainShapeId chainId, [In] Shape* segmentArray, int capacity) => b2Chain_GetSegmentsFunction.Pointer(chainId, segmentArray, capacity);

    private static class b2Chain_GetSegmentsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, Shape*, int, int> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, Shape*, int, int>)NativeInterop.GetExport("b2Chain_GetSegments");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Chain_GetSegments", ExactSpelling = true)]
    private static extern int b2Chain_GetSegments(ChainShapeId chainId, [In] Shape* segmentArray, int capacity);
#endif

    private static void b2Chain_SetFriction(ChainShapeId chain, float value)
    {
        int count = b2Chain_GetSegmentCount(chain);
        for (int i = 0; i < count; ++i)
        {
            var material = b2Chain_GetSurfaceMaterial(chain, i); material.Friction = value;
            b2Chain_SetSurfaceMaterial(chain, material, i);
        }
    }

    private static float b2Chain_GetFriction(ChainShapeId chain) => b2Chain_GetSurfaceMaterial(chain, 0).Friction;

    private static void b2Chain_SetRestitution(ChainShapeId chain, float value)
    {
        int count = b2Chain_GetSegmentCount(chain);
        for (int i = 0; i < count; ++i)
        {
            var material = b2Chain_GetSurfaceMaterial(chain, i); material.Restitution = value;
            b2Chain_SetSurfaceMaterial(chain, material, i);
        }
    }

    private static float b2Chain_GetRestitution(ChainShapeId chain) => b2Chain_GetSurfaceMaterial(chain, 0).Restitution;

    private static void b2Chain_SetMaterial(ChainShapeId chain, int value)
    {
        int count = b2Chain_GetSegmentCount(chain);
        for (int i = 0; i < count; ++i)
        {
            var material = b2Chain_GetSurfaceMaterial(chain, i); material.UserMaterialId = value;
            b2Chain_SetSurfaceMaterial(chain, material, i);
        }
    }

    private static int b2Chain_GetMaterial(ChainShapeId chain) => b2Chain_GetSurfaceMaterial(chain, 0).UserMaterialId;

#if NET5_0_OR_GREATER
    private static unsafe byte b2Chain_IsValid(ChainShapeId chainId) => b2Chain_IsValidFunction.Pointer(chainId);

    private static class b2Chain_IsValidFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, byte>)NativeInterop.GetExport("b2Chain_IsValid");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Chain_IsValid", ExactSpelling = true)]
    private static extern byte b2Chain_IsValid(ChainShapeId chainId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe SurfaceMaterial b2Chain_GetSurfaceMaterial(ChainShapeId chain, int segmentIndex) => b2Chain_GetSurfaceMaterialFunction.Pointer(chain, segmentIndex);

    private static class b2Chain_GetSurfaceMaterialFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, int, SurfaceMaterial> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, int, SurfaceMaterial>)NativeInterop.GetExport("b2Chain_GetSurfaceMaterial");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Chain_GetSurfaceMaterial", ExactSpelling = true)]
    private static extern SurfaceMaterial b2Chain_GetSurfaceMaterial(ChainShapeId chain, int segmentIndex);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Chain_SetSurfaceMaterial(ChainShapeId chain, in SurfaceMaterial material, int segmentIndex) => b2Chain_SetSurfaceMaterialFunction.Pointer(chain, material, segmentIndex);

    private static class b2Chain_SetSurfaceMaterialFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, in SurfaceMaterial, int, void> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, in SurfaceMaterial, int, void>)NativeInterop.GetExport("b2Chain_SetSurfaceMaterial");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Chain_SetSurfaceMaterial", ExactSpelling = true)]
    private static extern void b2Chain_SetSurfaceMaterial(ChainShapeId chain, in SurfaceMaterial material, int segmentIndex);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Chain_SetAllSurfaceMaterials(ChainShapeId chain, in SurfaceMaterial material) => b2Chain_SetAllSurfaceMaterialsFunction.Pointer(chain, material);

    private static class b2Chain_SetAllSurfaceMaterialsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, in SurfaceMaterial, void> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, in SurfaceMaterial, void>)NativeInterop.GetExport("b2Chain_SetAllSurfaceMaterials");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Chain_SetAllSurfaceMaterials", ExactSpelling = true)]
    private static extern void b2Chain_SetAllSurfaceMaterials(ChainShapeId chain, in SurfaceMaterial material);
#endif
}
