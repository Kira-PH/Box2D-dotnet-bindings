using System.Runtime.InteropServices;
namespace Box2D;

/// <summary>
/// Spring-like joint that supports a mover along a contact normal.
/// </summary>
/// <remarks>
/// <para>The pogo is typically recreated each frame. Save <see cref="Impulse"/> and <see cref="CurrentSpeed"/> and provide the appropriate state to the next <see cref="PogoJointDef"/> using <see cref="PogoJointDef.Impulse"/> and <see cref="PogoJointDef.Velocity"/>.</para>
/// </remarks>
public sealed class PogoJoint : Joint
{
    internal PogoJoint(JointId id) : base(id) { }
    /// <summary>
    /// Get the rest length of this pogo joint
    /// </summary>
    public float RestLength { get => b2PogoJoint_GetRestLength(id); set => b2PogoJoint_SetRestLength(id, value); }
    /// <summary>
    /// Get the spring Hertz
    /// </summary>
    /// <remarks>
    /// <para>Set the spring stiffness in Hertz</para>
    /// </remarks>
    public float SpringHertz { get => b2PogoJoint_GetSpringHertz(id); set => b2PogoJoint_SetSpringHertz(id, value); }
    /// <summary>
    /// Get the spring damping ratio
    /// </summary>
    /// <remarks>
    /// <para>Set the spring damping ratio, non-dimensional</para>
    /// </remarks>
    public float SpringDampingRatio { get => b2PogoJoint_GetSpringDampingRatio(id); set => b2PogoJoint_SetSpringDampingRatio(id, value); }
    /// <summary>
    /// Get the current length of this pogo.
    /// </summary>
    public float CurrentLength { get => b2PogoJoint_GetCurrentLength(id); }
    /// <summary>
    /// Get the internal pogo velocity.
    /// </summary>
    public float CurrentSpeed { get => b2PogoJoint_GetCurrentSpeed(id); }
    /// <summary>
    /// Get the internal pogo impulse.
    /// </summary>
    public float Impulse { get => b2PogoJoint_GetImpulse(id); }
#if NET5_0_OR_GREATER
    private static unsafe float b2PogoJoint_GetRestLength(JointId joint) => b2PogoJoint_GetRestLengthFunction.Pointer(joint);

    private static class b2PogoJoint_GetRestLengthFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PogoJoint_GetRestLength");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PogoJoint_GetRestLength", ExactSpelling = true)]
    private static extern float b2PogoJoint_GetRestLength(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2PogoJoint_SetRestLength(JointId joint, float value) => b2PogoJoint_SetRestLengthFunction.Pointer(joint, value);

    private static class b2PogoJoint_SetRestLengthFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2PogoJoint_SetRestLength");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PogoJoint_SetRestLength", ExactSpelling = true)]
    private static extern void b2PogoJoint_SetRestLength(JointId joint, float value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PogoJoint_GetSpringHertz(JointId joint) => b2PogoJoint_GetSpringHertzFunction.Pointer(joint);

    private static class b2PogoJoint_GetSpringHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PogoJoint_GetSpringHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PogoJoint_GetSpringHertz", ExactSpelling = true)]
    private static extern float b2PogoJoint_GetSpringHertz(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2PogoJoint_SetSpringHertz(JointId joint, float value) => b2PogoJoint_SetSpringHertzFunction.Pointer(joint, value);

    private static class b2PogoJoint_SetSpringHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2PogoJoint_SetSpringHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PogoJoint_SetSpringHertz", ExactSpelling = true)]
    private static extern void b2PogoJoint_SetSpringHertz(JointId joint, float value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PogoJoint_GetSpringDampingRatio(JointId joint) => b2PogoJoint_GetSpringDampingRatioFunction.Pointer(joint);

    private static class b2PogoJoint_GetSpringDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PogoJoint_GetSpringDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PogoJoint_GetSpringDampingRatio", ExactSpelling = true)]
    private static extern float b2PogoJoint_GetSpringDampingRatio(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2PogoJoint_SetSpringDampingRatio(JointId joint, float value) => b2PogoJoint_SetSpringDampingRatioFunction.Pointer(joint, value);

    private static class b2PogoJoint_SetSpringDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2PogoJoint_SetSpringDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PogoJoint_SetSpringDampingRatio", ExactSpelling = true)]
    private static extern void b2PogoJoint_SetSpringDampingRatio(JointId joint, float value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PogoJoint_GetCurrentLength(JointId joint) => b2PogoJoint_GetCurrentLengthFunction.Pointer(joint);

    private static class b2PogoJoint_GetCurrentLengthFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PogoJoint_GetCurrentLength");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PogoJoint_GetCurrentLength", ExactSpelling = true)]
    private static extern float b2PogoJoint_GetCurrentLength(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PogoJoint_GetCurrentSpeed(JointId joint) => b2PogoJoint_GetCurrentSpeedFunction.Pointer(joint);

    private static class b2PogoJoint_GetCurrentSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PogoJoint_GetCurrentSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PogoJoint_GetCurrentSpeed", ExactSpelling = true)]
    private static extern float b2PogoJoint_GetCurrentSpeed(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2PogoJoint_GetImpulse(JointId joint) => b2PogoJoint_GetImpulseFunction.Pointer(joint);

    private static class b2PogoJoint_GetImpulseFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2PogoJoint_GetImpulse");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2PogoJoint_GetImpulse", ExactSpelling = true)]
    private static extern float b2PogoJoint_GetImpulse(JointId joint);
#endif
}
