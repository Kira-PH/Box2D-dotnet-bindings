using System.Runtime.InteropServices;
namespace Box2D;

partial struct Rotation
{
#if NET5_0_OR_GREATER
    private static unsafe byte b2IsValidRot(Rotation q) => b2IsValidRotFunction.Pointer(q);

    private static class b2IsValidRotFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Rotation, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Rotation, byte>)NativeInterop.GetExport("b2IsValidRot");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2IsValidRot", ExactSpelling = true)]
    private static extern byte b2IsValidRot(Rotation q);
#endif
}
