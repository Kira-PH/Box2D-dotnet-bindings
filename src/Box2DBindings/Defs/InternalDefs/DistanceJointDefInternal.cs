using System.Runtime.InteropServices;

namespace Box2D;

// ABI: Box2D v3.2.0, single precision.
[StructLayout(LayoutKind.Sequential)]
struct DistanceJointDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe DistanceJointDefInternal b2DefaultDistanceJointDef() => b2DefaultDistanceJointDefFunction.Pointer();

    private static class b2DefaultDistanceJointDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<DistanceJointDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<DistanceJointDefInternal>)NativeInterop.GetExport("b2DefaultDistanceJointDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultDistanceJointDef", ExactSpelling = true)]
    private static extern DistanceJointDefInternal b2DefaultDistanceJointDef();
#endif

    internal JointDef Base;
    internal float Length;
    internal byte EnableSpring;
    internal float LowerSpringForce;
    internal float UpperSpringForce;
    internal float Hertz;
    internal float DampingRatio;
    internal byte EnableLimit;
    internal float MinLength;
    internal float MaxLength;
    internal byte EnableMotor;
    internal float MaxMotorForce;
    internal float MotorSpeed;
    internal int InternalValue;

    public DistanceJointDefInternal() { this = b2DefaultDistanceJointDef(); }
}
