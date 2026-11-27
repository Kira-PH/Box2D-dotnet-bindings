using System.Runtime.InteropServices;

namespace Box2D;

[StructLayout(LayoutKind.Sequential)]
struct PogoJointDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe PogoJointDefInternal b2DefaultPogoJointDef() => b2DefaultPogoJointDefFunction.Pointer();

    private static class b2DefaultPogoJointDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<PogoJointDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<PogoJointDefInternal>)NativeInterop.GetExport("b2DefaultPogoJointDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultPogoJointDef", ExactSpelling = true)]
    private static extern PogoJointDefInternal b2DefaultPogoJointDef();
#endif
    internal JointDef Base;
    internal Vec2 Normal;
    internal float Hertz;
    internal float DampingRatio;
    internal float RestLength;
    internal float MaxTensionForce;
    internal float MaxCompressionForce;
    internal float Impulse;
    internal float Velocity;
    internal int InternalValue;
    public PogoJointDefInternal() { this = b2DefaultPogoJointDef(); }
}
