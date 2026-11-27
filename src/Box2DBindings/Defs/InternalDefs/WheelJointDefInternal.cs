using System.Runtime.InteropServices;

namespace Box2D;

// ABI: Box2D v3.2.0, single precision.
[StructLayout(LayoutKind.Sequential)]
struct WheelJointDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe WheelJointDefInternal b2DefaultWheelJointDef() => b2DefaultWheelJointDefFunction.Pointer();

    private static class b2DefaultWheelJointDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WheelJointDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<WheelJointDefInternal>)NativeInterop.GetExport("b2DefaultWheelJointDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultWheelJointDef", ExactSpelling = true)]
    private static extern WheelJointDefInternal b2DefaultWheelJointDef();
#endif

    internal JointDef Base;
    internal byte EnableSpring;
    internal float Hertz;
    internal float DampingRatio;
    internal byte EnableLimit;
    internal float LowerTranslation;
    internal float UpperTranslation;
    internal byte EnableMotor;
    internal float MaxMotorTorque;
    internal float MotorSpeed;
    internal int InternalValue;

    public WheelJointDefInternal() { this = b2DefaultWheelJointDef(); }
}
