using System.Runtime.InteropServices;

namespace Box2D;

[StructLayout(LayoutKind.Sequential)]
struct MoverJointDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe MoverJointDefInternal b2DefaultMoverJointDef() => b2DefaultMoverJointDefFunction.Pointer();

    private static class b2DefaultMoverJointDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<MoverJointDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<MoverJointDefInternal>)NativeInterop.GetExport("b2DefaultMoverJointDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultMoverJointDef", ExactSpelling = true)]
    private static extern MoverJointDefInternal b2DefaultMoverJointDef();
#endif
    internal JointDef Base;
    internal Vec2 LinearVelocity;
    internal Vec2 MaxVelocityForce;
    internal int InternalValue;
    public MoverJointDefInternal() { this = b2DefaultMoverJointDef(); }
}
