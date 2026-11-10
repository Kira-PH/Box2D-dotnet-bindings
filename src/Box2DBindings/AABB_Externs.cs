using System.Runtime.InteropServices;

namespace Box2D;

partial struct AABB
{
#if NET5_0_OR_GREATER
    private static unsafe byte b2IsValidAABB(AABB aabb) => b2IsValidAABBFunction.Pointer(aabb);

    private static unsafe class b2IsValidAABBFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<AABB, byte> Pointer =
            (delegate* unmanaged[Cdecl]<AABB, byte>)NativeInterop.GetExport("b2IsValidAABB");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2IsValidAABB", ExactSpelling = true)]
    private static extern byte b2IsValidAABB(AABB aabb);
#endif
}
