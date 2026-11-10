using System.Runtime.InteropServices;

namespace Box2D;

partial class DistanceJoint
{
#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_SetLength(JointId jointId, float length) => b2DistanceJoint_SetLengthFunction.Pointer(jointId, length);

    private static unsafe class b2DistanceJoint_SetLengthFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2DistanceJoint_SetLength");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_SetLength", ExactSpelling = true)]
    private static extern void b2DistanceJoint_SetLength(JointId jointId, float length);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetLength(JointId jointId) => b2DistanceJoint_GetLengthFunction.Pointer(jointId);

    private static unsafe class b2DistanceJoint_GetLengthFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetLength");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetLength", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetLength(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_EnableSpring(JointId jointId, byte enableSpring) => b2DistanceJoint_EnableSpringFunction.Pointer(jointId, enableSpring);

    private static unsafe class b2DistanceJoint_EnableSpringFunction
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

    private static unsafe class b2DistanceJoint_IsSpringEnabledFunction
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

    private static unsafe class b2DistanceJoint_SetSpringHertzFunction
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

    private static unsafe class b2DistanceJoint_GetSpringHertzFunction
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

    private static unsafe class b2DistanceJoint_SetSpringDampingRatioFunction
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

    private static unsafe class b2DistanceJoint_GetSpringDampingRatioFunction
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

    private static unsafe class b2DistanceJoint_EnableLimitFunction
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

    private static unsafe class b2DistanceJoint_IsLimitEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2DistanceJoint_IsLimitEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_IsLimitEnabled", ExactSpelling = true)]
    private static extern byte b2DistanceJoint_IsLimitEnabled(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_SetLengthRange(JointId jointId, float minLength, float maxLength) => b2DistanceJoint_SetLengthRangeFunction.Pointer(jointId, minLength, maxLength);

    private static unsafe class b2DistanceJoint_SetLengthRangeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, float, void>)NativeInterop.GetExport("b2DistanceJoint_SetLengthRange");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_SetLengthRange", ExactSpelling = true)]
    private static extern void b2DistanceJoint_SetLengthRange(JointId jointId, float minLength, float maxLength);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetMinLength(JointId jointId) => b2DistanceJoint_GetMinLengthFunction.Pointer(jointId);

    private static unsafe class b2DistanceJoint_GetMinLengthFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetMinLength");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetMinLength", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetMinLength(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetMaxLength(JointId jointId) => b2DistanceJoint_GetMaxLengthFunction.Pointer(jointId);

    private static unsafe class b2DistanceJoint_GetMaxLengthFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetMaxLength");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetMaxLength", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetMaxLength(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetCurrentLength(JointId jointId) => b2DistanceJoint_GetCurrentLengthFunction.Pointer(jointId);

    private static unsafe class b2DistanceJoint_GetCurrentLengthFunction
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

    private static unsafe class b2DistanceJoint_EnableMotorFunction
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

    private static unsafe class b2DistanceJoint_IsMotorEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2DistanceJoint_IsMotorEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_IsMotorEnabled", ExactSpelling = true)]
    private static extern byte b2DistanceJoint_IsMotorEnabled(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_SetMotorSpeed(JointId jointId, float motorSpeed) => b2DistanceJoint_SetMotorSpeedFunction.Pointer(jointId, motorSpeed);

    private static unsafe class b2DistanceJoint_SetMotorSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2DistanceJoint_SetMotorSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_SetMotorSpeed", ExactSpelling = true)]
    private static extern void b2DistanceJoint_SetMotorSpeed(JointId jointId, float motorSpeed);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetMotorSpeed(JointId jointId) => b2DistanceJoint_GetMotorSpeedFunction.Pointer(jointId);

    private static unsafe class b2DistanceJoint_GetMotorSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetMotorSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetMotorSpeed", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetMotorSpeed(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DistanceJoint_SetMaxMotorForce(JointId jointId, float force) => b2DistanceJoint_SetMaxMotorForceFunction.Pointer(jointId, force);

    private static unsafe class b2DistanceJoint_SetMaxMotorForceFunction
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

    private static unsafe class b2DistanceJoint_GetMaxMotorForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetMaxMotorForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetMaxMotorForce", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetMaxMotorForce(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2DistanceJoint_GetMotorForce(JointId jointId) => b2DistanceJoint_GetMotorForceFunction.Pointer(jointId);

    private static unsafe class b2DistanceJoint_GetMotorForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2DistanceJoint_GetMotorForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DistanceJoint_GetMotorForce", ExactSpelling = true)]
    private static extern float b2DistanceJoint_GetMotorForce(JointId jointId);
#endif
}
