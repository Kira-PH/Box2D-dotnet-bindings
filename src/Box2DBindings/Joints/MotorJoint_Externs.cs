using System.Runtime.InteropServices;
using System;

namespace Box2D;

partial class MotorJoint
{
    private static void b2MotorJoint_SetLinearOffset(JointId joint, Vec2 value) => SetLinearOffsetFor(joint, value);

    private static Vec2 b2MotorJoint_GetLinearOffset(JointId joint) => LocalFrameFor(joint, true).Position;

    private static void b2MotorJoint_SetAngularOffset(JointId joint, float value) => SetAngularOffsetFor(joint, value);

    private static float b2MotorJoint_GetAngularOffset(JointId joint) => -LocalFrameFor(joint, false).Rotation.GetAngle();

    private static void b2MotorJoint_SetMaxForce(JointId joint, float value) => b2MotorJoint_SetMaxSpringForce(joint, value);

    private static float b2MotorJoint_GetMaxForce(JointId joint) => b2MotorJoint_GetMaxSpringForce(joint);

    private static void b2MotorJoint_SetMaxTorque(JointId joint, float value) => b2MotorJoint_SetMaxSpringTorque(joint, value);

    private static float b2MotorJoint_GetMaxTorque(JointId joint) => b2MotorJoint_GetMaxSpringTorque(joint);

    private static void b2MotorJoint_SetCorrectionFactor(JointId joint, float value) => throw new NotSupportedException("Use motor spring hertz and damping ratios.");

    private static float b2MotorJoint_GetCorrectionFactor(JointId joint) => throw new NotSupportedException("Use motor spring hertz and damping ratios.");

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2MotorJoint_GetLinearVelocity(JointId joint) => b2MotorJoint_GetLinearVelocityFunction.Pointer(joint);

    private static class b2MotorJoint_GetLinearVelocityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2>)NativeInterop.GetExport("b2MotorJoint_GetLinearVelocity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_GetLinearVelocity", ExactSpelling = true)]
    private static extern Vec2 b2MotorJoint_GetLinearVelocity(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MotorJoint_SetLinearVelocity(JointId joint, Vec2 value) => b2MotorJoint_SetLinearVelocityFunction.Pointer(joint, value);

    private static class b2MotorJoint_SetLinearVelocityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2, void>)NativeInterop.GetExport("b2MotorJoint_SetLinearVelocity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_SetLinearVelocity", ExactSpelling = true)]
    private static extern void b2MotorJoint_SetLinearVelocity(JointId joint, Vec2 value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MotorJoint_GetAngularVelocity(JointId joint) => b2MotorJoint_GetAngularVelocityFunction.Pointer(joint);

    private static class b2MotorJoint_GetAngularVelocityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MotorJoint_GetAngularVelocity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_GetAngularVelocity", ExactSpelling = true)]
    private static extern float b2MotorJoint_GetAngularVelocity(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MotorJoint_SetAngularVelocity(JointId joint, float value) => b2MotorJoint_SetAngularVelocityFunction.Pointer(joint, value);

    private static class b2MotorJoint_SetAngularVelocityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MotorJoint_SetAngularVelocity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_SetAngularVelocity", ExactSpelling = true)]
    private static extern void b2MotorJoint_SetAngularVelocity(JointId joint, float value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MotorJoint_GetMaxVelocityForce(JointId joint) => b2MotorJoint_GetMaxVelocityForceFunction.Pointer(joint);

    private static class b2MotorJoint_GetMaxVelocityForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MotorJoint_GetMaxVelocityForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_GetMaxVelocityForce", ExactSpelling = true)]
    private static extern float b2MotorJoint_GetMaxVelocityForce(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MotorJoint_SetMaxVelocityForce(JointId joint, float value) => b2MotorJoint_SetMaxVelocityForceFunction.Pointer(joint, value);

    private static class b2MotorJoint_SetMaxVelocityForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MotorJoint_SetMaxVelocityForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_SetMaxVelocityForce", ExactSpelling = true)]
    private static extern void b2MotorJoint_SetMaxVelocityForce(JointId joint, float value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MotorJoint_GetMaxVelocityTorque(JointId joint) => b2MotorJoint_GetMaxVelocityTorqueFunction.Pointer(joint);

    private static class b2MotorJoint_GetMaxVelocityTorqueFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MotorJoint_GetMaxVelocityTorque");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_GetMaxVelocityTorque", ExactSpelling = true)]
    private static extern float b2MotorJoint_GetMaxVelocityTorque(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MotorJoint_SetMaxVelocityTorque(JointId joint, float value) => b2MotorJoint_SetMaxVelocityTorqueFunction.Pointer(joint, value);

    private static class b2MotorJoint_SetMaxVelocityTorqueFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MotorJoint_SetMaxVelocityTorque");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_SetMaxVelocityTorque", ExactSpelling = true)]
    private static extern void b2MotorJoint_SetMaxVelocityTorque(JointId joint, float value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MotorJoint_GetLinearHertz(JointId joint) => b2MotorJoint_GetLinearHertzFunction.Pointer(joint);

    private static class b2MotorJoint_GetLinearHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MotorJoint_GetLinearHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_GetLinearHertz", ExactSpelling = true)]
    private static extern float b2MotorJoint_GetLinearHertz(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MotorJoint_SetLinearHertz(JointId joint, float value) => b2MotorJoint_SetLinearHertzFunction.Pointer(joint, value);

    private static class b2MotorJoint_SetLinearHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MotorJoint_SetLinearHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_SetLinearHertz", ExactSpelling = true)]
    private static extern void b2MotorJoint_SetLinearHertz(JointId joint, float value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MotorJoint_GetAngularHertz(JointId joint) => b2MotorJoint_GetAngularHertzFunction.Pointer(joint);

    private static class b2MotorJoint_GetAngularHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MotorJoint_GetAngularHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_GetAngularHertz", ExactSpelling = true)]
    private static extern float b2MotorJoint_GetAngularHertz(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MotorJoint_SetAngularHertz(JointId joint, float value) => b2MotorJoint_SetAngularHertzFunction.Pointer(joint, value);

    private static class b2MotorJoint_SetAngularHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MotorJoint_SetAngularHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_SetAngularHertz", ExactSpelling = true)]
    private static extern void b2MotorJoint_SetAngularHertz(JointId joint, float value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MotorJoint_GetLinearDampingRatio(JointId joint) => b2MotorJoint_GetLinearDampingRatioFunction.Pointer(joint);

    private static class b2MotorJoint_GetLinearDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MotorJoint_GetLinearDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_GetLinearDampingRatio", ExactSpelling = true)]
    private static extern float b2MotorJoint_GetLinearDampingRatio(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MotorJoint_SetLinearDampingRatio(JointId joint, float value) => b2MotorJoint_SetLinearDampingRatioFunction.Pointer(joint, value);

    private static class b2MotorJoint_SetLinearDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MotorJoint_SetLinearDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_SetLinearDampingRatio", ExactSpelling = true)]
    private static extern void b2MotorJoint_SetLinearDampingRatio(JointId joint, float value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MotorJoint_GetAngularDampingRatio(JointId joint) => b2MotorJoint_GetAngularDampingRatioFunction.Pointer(joint);

    private static class b2MotorJoint_GetAngularDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MotorJoint_GetAngularDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_GetAngularDampingRatio", ExactSpelling = true)]
    private static extern float b2MotorJoint_GetAngularDampingRatio(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MotorJoint_SetAngularDampingRatio(JointId joint, float value) => b2MotorJoint_SetAngularDampingRatioFunction.Pointer(joint, value);

    private static class b2MotorJoint_SetAngularDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MotorJoint_SetAngularDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_SetAngularDampingRatio", ExactSpelling = true)]
    private static extern void b2MotorJoint_SetAngularDampingRatio(JointId joint, float value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MotorJoint_GetMaxSpringForce(JointId joint) => b2MotorJoint_GetMaxSpringForceFunction.Pointer(joint);

    private static class b2MotorJoint_GetMaxSpringForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MotorJoint_GetMaxSpringForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_GetMaxSpringForce", ExactSpelling = true)]
    private static extern float b2MotorJoint_GetMaxSpringForce(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MotorJoint_SetMaxSpringForce(JointId joint, float value) => b2MotorJoint_SetMaxSpringForceFunction.Pointer(joint, value);

    private static class b2MotorJoint_SetMaxSpringForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MotorJoint_SetMaxSpringForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_SetMaxSpringForce", ExactSpelling = true)]
    private static extern void b2MotorJoint_SetMaxSpringForce(JointId joint, float value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MotorJoint_GetMaxSpringTorque(JointId joint) => b2MotorJoint_GetMaxSpringTorqueFunction.Pointer(joint);

    private static class b2MotorJoint_GetMaxSpringTorqueFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MotorJoint_GetMaxSpringTorque");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_GetMaxSpringTorque", ExactSpelling = true)]
    private static extern float b2MotorJoint_GetMaxSpringTorque(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MotorJoint_SetMaxSpringTorque(JointId joint, float value) => b2MotorJoint_SetMaxSpringTorqueFunction.Pointer(joint, value);

    private static class b2MotorJoint_SetMaxSpringTorqueFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MotorJoint_SetMaxSpringTorque");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MotorJoint_SetMaxSpringTorque", ExactSpelling = true)]
    private static extern void b2MotorJoint_SetMaxSpringTorque(JointId joint, float value);
#endif
    private static Transform LocalFrameFor(JointId joint, bool first) => first ? b2Joint_GetLocalFrameA(joint) : b2Joint_GetLocalFrameB(joint);
    private static void SetLinearOffsetFor(JointId joint, Vec2 value)
    {
        var frame = b2Joint_GetLocalFrameA(joint); frame.Position = value; b2Joint_SetLocalFrameA(joint, frame);
    }
    private static void SetAngularOffsetFor(JointId joint, float value)
    {
        var frame = b2Joint_GetLocalFrameB(joint); frame.Rotation = new Rotation(-value); b2Joint_SetLocalFrameB(joint, frame);
    }
}
