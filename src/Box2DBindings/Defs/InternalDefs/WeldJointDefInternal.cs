using System.Runtime.InteropServices;

namespace Box2D;

// ABI: Box2D v3.2.0, single precision.
[StructLayout(LayoutKind.Sequential)]
struct WeldJointDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe WeldJointDefInternal b2DefaultWeldJointDef() => b2DefaultWeldJointDefFunction.Pointer();

    private static class b2DefaultWeldJointDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WeldJointDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<WeldJointDefInternal>)NativeInterop.GetExport("b2DefaultWeldJointDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultWeldJointDef", ExactSpelling = true)]
    private static extern WeldJointDefInternal b2DefaultWeldJointDef();
#endif

    internal JointDef Base;
    internal float LinearHertz;
    internal float AngularHertz;
    internal float LinearDampingRatio;
    internal float AngularDampingRatio;
    internal int InternalValue;

    public WeldJointDefInternal() { this = b2DefaultWeldJointDef(); }
}
