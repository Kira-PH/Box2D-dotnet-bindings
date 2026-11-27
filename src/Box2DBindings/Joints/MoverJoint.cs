using System.Runtime.InteropServices;
namespace Box2D;

/// <summary>
/// <see cref="Joint"/> that drives a dynamic character mover with independent x- and y-velocity commands.
/// </summary>
/// <remarks>
/// <para>Rotation is not controlled. Velocity targets usually use meters per second and component force limits use newtons.</para>
/// </remarks>
public sealed class MoverJoint : Joint
{
    internal MoverJoint(JointId id) : base(id) { }
    /// <summary>
    /// Desired relative linear velocity, usually in meters per second.
    /// </summary>
    public Vec2 LinearVelocity { get => b2MoverJoint_GetLinearVelocity(id); set => b2MoverJoint_SetLinearVelocity(id, value); }
    /// <summary>
    /// Get this joint's maximum force, usually in newtons
    /// </summary>
    public Vec2 MaxVelocityForce { get => b2MoverJoint_GetMaxVelocityForce(id); set => b2MoverJoint_SetMaxVelocityForce(id, value); }
#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2MoverJoint_GetLinearVelocity(JointId joint) => b2MoverJoint_GetLinearVelocityFunction.Pointer(joint);

    private static class b2MoverJoint_GetLinearVelocityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2>)NativeInterop.GetExport("b2MoverJoint_GetLinearVelocity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MoverJoint_GetLinearVelocity", ExactSpelling = true)]
    private static extern Vec2 b2MoverJoint_GetLinearVelocity(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MoverJoint_SetLinearVelocity(JointId joint, Vec2 value) => b2MoverJoint_SetLinearVelocityFunction.Pointer(joint, value);

    private static class b2MoverJoint_SetLinearVelocityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2, void>)NativeInterop.GetExport("b2MoverJoint_SetLinearVelocity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MoverJoint_SetLinearVelocity", ExactSpelling = true)]
    private static extern void b2MoverJoint_SetLinearVelocity(JointId joint, Vec2 value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2MoverJoint_GetMaxVelocityForce(JointId joint) => b2MoverJoint_GetMaxVelocityForceFunction.Pointer(joint);

    private static class b2MoverJoint_GetMaxVelocityForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2>)NativeInterop.GetExport("b2MoverJoint_GetMaxVelocityForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MoverJoint_GetMaxVelocityForce", ExactSpelling = true)]
    private static extern Vec2 b2MoverJoint_GetMaxVelocityForce(JointId joint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MoverJoint_SetMaxVelocityForce(JointId joint, Vec2 value) => b2MoverJoint_SetMaxVelocityForceFunction.Pointer(joint, value);

    private static class b2MoverJoint_SetMaxVelocityForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2, void>)NativeInterop.GetExport("b2MoverJoint_SetMaxVelocityForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MoverJoint_SetMaxVelocityForce", ExactSpelling = true)]
    private static extern void b2MoverJoint_SetMaxVelocityForce(JointId joint, Vec2 value);
#endif
}
