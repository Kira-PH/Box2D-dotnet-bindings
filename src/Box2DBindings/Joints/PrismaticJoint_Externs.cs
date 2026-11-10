using System.Runtime.InteropServices;

namespace Box2D;

partial class PrismaticJoint
{
#if NET5_0_OR_GREATER
    private static unsafe void b2PrismaticJoint_EnableSpring(JointId jointId, byte enableSpring) => b2PrismaticJoint_EnableSpringFunction.Pointer(jointId, enableSpring);

    private static unsafe class b2PrismaticJoint_EnableSpringFunction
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

    private static unsafe class b2PrismaticJoint_IsSpringEnabledFunction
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

    private static unsafe class b2PrismaticJoint_SetSpringHertzFunction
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

    private static unsafe class b2PrismaticJoint_GetSpringHertzFunction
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

    private static unsafe class b2PrismaticJoint_SetSpringDampingRatioFunction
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

    private static unsafe class b2PrismaticJoint_GetSpringDampingRatioFunction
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

    private static unsafe class b2PrismaticJoint_EnableLimitFunction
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

    private static unsafe class b2PrismaticJoint_IsLimitEnabledFunction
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

    private static unsafe class b2PrismaticJoint_SetLimitsFunction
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

    private static unsafe class b2PrismaticJoint_GetLowerLimitFunction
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

    private static unsafe class b2PrismaticJoint_GetUpperLimitFunction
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

    private static unsafe class b2PrismaticJoint_EnableMotorFunction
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

    private static unsafe class b2PrismaticJoint_IsMotorEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2PrismaticJoint_IsMotorEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_IsMotorEnabled", ExactSpelling = true)]
    private static extern byte b2PrismaticJoint_IsMotorEnabled(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2PrismaticJoint_SetMotorSpeed(JointId jointId, float motorSpeed) => b2PrismaticJoint_SetMotorSpeedFunction.Pointer(jointId, motorSpeed);

    private static unsafe class b2PrismaticJoint_SetMotorSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2PrismaticJoint_SetMotorSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_SetMotorSpeed", ExactSpelling = true)]
    private static extern void b2PrismaticJoint_SetMotorSpeed(JointId jointId, float motorSpeed);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PrismaticJoint_GetMotorSpeed(JointId jointId) => b2PrismaticJoint_GetMotorSpeedFunction.Pointer(jointId);

    private static unsafe class b2PrismaticJoint_GetMotorSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetMotorSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetMotorSpeed", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetMotorSpeed(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2PrismaticJoint_SetMaxMotorForce(JointId jointId, float force) => b2PrismaticJoint_SetMaxMotorForceFunction.Pointer(jointId, force);

    private static unsafe class b2PrismaticJoint_SetMaxMotorForceFunction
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

    private static unsafe class b2PrismaticJoint_GetMaxMotorForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetMaxMotorForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetMaxMotorForce", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetMaxMotorForce(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PrismaticJoint_GetMotorForce(JointId jointId) => b2PrismaticJoint_GetMotorForceFunction.Pointer(jointId);

    private static unsafe class b2PrismaticJoint_GetMotorForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetMotorForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetMotorForce", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetMotorForce(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PrismaticJoint_GetTranslation(JointId jointId) => b2PrismaticJoint_GetTranslationFunction.Pointer(jointId);

    private static unsafe class b2PrismaticJoint_GetTranslationFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetTranslation");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetTranslation", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetTranslation(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PrismaticJoint_GetSpeed(JointId jointId) => b2PrismaticJoint_GetSpeedFunction.Pointer(jointId);

    private static unsafe class b2PrismaticJoint_GetSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetSpeed", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetSpeed(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2PrismaticJoint_SetTargetTranslation(JointId jointId, float translation) => b2PrismaticJoint_SetTargetTranslationFunction.Pointer(jointId, translation);

    private static unsafe class b2PrismaticJoint_SetTargetTranslationFunction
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

    private static unsafe class b2PrismaticJoint_GetTargetTranslationFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PrismaticJoint_GetTargetTranslation");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PrismaticJoint_GetTargetTranslation", ExactSpelling = true)]
    private static extern float b2PrismaticJoint_GetTargetTranslation(JointId jointId);
#endif
}
