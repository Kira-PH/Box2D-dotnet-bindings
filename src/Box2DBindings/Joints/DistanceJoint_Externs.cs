using System.Runtime.InteropServices;
namespace Box2D;

partial class DistanceJoint
{
#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_SetRestLength(JointId jointId, float length) => b2DistanceJoint_SetRestLengthFunction.Pointer(jointId, length);

    private static class b2DistanceJoint_SetRestLengthFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2DistanceJoint_SetRestLength");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_SetRestLength", ExactSpelling = true)]
    private static extern void b2DistanceJoint_SetRestLength(JointId jointId, float length);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetRestLength(JointId jointId) => b2DistanceJoint_GetRestLengthFunction.Pointer(jointId);

    private static class b2DistanceJoint_GetRestLengthFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetRestLength");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetRestLength", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetRestLength(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_EnableSpring(JointId jointId, byte enableSpring) => b2DistanceJoint_EnableSpringFunction.Pointer(jointId, enableSpring);

    private static class b2DistanceJoint_EnableSpringFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte, void>)NativeInterop.GetExport("b2DistanceJoint_EnableSpring");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_EnableSpring", ExactSpelling = true)]
    private static extern void b2DistanceJoint_EnableSpring(JointId jointId, byte enableSpring);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2DistanceJoint_IsSpringEnabled(JointId jointId) => b2DistanceJoint_IsSpringEnabledFunction.Pointer(jointId);

    private static class b2DistanceJoint_IsSpringEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2DistanceJoint_IsSpringEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_IsSpringEnabled", ExactSpelling = true)]
    private static extern byte b2DistanceJoint_IsSpringEnabled(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_SetSpringHertz(JointId jointId, float hertz) => b2DistanceJoint_SetSpringHertzFunction.Pointer(jointId, hertz);

    private static class b2DistanceJoint_SetSpringHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2DistanceJoint_SetSpringHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_SetSpringHertz", ExactSpelling = true)]
    private static extern void b2DistanceJoint_SetSpringHertz(JointId jointId, float hertz);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetSpringHertz(JointId jointId) => b2DistanceJoint_GetSpringHertzFunction.Pointer(jointId);

    private static class b2DistanceJoint_GetSpringHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetSpringHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetSpringHertz", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetSpringHertz(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_SetSpringDampingRatio(JointId jointId, float dampingRatio) => b2DistanceJoint_SetSpringDampingRatioFunction.Pointer(jointId, dampingRatio);

    private static class b2DistanceJoint_SetSpringDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2DistanceJoint_SetSpringDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_SetSpringDampingRatio", ExactSpelling = true)]
    private static extern void b2DistanceJoint_SetSpringDampingRatio(JointId jointId, float dampingRatio);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetSpringDampingRatio(JointId jointId) => b2DistanceJoint_GetSpringDampingRatioFunction.Pointer(jointId);

    private static class b2DistanceJoint_GetSpringDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetSpringDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetSpringDampingRatio", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetSpringDampingRatio(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_EnableLimit(JointId jointId, byte enableLimit) => b2DistanceJoint_EnableLimitFunction.Pointer(jointId, enableLimit);

    private static class b2DistanceJoint_EnableLimitFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte, void>)NativeInterop.GetExport("b2DistanceJoint_EnableLimit");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_EnableLimit", ExactSpelling = true)]
    private static extern void b2DistanceJoint_EnableLimit(JointId jointId, byte enableLimit);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2DistanceJoint_IsLimitEnabled(JointId jointId) => b2DistanceJoint_IsLimitEnabledFunction.Pointer(jointId);

    private static class b2DistanceJoint_IsLimitEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2DistanceJoint_IsLimitEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_IsLimitEnabled", ExactSpelling = true)]
    private static extern byte b2DistanceJoint_IsLimitEnabled(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_SetLimits(JointId jointId, float minLength, float maxLength) => b2DistanceJoint_SetLimitsFunction.Pointer(jointId, minLength, maxLength);

    private static class b2DistanceJoint_SetLimitsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, float, void>)NativeInterop.GetExport("b2DistanceJoint_SetLimits");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_SetLimits", ExactSpelling = true)]
    private static extern void b2DistanceJoint_SetLimits(JointId jointId, float minLength, float maxLength);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetLowerLimit(JointId jointId) => b2DistanceJoint_GetLowerLimitFunction.Pointer(jointId);

    private static class b2DistanceJoint_GetLowerLimitFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetLowerLimit");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetLowerLimit", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetLowerLimit(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetUpperLimit(JointId jointId) => b2DistanceJoint_GetUpperLimitFunction.Pointer(jointId);

    private static class b2DistanceJoint_GetUpperLimitFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetUpperLimit");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetUpperLimit", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetUpperLimit(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetCurrentLength(JointId jointId) => b2DistanceJoint_GetCurrentLengthFunction.Pointer(jointId);

    private static class b2DistanceJoint_GetCurrentLengthFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetCurrentLength");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetCurrentLength", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetCurrentLength(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_EnableMotor(JointId jointId, byte enableMotor) => b2DistanceJoint_EnableMotorFunction.Pointer(jointId, enableMotor);

    private static class b2DistanceJoint_EnableMotorFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte, void>)NativeInterop.GetExport("b2DistanceJoint_EnableMotor");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_EnableMotor", ExactSpelling = true)]
    private static extern void b2DistanceJoint_EnableMotor(JointId jointId, byte enableMotor);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2DistanceJoint_IsMotorEnabled(JointId jointId) => b2DistanceJoint_IsMotorEnabledFunction.Pointer(jointId);

    private static class b2DistanceJoint_IsMotorEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2DistanceJoint_IsMotorEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_IsMotorEnabled", ExactSpelling = true)]
    private static extern byte b2DistanceJoint_IsMotorEnabled(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_SetTargetMotorSpeed(JointId jointId, float motorSpeed) => b2DistanceJoint_SetTargetMotorSpeedFunction.Pointer(jointId, motorSpeed);

    private static class b2DistanceJoint_SetTargetMotorSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2DistanceJoint_SetTargetMotorSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_SetTargetMotorSpeed", ExactSpelling = true)]
    private static extern void b2DistanceJoint_SetTargetMotorSpeed(JointId jointId, float motorSpeed);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetTargetMotorSpeed(JointId jointId) => b2DistanceJoint_GetTargetMotorSpeedFunction.Pointer(jointId);

    private static class b2DistanceJoint_GetTargetMotorSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetTargetMotorSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetTargetMotorSpeed", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetTargetMotorSpeed(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_SetMaxMotorForce(JointId jointId, float force) => b2DistanceJoint_SetMaxMotorForceFunction.Pointer(jointId, force);

    private static class b2DistanceJoint_SetMaxMotorForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2DistanceJoint_SetMaxMotorForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_SetMaxMotorForce", ExactSpelling = true)]
    private static extern void b2DistanceJoint_SetMaxMotorForce(JointId jointId, float force);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetMaxMotorForce(JointId jointId) => b2DistanceJoint_GetMaxMotorForceFunction.Pointer(jointId);

    private static class b2DistanceJoint_GetMaxMotorForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetMaxMotorForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetMaxMotorForce", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetMaxMotorForce(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetCurrentMotorForce(JointId jointId) => b2DistanceJoint_GetCurrentMotorForceFunction.Pointer(jointId);

    private static class b2DistanceJoint_GetCurrentMotorForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetCurrentMotorForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetCurrentMotorForce", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetCurrentMotorForce(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_SetSpringForceRange(JointId joint, float lower, float upper) => b2DistanceJoint_SetSpringForceRangeFunction.Pointer(joint, lower, upper);

    private static class b2DistanceJoint_SetSpringForceRangeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, float, void>)NativeInterop.GetExport("b2DistanceJoint_SetSpringForceRange");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_SetSpringForceRange", ExactSpelling = true)]
    private static extern void b2DistanceJoint_SetSpringForceRange(JointId joint, float lower, float upper);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_GetSpringForceRange(JointId joint, out float lower, out float upper) => b2DistanceJoint_GetSpringForceRangeFunction.Pointer(joint, out lower, out upper);

    private static class b2DistanceJoint_GetSpringForceRangeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, out float, out float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, out float, out float, void>)NativeInterop.GetExport("b2DistanceJoint_GetSpringForceRange");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetSpringForceRange", ExactSpelling = true)]
    private static extern void b2DistanceJoint_GetSpringForceRange(JointId joint, out float lower, out float upper);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetSpringForce(JointId joint) => b2DistanceJoint_GetSpringForceFunction.Pointer(joint);

    private static class b2DistanceJoint_GetSpringForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetSpringForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetSpringForce", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetSpringForce(JointId joint);
#endif
}
