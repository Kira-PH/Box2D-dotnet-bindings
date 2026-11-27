using System.Runtime.InteropServices;

namespace Box2D;

// ABI: Box2D v3.2.0, single precision.
[StructLayout(LayoutKind.Sequential)]
struct MotorJointDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe MotorJointDefInternal b2DefaultMotorJointDef() => b2DefaultMotorJointDefFunction.Pointer();

    private static class b2DefaultMotorJointDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<MotorJointDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<MotorJointDefInternal>)NativeInterop.GetExport("b2DefaultMotorJointDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultMotorJointDef", ExactSpelling = true)]
    private static extern MotorJointDefInternal b2DefaultMotorJointDef();
#endif

    internal JointDef Base;
    internal Vec2 LinearVelocity;
    internal float MaxVelocityForce;
    internal float AngularVelocity;
    internal float MaxVelocityTorque;
    internal float LinearHertz;
    internal float LinearDampingRatio;
    internal float MaxSpringForce;
    internal float AngularHertz;
    internal float AngularDampingRatio;
    internal float MaxSpringTorque;
    internal int InternalValue;

    public MotorJointDefInternal() { this = b2DefaultMotorJointDef(); }
}
