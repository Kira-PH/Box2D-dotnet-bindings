using System.Runtime.InteropServices;
namespace Box2D;

partial class PrismaticJoint
{
#if NET5_0_OR_GREATER
    private static unsafe void b2PrismaticJoint_EnableSpring(JointId jointId, byte enableSpring) => b2PrismaticJoint_EnableSpringFunction.Pointer(jointId, enableSpring);

    private static class b2PrismaticJoint_EnableSpringFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte, void>)NativeInterop.GetExport("b2PrismaticJoint_EnableSpring");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_EnableSpring", ExactSpelling = true)]
    private static extern void b2PrismaticJoint_EnableSpring(JointId jointId, byte enableSpring);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2PrismaticJoint_IsSpringEnabled(JointId jointId) => b2PrismaticJoint_IsSpringEnabledFunction.Pointer(jointId);

    private static class b2PrismaticJoint_IsSpringEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2PrismaticJoint_IsSpringEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_IsSpringEnabled", ExactSpelling = true)]
    private static extern byte b2PrismaticJoint_IsSpringEnabled(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2PrismaticJoint_SetSpringHertz(JointId jointId, float hertz) => b2PrismaticJoint_SetSpringHertzFunction.Pointer(jointId, hertz);

    private static class b2PrismaticJoint_SetSpringHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2PrismaticJoint_SetSpringHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_SetSpringHertz", ExactSpelling = true)]
    private static extern void b2PrismaticJoint_SetSpringHertz(JointId jointId, float hertz);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PrismaticJoint_GetSpringHertz(JointId jointId) => b2PrismaticJoint_GetSpringHertzFunction.Pointer(jointId);

    private static class b2PrismaticJoint_GetSpringHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetSpringHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetSpringHertz", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetSpringHertz(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2PrismaticJoint_SetSpringDampingRatio(JointId jointId, float dampingRatio) => b2PrismaticJoint_SetSpringDampingRatioFunction.Pointer(jointId, dampingRatio);

    private static class b2PrismaticJoint_SetSpringDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2PrismaticJoint_SetSpringDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_SetSpringDampingRatio", ExactSpelling = true)]
    private static extern void b2PrismaticJoint_SetSpringDampingRatio(JointId jointId, float dampingRatio);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PrismaticJoint_GetSpringDampingRatio(JointId jointId) => b2PrismaticJoint_GetSpringDampingRatioFunction.Pointer(jointId);

    private static class b2PrismaticJoint_GetSpringDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetSpringDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetSpringDampingRatio", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetSpringDampingRatio(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2PrismaticJoint_EnableLimit(JointId jointId, byte enableLimit) => b2PrismaticJoint_EnableLimitFunction.Pointer(jointId, enableLimit);

    private static class b2PrismaticJoint_EnableLimitFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte, void>)NativeInterop.GetExport("b2PrismaticJoint_EnableLimit");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_EnableLimit", ExactSpelling = true)]
    private static extern void b2PrismaticJoint_EnableLimit(JointId jointId, byte enableLimit);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2PrismaticJoint_IsLimitEnabled(JointId jointId) => b2PrismaticJoint_IsLimitEnabledFunction.Pointer(jointId);

    private static class b2PrismaticJoint_IsLimitEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2PrismaticJoint_IsLimitEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_IsLimitEnabled", ExactSpelling = true)]
    private static extern byte b2PrismaticJoint_IsLimitEnabled(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2PrismaticJoint_SetLimits(JointId jointId, float lower, float upper) => b2PrismaticJoint_SetLimitsFunction.Pointer(jointId, lower, upper);

    private static class b2PrismaticJoint_SetLimitsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, float, void>)NativeInterop.GetExport("b2PrismaticJoint_SetLimits");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_SetLimits", ExactSpelling = true)]
    private static extern void b2PrismaticJoint_SetLimits(JointId jointId, float lower, float upper);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PrismaticJoint_GetLowerLimit(JointId jointId) => b2PrismaticJoint_GetLowerLimitFunction.Pointer(jointId);

    private static class b2PrismaticJoint_GetLowerLimitFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetLowerLimit");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetLowerLimit", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetLowerLimit(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PrismaticJoint_GetUpperLimit(JointId jointId) => b2PrismaticJoint_GetUpperLimitFunction.Pointer(jointId);

    private static class b2PrismaticJoint_GetUpperLimitFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetUpperLimit");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetUpperLimit", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetUpperLimit(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2PrismaticJoint_EnableMotor(JointId jointId, byte enableMotor) => b2PrismaticJoint_EnableMotorFunction.Pointer(jointId, enableMotor);

    private static class b2PrismaticJoint_EnableMotorFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte, void>)NativeInterop.GetExport("b2PrismaticJoint_EnableMotor");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_EnableMotor", ExactSpelling = true)]
    private static extern void b2PrismaticJoint_EnableMotor(JointId jointId, byte enableMotor);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2PrismaticJoint_IsMotorEnabled(JointId jointId) => b2PrismaticJoint_IsMotorEnabledFunction.Pointer(jointId);

    private static class b2PrismaticJoint_IsMotorEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2PrismaticJoint_IsMotorEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_IsMotorEnabled", ExactSpelling = true)]
    private static extern byte b2PrismaticJoint_IsMotorEnabled(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2PrismaticJoint_SetTargetMotorSpeed(JointId jointId, float motorSpeed) => b2PrismaticJoint_SetTargetMotorSpeedFunction.Pointer(jointId, motorSpeed);

    private static class b2PrismaticJoint_SetTargetMotorSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2PrismaticJoint_SetTargetMotorSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_SetTargetMotorSpeed", ExactSpelling = true)]
    private static extern void b2PrismaticJoint_SetTargetMotorSpeed(JointId jointId, float motorSpeed);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PrismaticJoint_GetTargetMotorSpeed(JointId jointId) => b2PrismaticJoint_GetTargetMotorSpeedFunction.Pointer(jointId);

    private static class b2PrismaticJoint_GetTargetMotorSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetTargetMotorSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetTargetMotorSpeed", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetTargetMotorSpeed(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2PrismaticJoint_SetMaxMotorForce(JointId jointId, float force) => b2PrismaticJoint_SetMaxMotorForceFunction.Pointer(jointId, force);

    private static class b2PrismaticJoint_SetMaxMotorForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2PrismaticJoint_SetMaxMotorForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_SetMaxMotorForce", ExactSpelling = true)]
    private static extern void b2PrismaticJoint_SetMaxMotorForce(JointId jointId, float force);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PrismaticJoint_GetMaxMotorForce(JointId jointId) => b2PrismaticJoint_GetMaxMotorForceFunction.Pointer(jointId);

    private static class b2PrismaticJoint_GetMaxMotorForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetMaxMotorForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetMaxMotorForce", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetMaxMotorForce(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PrismaticJoint_GetCurrentMotorForce(JointId jointId) => b2PrismaticJoint_GetCurrentMotorForceFunction.Pointer(jointId);

    private static class b2PrismaticJoint_GetCurrentMotorForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetCurrentMotorForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetCurrentMotorForce", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetCurrentMotorForce(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PrismaticJoint_GetCurrentTranslation(JointId jointId) => b2PrismaticJoint_GetCurrentTranslationFunction.Pointer(jointId);

    private static class b2PrismaticJoint_GetCurrentTranslationFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetCurrentTranslation");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetCurrentTranslation", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetCurrentTranslation(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PrismaticJoint_GetCurrentSpeed(JointId jointId) => b2PrismaticJoint_GetCurrentSpeedFunction.Pointer(jointId);

    private static class b2PrismaticJoint_GetCurrentSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetCurrentSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetCurrentSpeed", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetCurrentSpeed(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2PrismaticJoint_SetTargetTranslation(JointId jointId, float translation) => b2PrismaticJoint_SetTargetTranslationFunction.Pointer(jointId, translation);

    private static class b2PrismaticJoint_SetTargetTranslationFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2PrismaticJoint_SetTargetTranslation");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_SetTargetTranslation", ExactSpelling = true)]
    private static extern void b2PrismaticJoint_SetTargetTranslation(JointId jointId, float translation);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PrismaticJoint_GetTargetTranslation(JointId jointId) => b2PrismaticJoint_GetTargetTranslationFunction.Pointer(jointId);

    private static class b2PrismaticJoint_GetTargetTranslationFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetTargetTranslation");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetTargetTranslation", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetTargetTranslation(JointId jointId);
#endif
}
