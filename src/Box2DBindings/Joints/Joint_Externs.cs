using System.Runtime.InteropServices;

namespace Box2D;

partial class Joint
{
#if NET5_0_OR_GREATER
    private static unsafe void b2DestroyJoint(JointId jointId) => b2DestroyJointFunction.Pointer(jointId);

    private static unsafe class b2DestroyJointFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, void>)NativeInterop.GetExport("b2DestroyJoint");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DestroyJoint", ExactSpelling = true)]
    private static extern void b2DestroyJoint(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Joint_IsValid(JointId jointId) => b2Joint_IsValidFunction.Pointer(jointId);

    private static unsafe class b2Joint_IsValidFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2Joint_IsValid");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_IsValid", ExactSpelling = true)]
    private static extern byte b2Joint_IsValid(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe JointType b2Joint_GetType(JointId jointId) => b2Joint_GetTypeFunction.Pointer(jointId);

    private static unsafe class b2Joint_GetTypeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, JointType> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, JointType>)NativeInterop.GetExport("b2Joint_GetType");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetType", ExactSpelling = true)]
    private static extern JointType b2Joint_GetType(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Body b2Joint_GetBodyA(JointId jointId) => b2Joint_GetBodyAFunction.Pointer(jointId);

    private static unsafe class b2Joint_GetBodyAFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Body> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Body>)NativeInterop.GetExport("b2Joint_GetBodyA");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetBodyA", ExactSpelling = true)]
    private static extern Body b2Joint_GetBodyA(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Body b2Joint_GetBodyB(JointId jointId) => b2Joint_GetBodyBFunction.Pointer(jointId);

    private static unsafe class b2Joint_GetBodyBFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Body> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Body>)NativeInterop.GetExport("b2Joint_GetBodyB");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetBodyB", ExactSpelling = true)]
    private static extern Body b2Joint_GetBodyB(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe WorldId b2Joint_GetWorld(JointId jointId) => b2Joint_GetWorldFunction.Pointer(jointId);

    private static unsafe class b2Joint_GetWorldFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, WorldId> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, WorldId>)NativeInterop.GetExport("b2Joint_GetWorld");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetWorld", ExactSpelling = true)]
    private static extern WorldId b2Joint_GetWorld(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2Joint_GetLocalAnchorA(JointId jointId) => b2Joint_GetLocalAnchorAFunction.Pointer(jointId);

    private static unsafe class b2Joint_GetLocalAnchorAFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2>)NativeInterop.GetExport("b2Joint_GetLocalAnchorA");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetLocalAnchorA", ExactSpelling = true)]
    private static extern Vec2 b2Joint_GetLocalAnchorA(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2Joint_GetLocalAnchorB(JointId jointId) => b2Joint_GetLocalAnchorBFunction.Pointer(jointId);

    private static unsafe class b2Joint_GetLocalAnchorBFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2>)NativeInterop.GetExport("b2Joint_GetLocalAnchorB");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetLocalAnchorB", ExactSpelling = true)]
    private static extern Vec2 b2Joint_GetLocalAnchorB(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Joint_SetCollideConnected(JointId jointId, byte shouldCollide) => b2Joint_SetCollideConnectedFunction.Pointer(jointId, shouldCollide);

    private static unsafe class b2Joint_SetCollideConnectedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte, void>)NativeInterop.GetExport("b2Joint_SetCollideConnected");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_SetCollideConnected", ExactSpelling = true)]
    private static extern void b2Joint_SetCollideConnected(JointId jointId, byte shouldCollide);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Joint_GetCollideConnected(JointId jointId) => b2Joint_GetCollideConnectedFunction.Pointer(jointId);

    private static unsafe class b2Joint_GetCollideConnectedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2Joint_GetCollideConnected");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetCollideConnected", ExactSpelling = true)]
    private static extern byte b2Joint_GetCollideConnected(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Joint_SetUserData(JointId jointId, nint userData) => b2Joint_SetUserDataFunction.Pointer(jointId, userData);

    private static unsafe class b2Joint_SetUserDataFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, nint, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, nint, void>)NativeInterop.GetExport("b2Joint_SetUserData");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_SetUserData", ExactSpelling = true)]
    private static extern void b2Joint_SetUserData(JointId jointId, nint userData);
#endif

#if NET5_0_OR_GREATER
    private static unsafe nint b2Joint_GetUserData(JointId jointId) => b2Joint_GetUserDataFunction.Pointer(jointId);

    private static unsafe class b2Joint_GetUserDataFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, nint> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, nint>)NativeInterop.GetExport("b2Joint_GetUserData");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetUserData", ExactSpelling = true)]
    private static extern nint b2Joint_GetUserData(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Joint_WakeBodies(JointId jointId) => b2Joint_WakeBodiesFunction.Pointer(jointId);

    private static unsafe class b2Joint_WakeBodiesFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, void>)NativeInterop.GetExport("b2Joint_WakeBodies");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_WakeBodies", ExactSpelling = true)]
    private static extern void b2Joint_WakeBodies(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2Joint_GetConstraintForce(JointId jointId) => b2Joint_GetConstraintForceFunction.Pointer(jointId);

    private static unsafe class b2Joint_GetConstraintForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2>)NativeInterop.GetExport("b2Joint_GetConstraintForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetConstraintForce", ExactSpelling = true)]
    private static extern Vec2 b2Joint_GetConstraintForce(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Joint_GetConstraintTorque(JointId jointId) => b2Joint_GetConstraintTorqueFunction.Pointer(jointId);

    private static unsafe class b2Joint_GetConstraintTorqueFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2Joint_GetConstraintTorque");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetConstraintTorque", ExactSpelling = true)]
    private static extern float b2Joint_GetConstraintTorque(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Joint_SetLocalAnchorA(JointId jointId, Vec2 localAnchor) => b2Joint_SetLocalAnchorAFunction.Pointer(jointId, localAnchor);

    private static unsafe class b2Joint_SetLocalAnchorAFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2, void>)NativeInterop.GetExport("b2Joint_SetLocalAnchorA");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_SetLocalAnchorA", ExactSpelling = true)]
    private static extern void b2Joint_SetLocalAnchorA(JointId jointId, Vec2 localAnchor);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Joint_SetLocalAnchorB(JointId jointId, Vec2 localAnchor) => b2Joint_SetLocalAnchorBFunction.Pointer(jointId, localAnchor);

    private static unsafe class b2Joint_SetLocalAnchorBFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2, void>)NativeInterop.GetExport("b2Joint_SetLocalAnchorB");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_SetLocalAnchorB", ExactSpelling = true)]
    private static extern void b2Joint_SetLocalAnchorB(JointId jointId, Vec2 localAnchor);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Joint_GetReferenceAngle(JointId jointId) => b2Joint_GetReferenceAngleFunction.Pointer(jointId);

    private static unsafe class b2Joint_GetReferenceAngleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2Joint_GetReferenceAngle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetReferenceAngle", ExactSpelling = true)]
    private static extern float b2Joint_GetReferenceAngle(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Joint_SetReferenceAngle(JointId jointId, float angleInRadians) => b2Joint_SetReferenceAngleFunction.Pointer(jointId, angleInRadians);

    private static unsafe class b2Joint_SetReferenceAngleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2Joint_SetReferenceAngle");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_SetReferenceAngle", ExactSpelling = true)]
    private static extern void b2Joint_SetReferenceAngle(JointId jointId, float angleInRadians);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Joint_SetLocalAxisA(JointId jointId, Vec2 localAxis) => b2Joint_SetLocalAxisAFunction.Pointer(jointId, localAxis);

    private static unsafe class b2Joint_SetLocalAxisAFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2, void>)NativeInterop.GetExport("b2Joint_SetLocalAxisA");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_SetLocalAxisA", ExactSpelling = true)]
    private static extern void b2Joint_SetLocalAxisA(JointId jointId, Vec2 localAxis);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2Joint_GetLocalAxisA(JointId jointId) => b2Joint_GetLocalAxisAFunction.Pointer(jointId);

    private static unsafe class b2Joint_GetLocalAxisAFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2>)NativeInterop.GetExport("b2Joint_GetLocalAxisA");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetLocalAxisA", ExactSpelling = true)]
    private static extern Vec2 b2Joint_GetLocalAxisA(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Joint_GetLinearSeparation(JointId jointId) => b2Joint_GetLinearSeparationFunction.Pointer(jointId);

    private static unsafe class b2Joint_GetLinearSeparationFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2Joint_GetLinearSeparation");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetLinearSeparation", ExactSpelling = true)]
    private static extern float b2Joint_GetLinearSeparation(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Joint_GetAngularSeparation(JointId jointId) => b2Joint_GetAngularSeparationFunction.Pointer(jointId);

    private static unsafe class b2Joint_GetAngularSeparationFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2Joint_GetAngularSeparation");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetAngularSeparation", ExactSpelling = true)]
    private static extern float b2Joint_GetAngularSeparation(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Joint_SetConstraintTuning(JointId jointId, float linearTuning, float angularTuning) => b2Joint_SetConstraintTuningFunction.Pointer(jointId, linearTuning, angularTuning);

    private static unsafe class b2Joint_SetConstraintTuningFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, float, void>)NativeInterop.GetExport("b2Joint_SetConstraintTuning");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_SetConstraintTuning", ExactSpelling = true)]
    private static extern void b2Joint_SetConstraintTuning(JointId jointId, float linearTuning, float angularTuning);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Joint_GetConstraintTuning(JointId jointId, out float linearTuning, out float angularTuning) => b2Joint_GetConstraintTuningFunction.Pointer(jointId, out linearTuning, out angularTuning);

    private static unsafe class b2Joint_GetConstraintTuningFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, out float, out float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, out float, out float, void>)NativeInterop.GetExport("b2Joint_GetConstraintTuning");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetConstraintTuning", ExactSpelling = true)]
    private static extern void b2Joint_GetConstraintTuning(JointId jointId, out float linearTuning, out float angularTuning);
#endif
}
