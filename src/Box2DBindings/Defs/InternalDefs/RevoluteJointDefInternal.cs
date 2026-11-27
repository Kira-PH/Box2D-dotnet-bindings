using System.Runtime.InteropServices;

namespace Box2D;

// ABI: Box2D v3.2.0, single precision.
[StructLayout(LayoutKind.Sequential)]
struct RevoluteJointDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe RevoluteJointDefInternal b2DefaultRevoluteJointDef() => b2DefaultRevoluteJointDefFunction.Pointer();

    private static class b2DefaultRevoluteJointDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<RevoluteJointDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<RevoluteJointDefInternal>)NativeInterop.GetExport("b2DefaultRevoluteJointDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultRevoluteJointDef", ExactSpelling = true)]
    private static extern RevoluteJointDefInternal b2DefaultRevoluteJointDef();
#endif

    internal JointDef Base;
    internal float TargetAngle;
    internal byte EnableSpring;
    internal float Hertz;
    internal float DampingRatio;
    internal byte EnableLimit;
    internal float LowerAngle;
    internal float UpperAngle;
    internal byte EnableMotor;
    internal float MaxMotorTorque;
    internal float MotorSpeed;
    internal int InternalValue;

    public RevoluteJointDefInternal() { this = b2DefaultRevoluteJointDef(); }
}
