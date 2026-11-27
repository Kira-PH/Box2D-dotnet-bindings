using System.Runtime.InteropServices;

namespace Box2D;

// ABI: Box2D v3.2.0, single precision.
[StructLayout(LayoutKind.Sequential)]
struct FilterJointDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe FilterJointDefInternal b2DefaultFilterJointDef() => b2DefaultFilterJointDefFunction.Pointer();

    private static class b2DefaultFilterJointDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<FilterJointDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<FilterJointDefInternal>)NativeInterop.GetExport("b2DefaultFilterJointDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultFilterJointDef", ExactSpelling = true)]
    private static extern FilterJointDefInternal b2DefaultFilterJointDef();
#endif

    internal JointDef Base;
    internal int InternalValue;

    public FilterJointDefInternal() { this = b2DefaultFilterJointDef(); }
}
