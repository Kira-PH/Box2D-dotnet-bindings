using System;
using System.Runtime.InteropServices;

namespace Box2D.Character_Movement;

partial struct Plane
{
#if NET5_0_OR_GREATER
    private static unsafe byte b2IsValidPlane(Plane a) => b2IsValidPlaneFunction.Pointer(a);

    private static unsafe class b2IsValidPlaneFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Plane, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Plane, byte>)NativeInterop.GetExport("b2IsValidPlane");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2IsValidPlane", ExactSpelling = true)]
    private static extern byte b2IsValidPlane(Plane a);
#endif
}
