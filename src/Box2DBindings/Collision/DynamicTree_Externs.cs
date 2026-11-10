using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Box2D;

unsafe partial struct DynamicTree
{
    /// <summary>
    /// Constructing the tree initializes the node pool.
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe DynamicTree Create() => b2DynamicTree_CreateFunction.Pointer();

    private static unsafe class b2DynamicTree_CreateFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<DynamicTree> Pointer =
            (delegate* unmanaged[Cdecl]<DynamicTree>)NativeInterop.GetExport("b2DynamicTree_Create");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_Create", ExactSpelling = true)]
    public static extern DynamicTree Create();
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DynamicTree_Destroy(ref DynamicTree tree) => b2DynamicTree_DestroyFunction.Pointer(ref tree);

    private static unsafe class b2DynamicTree_DestroyFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ref DynamicTree, void> Pointer =
            (delegate* unmanaged[Cdecl]<ref DynamicTree, void>)NativeInterop.GetExport("b2DynamicTree_Destroy");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_Destroy", ExactSpelling = true)]
    private static extern void b2DynamicTree_Destroy(ref DynamicTree tree);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2DynamicTree_CreateProxy(ref DynamicTree tree, AABB aabb, uint64_t categoryBits, uint64_t userData) => b2DynamicTree_CreateProxyFunction.Pointer(ref tree, aabb, categoryBits, userData);

    private static unsafe class b2DynamicTree_CreateProxyFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ref DynamicTree, AABB, uint64_t, uint64_t, int> Pointer =
            (delegate* unmanaged[Cdecl]<ref DynamicTree, AABB, uint64_t, uint64_t, int>)NativeInterop.GetExport("b2DynamicTree_CreateProxy");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_CreateProxy", ExactSpelling = true)]
    private static extern int b2DynamicTree_CreateProxy(ref DynamicTree tree, AABB aabb, uint64_t categoryBits, uint64_t userData);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DynamicTree_DestroyProxy(ref DynamicTree tree, int proxyId) => b2DynamicTree_DestroyProxyFunction.Pointer(ref tree, proxyId);

    private static unsafe class b2DynamicTree_DestroyProxyFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ref DynamicTree, int, void> Pointer =
            (delegate* unmanaged[Cdecl]<ref DynamicTree, int, void>)NativeInterop.GetExport("b2DynamicTree_DestroyProxy");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_DestroyProxy", ExactSpelling = true)]
    private static extern void b2DynamicTree_DestroyProxy(ref DynamicTree tree, int proxyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DynamicTree_MoveProxy(ref DynamicTree tree, int proxyId, AABB aabb) => b2DynamicTree_MoveProxyFunction.Pointer(ref tree, proxyId, aabb);

    private static unsafe class b2DynamicTree_MoveProxyFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ref DynamicTree, int, AABB, void> Pointer =
            (delegate* unmanaged[Cdecl]<ref DynamicTree, int, AABB, void>)NativeInterop.GetExport("b2DynamicTree_MoveProxy");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_MoveProxy", ExactSpelling = true)]
    private static extern void b2DynamicTree_MoveProxy(ref DynamicTree tree, int proxyId, AABB aabb);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DynamicTree_EnlargeProxy(ref DynamicTree tree, int proxyId, AABB aabb) => b2DynamicTree_EnlargeProxyFunction.Pointer(ref tree, proxyId, aabb);

    private static unsafe class b2DynamicTree_EnlargeProxyFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ref DynamicTree, int, AABB, void> Pointer =
            (delegate* unmanaged[Cdecl]<ref DynamicTree, int, AABB, void>)NativeInterop.GetExport("b2DynamicTree_EnlargeProxy");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_EnlargeProxy", ExactSpelling = true)]
    private static extern void b2DynamicTree_EnlargeProxy(ref DynamicTree tree, int proxyId, AABB aabb);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DynamicTree_SetCategoryBits(ref DynamicTree tree, int proxyId, uint64_t categoryBits) => b2DynamicTree_SetCategoryBitsFunction.Pointer(ref tree, proxyId, categoryBits);

    private static unsafe class b2DynamicTree_SetCategoryBitsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ref DynamicTree, int, uint64_t, void> Pointer =
            (delegate* unmanaged[Cdecl]<ref DynamicTree, int, uint64_t, void>)NativeInterop.GetExport("b2DynamicTree_SetCategoryBits");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_SetCategoryBits", ExactSpelling = true)]
    private static extern void b2DynamicTree_SetCategoryBits(ref DynamicTree tree, int proxyId, uint64_t categoryBits);
#endif

#if NET5_0_OR_GREATER
    private static unsafe uint64_t b2DynamicTree_GetCategoryBits(ref DynamicTree tree, int proxyId) => b2DynamicTree_GetCategoryBitsFunction.Pointer(ref tree, proxyId);

    private static unsafe class b2DynamicTree_GetCategoryBitsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ref DynamicTree, int, uint64_t> Pointer =
            (delegate* unmanaged[Cdecl]<ref DynamicTree, int, uint64_t>)NativeInterop.GetExport("b2DynamicTree_GetCategoryBits");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetCategoryBits", ExactSpelling = true)]
    private static extern uint64_t b2DynamicTree_GetCategoryBits(ref DynamicTree tree, int proxyId);
#endif

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_ShapeCast", ExactSpelling = true)]
    private static extern TreeStats b2DynamicTree_ShapeCast(in DynamicTree tree, in ShapeCastInput input, uint64_t maskBits, TreeShapeCastNintCallback callback, nint context);

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_Query", ExactSpelling = true)]
    private static extern TreeStats b2DynamicTree_Query(in DynamicTree tree, AABB aabb, uint64_t maskBits, TreeQueryNintCallback callback, nint context);

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_RayCast", ExactSpelling = true)]
    private static extern TreeStats b2DynamicTree_RayCast(in DynamicTree tree, in RayCastInput input, uint64_t maskBits, TreeRayCastNintCallback callback, nint context);

#if NET5_0_OR_GREATER
    private static unsafe int b2DynamicTree_GetHeight(in DynamicTree tree) => b2DynamicTree_GetHeightFunction.Pointer(tree);

    private static unsafe class b2DynamicTree_GetHeightFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in DynamicTree, int> Pointer =
            (delegate* unmanaged[Cdecl]<in DynamicTree, int>)NativeInterop.GetExport("b2DynamicTree_GetHeight");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetHeight", ExactSpelling = true)]
    private static extern int b2DynamicTree_GetHeight(in DynamicTree tree);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DynamicTree_GetAreaRatio(in DynamicTree tree) => b2DynamicTree_GetAreaRatioFunction.Pointer(tree);

    private static unsafe class b2DynamicTree_GetAreaRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in DynamicTree, float> Pointer =
            (delegate* unmanaged[Cdecl]<in DynamicTree, float>)NativeInterop.GetExport("b2DynamicTree_GetAreaRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetAreaRatio", ExactSpelling = true)]
    private static extern float b2DynamicTree_GetAreaRatio(in DynamicTree tree);
#endif

#if NET5_0_OR_GREATER
    private static unsafe AABB b2DynamicTree_GetRootBounds(in DynamicTree tree) => b2DynamicTree_GetRootBoundsFunction.Pointer(tree);

    private static unsafe class b2DynamicTree_GetRootBoundsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in DynamicTree, AABB> Pointer =
            (delegate* unmanaged[Cdecl]<in DynamicTree, AABB>)NativeInterop.GetExport("b2DynamicTree_GetRootBounds");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetRootBounds", ExactSpelling = true)]
    private static extern AABB b2DynamicTree_GetRootBounds(in DynamicTree tree);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2DynamicTree_GetProxyCount(in DynamicTree tree) => b2DynamicTree_GetProxyCountFunction.Pointer(tree);

    private static unsafe class b2DynamicTree_GetProxyCountFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in DynamicTree, int> Pointer =
            (delegate* unmanaged[Cdecl]<in DynamicTree, int>)NativeInterop.GetExport("b2DynamicTree_GetProxyCount");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetProxyCount", ExactSpelling = true)]
    private static extern int b2DynamicTree_GetProxyCount(in DynamicTree tree);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2DynamicTree_Rebuild(ref DynamicTree tree, byte fullBuild) => b2DynamicTree_RebuildFunction.Pointer(ref tree, fullBuild);

    private static unsafe class b2DynamicTree_RebuildFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ref DynamicTree, byte, int> Pointer =
            (delegate* unmanaged[Cdecl]<ref DynamicTree, byte, int>)NativeInterop.GetExport("b2DynamicTree_Rebuild");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_Rebuild", ExactSpelling = true)]
    private static extern int b2DynamicTree_Rebuild(ref DynamicTree tree, byte fullBuild);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2DynamicTree_GetByteCount(in DynamicTree tree) => b2DynamicTree_GetByteCountFunction.Pointer(tree);

    private static unsafe class b2DynamicTree_GetByteCountFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in DynamicTree, int> Pointer =
            (delegate* unmanaged[Cdecl]<in DynamicTree, int>)NativeInterop.GetExport("b2DynamicTree_GetByteCount");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetByteCount", ExactSpelling = true)]
    private static extern int b2DynamicTree_GetByteCount(in DynamicTree tree);
#endif

#if NET5_0_OR_GREATER
    private static unsafe uint64_t b2DynamicTree_GetUserData(in DynamicTree tree, int proxyId) => b2DynamicTree_GetUserDataFunction.Pointer(tree, proxyId);

    private static unsafe class b2DynamicTree_GetUserDataFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in DynamicTree, int, uint64_t> Pointer =
            (delegate* unmanaged[Cdecl]<in DynamicTree, int, uint64_t>)NativeInterop.GetExport("b2DynamicTree_GetUserData");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetUserData", ExactSpelling = true)]
    private static extern uint64_t b2DynamicTree_GetUserData(in DynamicTree tree, int proxyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe AABB b2DynamicTree_GetAABB(in DynamicTree tree, int proxyId) => b2DynamicTree_GetAABBFunction.Pointer(tree, proxyId);

    private static unsafe class b2DynamicTree_GetAABBFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in DynamicTree, int, AABB> Pointer =
            (delegate* unmanaged[Cdecl]<in DynamicTree, int, AABB>)NativeInterop.GetExport("b2DynamicTree_GetAABB");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetAABB", ExactSpelling = true)]
    private static extern AABB b2DynamicTree_GetAABB(in DynamicTree tree, int proxyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DynamicTree_Validate(in DynamicTree tree) => b2DynamicTree_ValidateFunction.Pointer(tree);

    private static unsafe class b2DynamicTree_ValidateFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in DynamicTree, void> Pointer =
            (delegate* unmanaged[Cdecl]<in DynamicTree, void>)NativeInterop.GetExport("b2DynamicTree_Validate");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_Validate", ExactSpelling = true)]
    private static extern void b2DynamicTree_Validate(in DynamicTree tree);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DynamicTree_ValidateNoEnlarged(in DynamicTree tree) => b2DynamicTree_ValidateNoEnlargedFunction.Pointer(tree);

    private static unsafe class b2DynamicTree_ValidateNoEnlargedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in DynamicTree, void> Pointer =
            (delegate* unmanaged[Cdecl]<in DynamicTree, void>)NativeInterop.GetExport("b2DynamicTree_ValidateNoEnlarged");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_ValidateNoEnlarged", ExactSpelling = true)]
    private static extern void b2DynamicTree_ValidateNoEnlarged(in DynamicTree tree);
#endif

}
