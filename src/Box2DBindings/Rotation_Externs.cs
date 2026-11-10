using System.Runtime.InteropServices;

namespace Box2D;

partial struct Rotation
{
#if NET5_0_OR_GREATER
    private static unsafe byte b2IsValidRotation(Rotation q) => b2IsValidRotationFunction.Pointer(q);

    private static unsafe class b2IsValidRotationFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Rotation, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Rotation, byte>)NativeInterop.GetExport("b2IsValidRotation");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2IsValidRotation", ExactSpelling = true)]
    private static extern byte b2IsValidRotation(Rotation q);
#endif
}
