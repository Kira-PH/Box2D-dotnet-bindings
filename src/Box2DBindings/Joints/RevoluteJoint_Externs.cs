using System.Runtime.InteropServices;

namespace Box2D;

partial class RevoluteJoint
{
#if NET5_0_OR_GREATER
    private static unsafe void b2RevoluteJoint_EnableSpring(JointId jointId, byte enableSpring) => b2RevoluteJoint_EnableSpringFunction.Pointer(jointId, enableSpring);

    private static unsafe class b2RevoluteJoint_EnableSpringFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte, void>)NativeInterop.GetExport("b2RevoluteJoint_EnableSpring");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_EnableSpring", ExactSpelling = true)]
    private static extern void b2RevoluteJoint_EnableSpring(JointId jointId, byte enableSpring);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2RevoluteJoint_IsSpringEnabled(JointId jointId) => b2RevoluteJoint_IsSpringEnabledFunction.Pointer(jointId);

    private static unsafe class b2RevoluteJoint_IsSpringEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2RevoluteJoint_IsSpringEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_IsSpringEnabled", ExactSpelling = true)]
    private static extern byte b2RevoluteJoint_IsSpringEnabled(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2RevoluteJoint_SetSpringHertz(JointId jointId, float hertz) => b2RevoluteJoint_SetSpringHertzFunction.Pointer(jointId, hertz);

    private static unsafe class b2RevoluteJoint_SetSpringHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2RevoluteJoint_SetSpringHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_SetSpringHertz", ExactSpelling = true)]
    private static extern void b2RevoluteJoint_SetSpringHertz(JointId jointId, float hertz);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2RevoluteJoint_GetSpringHertz(JointId jointId) => b2RevoluteJoint_GetSpringHertzFunction.Pointer(jointId);

    private static unsafe class b2RevoluteJoint_GetSpringHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2RevoluteJoint_GetSpringHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_GetSpringHertz", ExactSpelling = true)]
    private static extern float b2RevoluteJoint_GetSpringHertz(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2RevoluteJoint_SetSpringDampingRatio(JointId jointId, float dampingRatio) => b2RevoluteJoint_SetSpringDampingRatioFunction.Pointer(jointId, dampingRatio);

    private static unsafe class b2RevoluteJoint_SetSpringDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2RevoluteJoint_SetSpringDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_SetSpringDampingRatio", ExactSpelling = true)]
    private static extern void b2RevoluteJoint_SetSpringDampingRatio(JointId jointId, float dampingRatio);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2RevoluteJoint_GetSpringDampingRatio(JointId jointId) => b2RevoluteJoint_GetSpringDampingRatioFunction.Pointer(jointId);

    private static unsafe class b2RevoluteJoint_GetSpringDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2RevoluteJoint_GetSpringDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_GetSpringDampingRatio", ExactSpelling = true)]
    private static extern float b2RevoluteJoint_GetSpringDampingRatio(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2RevoluteJoint_GetAngle(JointId jointId) => b2RevoluteJoint_GetAngleFunction.Pointer(jointId);

    private static unsafe class b2RevoluteJoint_GetAngleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2RevoluteJoint_GetAngle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_GetAngle", ExactSpelling = true)]
    private static extern float b2RevoluteJoint_GetAngle(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2RevoluteJoint_EnableLimit(JointId jointId, byte enableLimit) => b2RevoluteJoint_EnableLimitFunction.Pointer(jointId, enableLimit);

    private static unsafe class b2RevoluteJoint_EnableLimitFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte, void>)NativeInterop.GetExport("b2RevoluteJoint_EnableLimit");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_EnableLimit", ExactSpelling = true)]
    private static extern void b2RevoluteJoint_EnableLimit(JointId jointId, byte enableLimit);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2RevoluteJoint_IsLimitEnabled(JointId jointId) => b2RevoluteJoint_IsLimitEnabledFunction.Pointer(jointId);

    private static unsafe class b2RevoluteJoint_IsLimitEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2RevoluteJoint_IsLimitEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_IsLimitEnabled", ExactSpelling = true)]
    private static extern byte b2RevoluteJoint_IsLimitEnabled(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2RevoluteJoint_SetLimits(JointId jointId, float lower, float upper) => b2RevoluteJoint_SetLimitsFunction.Pointer(jointId, lower, upper);

    private static unsafe class b2RevoluteJoint_SetLimitsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, float, void>)NativeInterop.GetExport("b2RevoluteJoint_SetLimits");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_SetLimits", ExactSpelling = true)]
    private static extern void b2RevoluteJoint_SetLimits(JointId jointId, float lower, float upper);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2RevoluteJoint_GetLowerLimit(JointId jointId) => b2RevoluteJoint_GetLowerLimitFunction.Pointer(jointId);

    private static unsafe class b2RevoluteJoint_GetLowerLimitFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2RevoluteJoint_GetLowerLimit");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_GetLowerLimit", ExactSpelling = true)]
    private static extern float b2RevoluteJoint_GetLowerLimit(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2RevoluteJoint_GetUpperLimit(JointId jointId) => b2RevoluteJoint_GetUpperLimitFunction.Pointer(jointId);

    private static unsafe class b2RevoluteJoint_GetUpperLimitFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2RevoluteJoint_GetUpperLimit");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_GetUpperLimit", ExactSpelling = true)]
    private static extern float b2RevoluteJoint_GetUpperLimit(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2RevoluteJoint_EnableMotor(JointId jointId, byte enableMotor) => b2RevoluteJoint_EnableMotorFunction.Pointer(jointId, enableMotor);

    private static unsafe class b2RevoluteJoint_EnableMotorFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte, void>)NativeInterop.GetExport("b2RevoluteJoint_EnableMotor");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_EnableMotor", ExactSpelling = true)]
    private static extern void b2RevoluteJoint_EnableMotor(JointId jointId, byte enableMotor);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2RevoluteJoint_IsMotorEnabled(JointId jointId) => b2RevoluteJoint_IsMotorEnabledFunction.Pointer(jointId);

    private static unsafe class b2RevoluteJoint_IsMotorEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2RevoluteJoint_IsMotorEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_IsMotorEnabled", ExactSpelling = true)]
    private static extern byte b2RevoluteJoint_IsMotorEnabled(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2RevoluteJoint_SetMotorSpeed(JointId jointId, float motorSpeed) => b2RevoluteJoint_SetMotorSpeedFunction.Pointer(jointId, motorSpeed);

    private static unsafe class b2RevoluteJoint_SetMotorSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2RevoluteJoint_SetMotorSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_SetMotorSpeed", ExactSpelling = true)]
    private static extern void b2RevoluteJoint_SetMotorSpeed(JointId jointId, float motorSpeed);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2RevoluteJoint_GetMotorSpeed(JointId jointId) => b2RevoluteJoint_GetMotorSpeedFunction.Pointer(jointId);

    private static unsafe class b2RevoluteJoint_GetMotorSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2RevoluteJoint_GetMotorSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_GetMotorSpeed", ExactSpelling = true)]
    private static extern float b2RevoluteJoint_GetMotorSpeed(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2RevoluteJoint_GetMotorTorque(JointId jointId) => b2RevoluteJoint_GetMotorTorqueFunction.Pointer(jointId);

    private static unsafe class b2RevoluteJoint_GetMotorTorqueFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2RevoluteJoint_GetMotorTorque");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_GetMotorTorque", ExactSpelling = true)]
    private static extern float b2RevoluteJoint_GetMotorTorque(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2RevoluteJoint_SetMaxMotorTorque(JointId jointId, float torque) => b2RevoluteJoint_SetMaxMotorTorqueFunction.Pointer(jointId, torque);

    private static unsafe class b2RevoluteJoint_SetMaxMotorTorqueFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2RevoluteJoint_SetMaxMotorTorque");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_SetMaxMotorTorque", ExactSpelling = true)]
    private static extern void b2RevoluteJoint_SetMaxMotorTorque(JointId jointId, float torque);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2RevoluteJoint_GetMaxMotorTorque(JointId jointId) => b2RevoluteJoint_GetMaxMotorTorqueFunction.Pointer(jointId);

    private static unsafe class b2RevoluteJoint_GetMaxMotorTorqueFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2RevoluteJoint_GetMaxMotorTorque");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_GetMaxMotorTorque", ExactSpelling = true)]
    private static extern float b2RevoluteJoint_GetMaxMotorTorque(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2RevoluteJoint_SetTargetAngle(JointId jointId, float angle) => b2RevoluteJoint_SetTargetAngleFunction.Pointer(jointId, angle);

    private static unsafe class b2RevoluteJoint_SetTargetAngleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2RevoluteJoint_SetTargetAngle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_SetTargetAngle", ExactSpelling = true)]
    private static extern void b2RevoluteJoint_SetTargetAngle(JointId jointId, float angle);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2RevoluteJoint_GetTargetAngle(JointId jointId) => b2RevoluteJoint_GetTargetAngleFunction.Pointer(jointId);

    private static unsafe class b2RevoluteJoint_GetTargetAngleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2RevoluteJoint_GetTargetAngle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2RevoluteJoint_GetTargetAngle", ExactSpelling = true)]
    private static extern float b2RevoluteJoint_GetTargetAngle(JointId jointId);
#endif
}
