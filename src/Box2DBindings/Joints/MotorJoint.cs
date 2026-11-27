using JetBrains.Annotations;
using System;

namespace Box2D;

/// <summary>
/// The motor joint is used to drive the relative transform between two bodies.
/// </summary>
/// <remarks>
/// <para>It takes a relative position and rotation and applies the forces and torques needed to achieve that relative transform over time.</para>
/// </remarks>
[PublicAPI]
public sealed partial class MotorJoint : Joint
{
    internal MotorJoint(JointId id) : base(id)
    { }
    
    /// <summary>
    /// The linear offset target on this motor joint
    /// </summary>
    [Obsolete("Use LocalFrameA.Position instead.", false)]
    public Vec2 LinearOffset
    {
        get => b2MotorJoint_GetLinearOffset(id);
        set => b2MotorJoint_SetLinearOffset(id, value);
    }

    /// <summary>
    /// The angular offset target in radians on this motor joint.
    /// </summary>
    /// <remarks>
    /// <para>When setting, this angle will be unwound so the motor will drive along the shortest arc.</para>
    /// </remarks>
    [Obsolete("Use LocalFrameB.Rotation instead.", false)]
    public float AngularOffset
    {
        get => b2MotorJoint_GetAngularOffset(id);
        set => b2MotorJoint_SetAngularOffset(id, value);
    }

    /// <summary>
    /// Legacy alias for this motor joint's spring force limit, usually in newtons.
    /// </summary>
    /// <remarks>
    /// <para>This adapter reads and writes <see cref="MaxSpringForce"/>. Configure the separate <see cref="MaxVelocityForce"/> property when using velocity control.</para>
    /// </remarks>
    [Obsolete("Use MaxSpringForce/MaxVelocityForce instead.", false)]
    public float MaxForce
    {
        get => b2MotorJoint_GetMaxForce(id);
        set => b2MotorJoint_SetMaxForce(id, value);
    }

    /// <summary>
    /// Legacy alias for this motor joint's spring torque limit, usually in newton-meters.
    /// </summary>
    /// <remarks>
    /// <para>This adapter reads and writes <see cref="MaxSpringTorque"/>. Configure the separate <see cref="MaxVelocityTorque"/> property when using velocity control.</para>
    /// </remarks>
    [Obsolete("Use MaxSpringTorque/MaxVelocityTorque instead.", false)]
    public float MaxTorque
    {
        get => b2MotorJoint_GetMaxTorque(id);
        set => b2MotorJoint_SetMaxTorque(id, value);
    }
    
    /// <summary>
    /// The correction factor on this motor joint 0 means no correction, 1 means full correction
    /// </summary>
    /// <remarks>
    /// <para>The correction-factor solver was removed. Use <see cref="LinearHertz"/>/<see cref="AngularHertz"/> and damping ratios.</para>
    /// </remarks>
    [Obsolete("The correction-factor solver was removed. Use LinearHertz/AngularHertz and damping ratios.", true)]
    public float CorrectionFactor
    {
        get => b2MotorJoint_GetCorrectionFactor(id);
        set => b2MotorJoint_SetCorrectionFactor(id, value);
    }
    /// <summary>
    /// Desired relative linear velocity, usually in meters per second.
    /// </summary>
    public Vec2 LinearVelocity { get => b2MotorJoint_GetLinearVelocity(id); set => b2MotorJoint_SetLinearVelocity(id, value); }
    /// <summary>
    /// Desired relative angular velocity, in radians per second.
    /// </summary>
    public float AngularVelocity { get => b2MotorJoint_GetAngularVelocity(id); set => b2MotorJoint_SetAngularVelocity(id, value); }
    /// <summary>
    /// Get this motor joint's maximum force, usually in newtons
    /// </summary>
    public float MaxVelocityForce { get => b2MotorJoint_GetMaxVelocityForce(id); set => b2MotorJoint_SetMaxVelocityForce(id, value); }
    /// <summary>
    /// Get this motor joint's maximum torque, usually in newton-meters
    /// </summary>
    public float MaxVelocityTorque { get => b2MotorJoint_GetMaxVelocityTorque(id); set => b2MotorJoint_SetMaxVelocityTorque(id, value); }
    /// <summary>
    /// Linear spring frequency for position control, in cycles per second.
    /// </summary>
    public float LinearHertz { get => b2MotorJoint_GetLinearHertz(id); set => b2MotorJoint_SetLinearHertz(id, value); }
    /// <summary>
    /// Angular spring frequency for orientation control, in cycles per second.
    /// </summary>
    public float AngularHertz { get => b2MotorJoint_GetAngularHertz(id); set => b2MotorJoint_SetAngularHertz(id, value); }
    /// <summary>
    /// Non-dimensional linear spring damping ratio.
    /// </summary>
    public float LinearDampingRatio { get => b2MotorJoint_GetLinearDampingRatio(id); set => b2MotorJoint_SetLinearDampingRatio(id, value); }
    /// <summary>
    /// Non-dimensional angular spring damping ratio.
    /// </summary>
    public float AngularDampingRatio { get => b2MotorJoint_GetAngularDampingRatio(id); set => b2MotorJoint_SetAngularDampingRatio(id, value); }
    /// <summary>
    /// Get the maximum spring force in newtons.
    /// </summary>
    public float MaxSpringForce { get => b2MotorJoint_GetMaxSpringForce(id); set => b2MotorJoint_SetMaxSpringForce(id, value); }
    /// <summary>
    /// Get the maximum spring torque in newtons * meters
    /// </summary>
    public float MaxSpringTorque { get => b2MotorJoint_GetMaxSpringTorque(id); set => b2MotorJoint_SetMaxSpringTorque(id, value); }
}
