using System.Runtime.InteropServices;

namespace Box2D;

partial struct DynamicTree
{
#if NET5_0_OR_GREATER
    private static unsafe nint b2CreateDynamicTree(int proxyCapacity) => b2CreateDynamicTreeFunction.Pointer(proxyCapacity);

    private static class b2CreateDynamicTreeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<int, nint> Pointer =
            (delegate* unmanaged[Cdecl]<int, nint>)NativeInterop.GetExport("b2CreateDynamicTree");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreateDynamicTree", ExactSpelling = true)]
    private static extern nint b2CreateDynamicTree(int proxyCapacity);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DestroyDynamicTree(nint tree) => b2DestroyDynamicTreeFunction.Pointer(tree);

    private static class b2DestroyDynamicTreeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nint, void> Pointer =
            (delegate* unmanaged[Cdecl]<nint, void>)NativeInterop.GetExport("b2DestroyDynamicTree");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DestroyDynamicTree", ExactSpelling = true)]
    private static extern void b2DestroyDynamicTree(nint tree);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2CreateTreeProxy(nint tree, AABB aabb, ulong categoryBits, ulong userData) => b2CreateTreeProxyFunction.Pointer(tree, aabb, categoryBits, userData);

    private static class b2CreateTreeProxyFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nint, AABB, ulong, ulong, int> Pointer =
            (delegate* unmanaged[Cdecl]<nint, AABB, ulong, ulong, int>)NativeInterop.GetExport("b2CreateTreeProxy");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreateTreeProxy", ExactSpelling = true)]
    private static extern int b2CreateTreeProxy(nint tree, AABB aabb, ulong categoryBits, ulong userData);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DestroyTreeProxy(nint tree, int proxyId) => b2DestroyTreeProxyFunction.Pointer(tree, proxyId);

    private static class b2DestroyTreeProxyFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nint, int, void> Pointer =
            (delegate* unmanaged[Cdecl]<nint, int, void>)NativeInterop.GetExport("b2DestroyTreeProxy");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DestroyTreeProxy", ExactSpelling = true)]
    private static extern void b2DestroyTreeProxy(nint tree, int proxyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DynamicTree_MoveProxy(nint tree, int proxyId, AABB aabb) => b2DynamicTree_MoveProxyFunction.Pointer(tree, proxyId, aabb);

    private static class b2DynamicTree_MoveProxyFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nint, int, AABB, void> Pointer =
            (delegate* unmanaged[Cdecl]<nint, int, AABB, void>)NativeInterop.GetExport("b2DynamicTree_MoveProxy");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_MoveProxy", ExactSpelling = true)]
    private static extern void b2DynamicTree_MoveProxy(nint tree, int proxyId, AABB aabb);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DynamicTree_SetCategoryBits(nint tree, int proxyId, ulong categoryBits) => b2DynamicTree_SetCategoryBitsFunction.Pointer(tree, proxyId, categoryBits);

    private static class b2DynamicTree_SetCategoryBitsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nint, int, ulong, void> Pointer =
            (delegate* unmanaged[Cdecl]<nint, int, ulong, void>)NativeInterop.GetExport("b2DynamicTree_SetCategoryBits");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_SetCategoryBits", ExactSpelling = true)]
    private static extern void b2DynamicTree_SetCategoryBits(nint tree, int proxyId, ulong categoryBits);
#endif

#if NET5_0_OR_GREATER
    private static unsafe ulong b2DynamicTree_GetCategoryBits(nint tree, int proxyId) => b2DynamicTree_GetCategoryBitsFunction.Pointer(tree, proxyId);

    private static class b2DynamicTree_GetCategoryBitsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nint, int, ulong> Pointer =
            (delegate* unmanaged[Cdecl]<nint, int, ulong>)NativeInterop.GetExport("b2DynamicTree_GetCategoryBits");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetCategoryBits", ExactSpelling = true)]
    private static extern ulong b2DynamicTree_GetCategoryBits(nint tree, int proxyId);
#endif

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_OverlapAABB", ExactSpelling = true)]
    private static extern TreeStats b2DynamicTree_OverlapAABB(nint tree, AABB aabb, ulong maskBits, TreeQueryNintCallback callback, nint context);

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_CastRay", ExactSpelling = true)]
    private static extern TreeStats b2DynamicTree_CastRay(nint tree, in RayCastInput input, ulong maskBits, TreeRayCastNintCallback callback, nint context);

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_CastBox", ExactSpelling = true)]
    private static extern TreeStats b2DynamicTree_CastBox(nint tree, in BoxCastInput input, ulong maskBits, TreeBoxCastCallback callback, nint context);

#if NET5_0_OR_GREATER
    private static unsafe int b2DynamicTree_GetHeight(nint tree) => b2DynamicTree_GetHeightFunction.Pointer(tree);

    private static class b2DynamicTree_GetHeightFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nint, int> Pointer =
            (delegate* unmanaged[Cdecl]<nint, int>)NativeInterop.GetExport("b2DynamicTree_GetHeight");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetHeight", ExactSpelling = true)]
    private static extern int b2DynamicTree_GetHeight(nint tree);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DynamicTree_GetAreaRatio(nint tree) => b2DynamicTree_GetAreaRatioFunction.Pointer(tree);

    private static class b2DynamicTree_GetAreaRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nint, float> Pointer =
            (delegate* unmanaged[Cdecl]<nint, float>)NativeInterop.GetExport("b2DynamicTree_GetAreaRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetAreaRatio", ExactSpelling = true)]
    private static extern float b2DynamicTree_GetAreaRatio(nint tree);
#endif

#if NET5_0_OR_GREATER
    private static unsafe AABB b2DynamicTree_GetRootBounds(nint tree) => b2DynamicTree_GetRootBoundsFunction.Pointer(tree);

    private static class b2DynamicTree_GetRootBoundsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nint, AABB> Pointer =
            (delegate* unmanaged[Cdecl]<nint, AABB>)NativeInterop.GetExport("b2DynamicTree_GetRootBounds");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetRootBounds", ExactSpelling = true)]
    private static extern AABB b2DynamicTree_GetRootBounds(nint tree);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2DynamicTree_GetProxyCount(nint tree) => b2DynamicTree_GetProxyCountFunction.Pointer(tree);

    private static class b2DynamicTree_GetProxyCountFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nint, int> Pointer =
            (delegate* unmanaged[Cdecl]<nint, int>)NativeInterop.GetExport("b2DynamicTree_GetProxyCount");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetProxyCount", ExactSpelling = true)]
    private static extern int b2DynamicTree_GetProxyCount(nint tree);
#endif

#if NET5_0_OR_GREATER
    private static unsafe nuint b2DynamicTree_GetByteCount(nint tree) => b2DynamicTree_GetByteCountFunction.Pointer(tree);

    private static class b2DynamicTree_GetByteCountFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nint, nuint> Pointer =
            (delegate* unmanaged[Cdecl]<nint, nuint>)NativeInterop.GetExport("b2DynamicTree_GetByteCount");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetByteCount", ExactSpelling = true)]
    private static extern nuint b2DynamicTree_GetByteCount(nint tree);
#endif

#if NET5_0_OR_GREATER
    private static unsafe ulong b2DynamicTree_GetUserData(nint tree, int proxyId) => b2DynamicTree_GetUserDataFunction.Pointer(tree, proxyId);

    private static class b2DynamicTree_GetUserDataFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nint, int, ulong> Pointer =
            (delegate* unmanaged[Cdecl]<nint, int, ulong>)NativeInterop.GetExport("b2DynamicTree_GetUserData");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetUserData", ExactSpelling = true)]
    private static extern ulong b2DynamicTree_GetUserData(nint tree, int proxyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe AABB b2DynamicTree_GetProxyBounds(nint tree, int proxyId) => b2DynamicTree_GetProxyBoundsFunction.Pointer(tree, proxyId);

    private static class b2DynamicTree_GetProxyBoundsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nint, int, AABB> Pointer =
            (delegate* unmanaged[Cdecl]<nint, int, AABB>)NativeInterop.GetExport("b2DynamicTree_GetProxyBounds");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_GetProxyBounds", ExactSpelling = true)]
    private static extern AABB b2DynamicTree_GetProxyBounds(nint tree, int proxyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DynamicTree_Validate(nint tree) => b2DynamicTree_ValidateFunction.Pointer(tree);

    private static class b2DynamicTree_ValidateFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nint, void> Pointer =
            (delegate* unmanaged[Cdecl]<nint, void>)NativeInterop.GetExport("b2DynamicTree_Validate");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DynamicTree_Validate", ExactSpelling = true)]
    private static extern void b2DynamicTree_Validate(nint tree);
#endif
}
