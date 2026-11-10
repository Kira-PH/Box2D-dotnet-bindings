using System.Runtime.InteropServices;

namespace Box2D;

partial class ChainShape
{
#if NET5_0_OR_GREATER
    private static unsafe void b2DestroyChain(ChainShapeId chainId) => b2DestroyChainFunction.Pointer(chainId);

    private static unsafe class b2DestroyChainFunction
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

    private static unsafe class b2Chain_GetWorldFunction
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

    private static unsafe class b2Chain_GetSegmentCountFunction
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

    private static unsafe class b2Chain_GetSegmentsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, Shape*, int, int> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, Shape*, int, int>)NativeInterop.GetExport("b2Chain_GetSegments");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Chain_GetSegments", ExactSpelling = true)]
    private static extern unsafe int b2Chain_GetSegments(ChainShapeId chainId, [In] Shape* segmentArray, int capacity);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Chain_SetFriction(ChainShapeId chainId, float friction) => b2Chain_SetFrictionFunction.Pointer(chainId, friction);

    private static unsafe class b2Chain_SetFrictionFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, float, void>)NativeInterop.GetExport("b2Chain_SetFriction");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Chain_SetFriction", ExactSpelling = true)]
    private static extern void b2Chain_SetFriction(ChainShapeId chainId, float friction);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Chain_GetFriction(ChainShapeId chainId) => b2Chain_GetFrictionFunction.Pointer(chainId);

    private static unsafe class b2Chain_GetFrictionFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, float> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, float>)NativeInterop.GetExport("b2Chain_GetFriction");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Chain_GetFriction", ExactSpelling = true)]
    private static extern float b2Chain_GetFriction(ChainShapeId chainId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Chain_SetRestitution(ChainShapeId chainId, float restitution) => b2Chain_SetRestitutionFunction.Pointer(chainId, restitution);

    private static unsafe class b2Chain_SetRestitutionFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, float, void>)NativeInterop.GetExport("b2Chain_SetRestitution");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Chain_SetRestitution", ExactSpelling = true)]
    private static extern void b2Chain_SetRestitution(ChainShapeId chainId, float restitution);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Chain_GetRestitution(ChainShapeId chainId) => b2Chain_GetRestitutionFunction.Pointer(chainId);

    private static unsafe class b2Chain_GetRestitutionFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, float> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, float>)NativeInterop.GetExport("b2Chain_GetRestitution");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Chain_GetRestitution", ExactSpelling = true)]
    private static extern float b2Chain_GetRestitution(ChainShapeId chainId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Chain_SetMaterial(ChainShapeId chainId, int material) => b2Chain_SetMaterialFunction.Pointer(chainId, material);

    private static unsafe class b2Chain_SetMaterialFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, int, void> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, int, void>)NativeInterop.GetExport("b2Chain_SetMaterial");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Chain_SetMaterial", ExactSpelling = true)]
    private static extern void b2Chain_SetMaterial(ChainShapeId chainId, int material);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2Chain_GetMaterial(ChainShapeId chainId) => b2Chain_GetMaterialFunction.Pointer(chainId);

    private static unsafe class b2Chain_GetMaterialFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, int> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, int>)NativeInterop.GetExport("b2Chain_GetMaterial");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Chain_GetMaterial", ExactSpelling = true)]
    private static extern int b2Chain_GetMaterial(ChainShapeId chainId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Chain_IsValid(ChainShapeId chainId) => b2Chain_IsValidFunction.Pointer(chainId);

    private static unsafe class b2Chain_IsValidFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainShapeId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<ChainShapeId, byte>)NativeInterop.GetExport("b2Chain_IsValid");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Chain_IsValid", ExactSpelling = true)]
    private static extern byte b2Chain_IsValid(ChainShapeId chainId);
#endif
}
