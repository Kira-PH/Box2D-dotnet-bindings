using System.Runtime.InteropServices;
namespace Box2D;
public partial class WheelJoint
{
#if NET5_0_OR_GREATER
    private static unsafe void b2WheelJoint_EnableSpring(JointId jointId, byte enableSpring) => b2WheelJoint_EnableSpringFunction.Pointer(jointId, enableSpring);

    private static class b2WheelJoint_EnableSpringFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte, void>)NativeInterop.GetExport("b2WheelJoint_EnableSpring");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_EnableSpring", ExactSpelling = true)]
    private static extern void b2WheelJoint_EnableSpring(JointId jointId, byte enableSpring);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2WheelJoint_IsSpringEnabled(JointId jointId) => b2WheelJoint_IsSpringEnabledFunction.Pointer(jointId);

    private static class b2WheelJoint_IsSpringEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2WheelJoint_IsSpringEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_IsSpringEnabled", ExactSpelling = true)]
    private static extern byte b2WheelJoint_IsSpringEnabled(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2WheelJoint_SetSpringHertz(JointId jointId, float hertz) => b2WheelJoint_SetSpringHertzFunction.Pointer(jointId, hertz);

    private static class b2WheelJoint_SetSpringHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2WheelJoint_SetSpringHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_SetSpringHertz", ExactSpelling = true)]
    private static extern void b2WheelJoint_SetSpringHertz(JointId jointId, float hertz);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2WheelJoint_GetSpringHertz(JointId jointId) => b2WheelJoint_GetSpringHertzFunction.Pointer(jointId);

    private static class b2WheelJoint_GetSpringHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2WheelJoint_GetSpringHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_GetSpringHertz", ExactSpelling = true)]
    private static extern float b2WheelJoint_GetSpringHertz(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2WheelJoint_SetSpringDampingRatio(JointId jointId, float dampingRatio) => b2WheelJoint_SetSpringDampingRatioFunction.Pointer(jointId, dampingRatio);

    private static class b2WheelJoint_SetSpringDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2WheelJoint_SetSpringDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_SetSpringDampingRatio", ExactSpelling = true)]
    private static extern void b2WheelJoint_SetSpringDampingRatio(JointId jointId, float dampingRatio);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2WheelJoint_GetSpringDampingRatio(JointId jointId) => b2WheelJoint_GetSpringDampingRatioFunction.Pointer(jointId);

    private static class b2WheelJoint_GetSpringDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2WheelJoint_GetSpringDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_GetSpringDampingRatio", ExactSpelling = true)]
    private static extern float b2WheelJoint_GetSpringDampingRatio(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2WheelJoint_EnableLimit(JointId jointId, byte enableLimit) => b2WheelJoint_EnableLimitFunction.Pointer(jointId, enableLimit);

    private static class b2WheelJoint_EnableLimitFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte, void>)NativeInterop.GetExport("b2WheelJoint_EnableLimit");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_EnableLimit", ExactSpelling = true)]
    private static extern void b2WheelJoint_EnableLimit(JointId jointId, byte enableLimit);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2WheelJoint_IsLimitEnabled(JointId jointId) => b2WheelJoint_IsLimitEnabledFunction.Pointer(jointId);

    private static class b2WheelJoint_IsLimitEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2WheelJoint_IsLimitEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_IsLimitEnabled", ExactSpelling = true)]
    private static extern byte b2WheelJoint_IsLimitEnabled(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2WheelJoint_SetLimits(JointId jointId, float lower, float upper) => b2WheelJoint_SetLimitsFunction.Pointer(jointId, lower, upper);

    private static class b2WheelJoint_SetLimitsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, float, void>)NativeInterop.GetExport("b2WheelJoint_SetLimits");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_SetLimits", ExactSpelling = true)]
    private static extern void b2WheelJoint_SetLimits(JointId jointId, float lower, float upper);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2WheelJoint_GetLowerLimit(JointId jointId) => b2WheelJoint_GetLowerLimitFunction.Pointer(jointId);

    private static class b2WheelJoint_GetLowerLimitFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2WheelJoint_GetLowerLimit");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_GetLowerLimit", ExactSpelling = true)]
    private static extern float b2WheelJoint_GetLowerLimit(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2WheelJoint_GetUpperLimit(JointId jointId) => b2WheelJoint_GetUpperLimitFunction.Pointer(jointId);

    private static class b2WheelJoint_GetUpperLimitFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2WheelJoint_GetUpperLimit");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_GetUpperLimit", ExactSpelling = true)]
    private static extern float b2WheelJoint_GetUpperLimit(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2WheelJoint_EnableMotor(JointId jointId, byte enableMotor) => b2WheelJoint_EnableMotorFunction.Pointer(jointId, enableMotor);

    private static class b2WheelJoint_EnableMotorFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte, void>)NativeInterop.GetExport("b2WheelJoint_EnableMotor");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_EnableMotor", ExactSpelling = true)]
    private static extern void b2WheelJoint_EnableMotor(JointId jointId, byte enableMotor);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2WheelJoint_IsMotorEnabled(JointId jointId) => b2WheelJoint_IsMotorEnabledFunction.Pointer(jointId);

    private static class b2WheelJoint_IsMotorEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2WheelJoint_IsMotorEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_IsMotorEnabled", ExactSpelling = true)]
    private static extern byte b2WheelJoint_IsMotorEnabled(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2WheelJoint_SetTargetMotorSpeed(JointId jointId, float motorSpeed) => b2WheelJoint_SetTargetMotorSpeedFunction.Pointer(jointId, motorSpeed);

    private static class b2WheelJoint_SetTargetMotorSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2WheelJoint_SetTargetMotorSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_SetTargetMotorSpeed", ExactSpelling = true)]
    private static extern void b2WheelJoint_SetTargetMotorSpeed(JointId jointId, float motorSpeed);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2WheelJoint_GetTargetMotorSpeed(JointId jointId) => b2WheelJoint_GetTargetMotorSpeedFunction.Pointer(jointId);

    private static class b2WheelJoint_GetTargetMotorSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2WheelJoint_GetTargetMotorSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_GetTargetMotorSpeed", ExactSpelling = true)]
    private static extern float b2WheelJoint_GetTargetMotorSpeed(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2WheelJoint_SetMaxMotorTorque(JointId jointId, float torque) => b2WheelJoint_SetMaxMotorTorqueFunction.Pointer(jointId, torque);

    private static class b2WheelJoint_SetMaxMotorTorqueFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2WheelJoint_SetMaxMotorTorque");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_SetMaxMotorTorque", ExactSpelling = true)]
    private static extern void b2WheelJoint_SetMaxMotorTorque(JointId jointId, float torque);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2WheelJoint_GetMaxMotorTorque(JointId jointId) => b2WheelJoint_GetMaxMotorTorqueFunction.Pointer(jointId);

    private static class b2WheelJoint_GetMaxMotorTorqueFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2WheelJoint_GetMaxMotorTorque");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_GetMaxMotorTorque", ExactSpelling = true)]
    private static extern float b2WheelJoint_GetMaxMotorTorque(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2WheelJoint_GetCurrentMotorTorque(JointId jointId) => b2WheelJoint_GetCurrentMotorTorqueFunction.Pointer(jointId);

    private static class b2WheelJoint_GetCurrentMotorTorqueFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2WheelJoint_GetCurrentMotorTorque");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WheelJoint_GetCurrentMotorTorque", ExactSpelling = true)]
    private static extern float b2WheelJoint_GetCurrentMotorTorque(JointId jointId);
#endif


}
