using System.Runtime.InteropServices;

namespace Box2D;

partial class MotorJoint
{
#if NET5_0_OR_GREATER
    private static unsafe void b2MotorJoint_SetLinearOffset(JointId jointId, Vec2 linearOffset) => b2MotorJoint_SetLinearOffsetFunction.Pointer(jointId, linearOffset);

    private static unsafe class b2MotorJoint_SetLinearOffsetFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2, void>)NativeInterop.GetExport("b2MotorJoint_SetLinearOffset");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_SetLinearOffset", ExactSpelling = true)]
    private static extern void b2MotorJoint_SetLinearOffset(JointId jointId, Vec2 linearOffset);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2MotorJoint_GetLinearOffset(JointId jointId) => b2MotorJoint_GetLinearOffsetFunction.Pointer(jointId);

    private static unsafe class b2MotorJoint_GetLinearOffsetFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2>)NativeInterop.GetExport("b2MotorJoint_GetLinearOffset");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_GetLinearOffset", ExactSpelling = true)]
    private static extern Vec2 b2MotorJoint_GetLinearOffset(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MotorJoint_SetAngularOffset(JointId jointId, float angularOffset) => b2MotorJoint_SetAngularOffsetFunction.Pointer(jointId, angularOffset);

    private static unsafe class b2MotorJoint_SetAngularOffsetFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MotorJoint_SetAngularOffset");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_SetAngularOffset", ExactSpelling = true)]
    private static extern void b2MotorJoint_SetAngularOffset(JointId jointId, float angularOffset);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MotorJoint_GetAngularOffset(JointId jointId) => b2MotorJoint_GetAngularOffsetFunction.Pointer(jointId);

    private static unsafe class b2MotorJoint_GetAngularOffsetFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MotorJoint_GetAngularOffset");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_GetAngularOffset", ExactSpelling = true)]
    private static extern float b2MotorJoint_GetAngularOffset(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MotorJoint_SetMaxForce(JointId jointId, float maxForce) => b2MotorJoint_SetMaxForceFunction.Pointer(jointId, maxForce);

    private static unsafe class b2MotorJoint_SetMaxForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MotorJoint_SetMaxForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_SetMaxForce", ExactSpelling = true)]
    private static extern void b2MotorJoint_SetMaxForce(JointId jointId, float maxForce);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MotorJoint_GetMaxForce(JointId jointId) => b2MotorJoint_GetMaxForceFunction.Pointer(jointId);

    private static unsafe class b2MotorJoint_GetMaxForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MotorJoint_GetMaxForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_GetMaxForce", ExactSpelling = true)]
    private static extern float b2MotorJoint_GetMaxForce(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MotorJoint_SetMaxTorque(JointId jointId, float maxTorque) => b2MotorJoint_SetMaxTorqueFunction.Pointer(jointId, maxTorque);

    private static unsafe class b2MotorJoint_SetMaxTorqueFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MotorJoint_SetMaxTorque");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_SetMaxTorque", ExactSpelling = true)]
    private static extern void b2MotorJoint_SetMaxTorque(JointId jointId, float maxTorque);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MotorJoint_GetMaxTorque(JointId jointId) => b2MotorJoint_GetMaxTorqueFunction.Pointer(jointId);

    private static unsafe class b2MotorJoint_GetMaxTorqueFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MotorJoint_GetMaxTorque");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_GetMaxTorque", ExactSpelling = true)]
    private static extern float b2MotorJoint_GetMaxTorque(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MotorJoint_SetCorrectionFactor(JointId jointId, float factor) => b2MotorJoint_SetCorrectionFactorFunction.Pointer(jointId, factor);

    private static unsafe class b2MotorJoint_SetCorrectionFactorFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MotorJoint_SetCorrectionFactor");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_SetCorrectionFactor", ExactSpelling = true)]
    private static extern void b2MotorJoint_SetCorrectionFactor(JointId jointId, float factor);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MotorJoint_GetCorrectionFactor(JointId jointId) => b2MotorJoint_GetCorrectionFactorFunction.Pointer(jointId);

    private static unsafe class b2MotorJoint_GetCorrectionFactorFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MotorJoint_GetCorrectionFactor");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_GetCorrectionFactor", ExactSpelling = true)]
    private static extern float b2MotorJoint_GetCorrectionFactor(JointId jointId);
#endif
}
