using System.Runtime.InteropServices;
using System;

namespace Box2D;

partial class Joint
{
#if NET5_0_OR_GREATER
    private static unsafe void b2DestroyJoint(JointId jointId) => b2DestroyJointFunction.Pointer(jointId);

    private static class b2DestroyJointFunction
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

    private static class b2Joint_IsValidFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, byte>)NativeInterop.GetExport("b2Joint_IsValid");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_IsValid", ExactSpelling = true)]
    private static extern byte b2Joint_IsValid(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2Joint_GetType(JointId joint) => b2Joint_GetTypeFunction.Pointer(joint);

    private static class b2Joint_GetTypeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, int> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, int>)NativeInterop.GetExport("b2Joint_GetType");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetType", ExactSpelling = true)]
    private static extern int b2Joint_GetType(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Body b2Joint_GetBodyA(JointId jointId) => b2Joint_GetBodyAFunction.Pointer(jointId);

    private static class b2Joint_GetBodyAFunction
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

    private static class b2Joint_GetBodyBFunction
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

    private static class b2Joint_GetWorldFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, WorldId> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, WorldId>)NativeInterop.GetExport("b2Joint_GetWorld");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetWorld", ExactSpelling = true)]
    private static extern WorldId b2Joint_GetWorld(JointId jointId);
#endif

    private static Vec2 b2Joint_GetLocalAnchorA(JointId joint) => b2Joint_GetLocalFrameA(joint).Position;

    private static Vec2 b2Joint_GetLocalAnchorB(JointId joint) => b2Joint_GetLocalFrameB(joint).Position;

#if NET5_0_OR_GREATER
    private static unsafe void b2Joint_SetCollideConnected(JointId jointId, byte shouldCollide) => b2Joint_SetCollideConnectedFunction.Pointer(jointId, shouldCollide);

    private static class b2Joint_SetCollideConnectedFunction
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

    private static class b2Joint_GetCollideConnectedFunction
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

    private static class b2Joint_SetUserDataFunction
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

    private static class b2Joint_GetUserDataFunction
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

    private static class b2Joint_WakeBodiesFunction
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

    private static class b2Joint_GetConstraintForceFunction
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

    private static class b2Joint_GetConstraintTorqueFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2Joint_GetConstraintTorque");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetConstraintTorque", ExactSpelling = true)]
    private static extern float b2Joint_GetConstraintTorque(JointId jointId);
#endif

    private static void b2Joint_SetLocalAnchorA(JointId joint, Vec2 anchor)
    {
        var frame = b2Joint_GetLocalFrameA(joint); frame.Position = anchor;
        b2Joint_SetLocalFrameA(joint, frame);
    }

    private static void b2Joint_SetLocalAnchorB(JointId joint, Vec2 anchor)
    {
        var frame = b2Joint_GetLocalFrameB(joint); frame.Position = anchor;
        b2Joint_SetLocalFrameB(joint, frame);
    }

    private static float b2Joint_GetReferenceAngle(JointId joint) => b2Joint_GetLocalFrameA(joint).Rotation.GetAngle() - b2Joint_GetLocalFrameB(joint).Rotation.GetAngle();

    private static void b2Joint_SetReferenceAngle(JointId joint, float angle)
    {
        var frame = b2Joint_GetLocalFrameB(joint);
        frame.Rotation = new Rotation(b2Joint_GetLocalFrameA(joint).Rotation.GetAngle() - angle);
        b2Joint_SetLocalFrameB(joint, frame);
    }

    private static void b2Joint_SetLocalAxisA(JointId joint, Vec2 axis)
    {
        var a = b2Joint_GetLocalFrameA(joint); var b = b2Joint_GetLocalFrameB(joint);
        float delta = MathF.Atan2(axis.Y, axis.X) - a.Rotation.GetAngle();
        a.Rotation = new Rotation(a.Rotation.GetAngle() + delta); b.Rotation = new Rotation(b.Rotation.GetAngle() + delta);
        b2Joint_SetLocalFrameA(joint, a); b2Joint_SetLocalFrameB(joint, b);
    }

    private static Vec2 b2Joint_GetLocalAxisA(JointId joint) => Rotate(b2Joint_GetLocalFrameA(joint).Rotation, Vec2.UnitX);

#if NET5_0_OR_GREATER
    private static unsafe float b2Joint_GetLinearSeparation(JointId jointId) => b2Joint_GetLinearSeparationFunction.Pointer(jointId);

    private static class b2Joint_GetLinearSeparationFunction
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

    private static class b2Joint_GetAngularSeparationFunction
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

    private static class b2Joint_SetConstraintTuningFunction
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

    private static class b2Joint_GetConstraintTuningFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, out float, out float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, out float, out float, void>)NativeInterop.GetExport("b2Joint_GetConstraintTuning");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetConstraintTuning", ExactSpelling = true)]
    private static extern void b2Joint_GetConstraintTuning(JointId jointId, out float linearTuning, out float angularTuning);
#endif

#if NET5_0_OR_GREATER
    internal static unsafe Transform b2Joint_GetLocalFrameA(JointId joint) => b2Joint_GetLocalFrameAFunction.Pointer(joint);

    private static class b2Joint_GetLocalFrameAFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Transform> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Transform>)NativeInterop.GetExport("b2Joint_GetLocalFrameA");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetLocalFrameA", ExactSpelling = true)]
    internal static extern Transform b2Joint_GetLocalFrameA(JointId joint);
#endif

#if NET5_0_OR_GREATER
    internal static unsafe void b2Joint_SetLocalFrameA(JointId joint, Transform frame) => b2Joint_SetLocalFrameAFunction.Pointer(joint, frame);

    private static class b2Joint_SetLocalFrameAFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Transform, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Transform, void>)NativeInterop.GetExport("b2Joint_SetLocalFrameA");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_SetLocalFrameA", ExactSpelling = true)]
    internal static extern void b2Joint_SetLocalFrameA(JointId joint, Transform frame);
#endif

#if NET5_0_OR_GREATER
    internal static unsafe Transform b2Joint_GetLocalFrameB(JointId joint) => b2Joint_GetLocalFrameBFunction.Pointer(joint);

    private static class b2Joint_GetLocalFrameBFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Transform> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Transform>)NativeInterop.GetExport("b2Joint_GetLocalFrameB");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetLocalFrameB", ExactSpelling = true)]
    internal static extern Transform b2Joint_GetLocalFrameB(JointId joint);
#endif

#if NET5_0_OR_GREATER
    internal static unsafe void b2Joint_SetLocalFrameB(JointId joint, Transform frame) => b2Joint_SetLocalFrameBFunction.Pointer(joint, frame);

    private static class b2Joint_SetLocalFrameBFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Transform, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Transform, void>)NativeInterop.GetExport("b2Joint_SetLocalFrameB");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_SetLocalFrameB", ExactSpelling = true)]
    internal static extern void b2Joint_SetLocalFrameB(JointId joint, Transform frame);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Joint_GetForceThreshold(JointId joint) => b2Joint_GetForceThresholdFunction.Pointer(joint);

    private static class b2Joint_GetForceThresholdFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2Joint_GetForceThreshold");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetForceThreshold", ExactSpelling = true)]
    private static extern float b2Joint_GetForceThreshold(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Joint_SetForceThreshold(JointId joint, float value) => b2Joint_SetForceThresholdFunction.Pointer(joint, value);

    private static class b2Joint_SetForceThresholdFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2Joint_SetForceThreshold");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_SetForceThreshold", ExactSpelling = true)]
    private static extern void b2Joint_SetForceThreshold(JointId joint, float value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Joint_GetTorqueThreshold(JointId joint) => b2Joint_GetTorqueThresholdFunction.Pointer(joint);

    private static class b2Joint_GetTorqueThresholdFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2Joint_GetTorqueThreshold");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_GetTorqueThreshold", ExactSpelling = true)]
    private static extern float b2Joint_GetTorqueThreshold(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Joint_SetTorqueThreshold(JointId joint, float value) => b2Joint_SetTorqueThresholdFunction.Pointer(joint, value);

    private static class b2Joint_SetTorqueThresholdFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2Joint_SetTorqueThreshold");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Joint_SetTorqueThreshold", ExactSpelling = true)]
    private static extern void b2Joint_SetTorqueThreshold(JointId joint, float value);
#endif
    private static JointType GetManagedJointType(JointId joint) => b2Joint_GetType(joint) switch
    {
        0 => JointType.Distance, 1 => JointType.Filter, 2 => JointType.Motor,
        3 => JointType.Mover, 4 => JointType.Pogo, 5 => JointType.Prismatic,
        6 => JointType.Revolute, 7 => JointType.Weld, 8 => JointType.Wheel,
        _ => throw new NotSupportedException("Unknown native joint type.")
    };
}
