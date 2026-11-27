using JetBrains.Annotations;
using System;

namespace Box2D;

/// <summary>
/// A motor joint is used to control the relative motion between two bodies<br/>
///
/// A typical usage is to control the movement of a dynamic body with respect to the ground.
/// </summary>
[PublicAPI]
public sealed class MotorJointDef
{
    /// <summary>
    /// Base joint definition
    /// </summary>
    public ref JointDef Base { get { SyncLegacyFrames(); return ref _internal.Base; } }
    /// <summary>
    /// The first local joint frame
    /// </summary>
    public ref Transform LocalFrameA { get { SyncLegacyFrames(); return ref _internal.Base.LocalFrameA; } }
    /// <summary>
    /// The second local joint frame
    /// </summary>
    public ref Transform LocalFrameB { get { SyncLegacyFrames(); return ref _internal.Base.LocalFrameB; } }

    /// <summary>
    /// Desired relative linear velocity, usually in meters per second.
    /// </summary>
    public ref Vec2 LinearVelocity => ref _internal.LinearVelocity;
    /// <summary>
    /// The maximum motor force in newtons
    /// </summary>
    public ref float MaxVelocityForce => ref _internal.MaxVelocityForce;
    /// <summary>
    /// Desired relative angular velocity, in radians per second.
    /// </summary>
    public ref float AngularVelocity => ref _internal.AngularVelocity;
    /// <summary>
    /// The maximum motor torque in newton-meters
    /// </summary>
    public ref float MaxVelocityTorque => ref _internal.MaxVelocityTorque;
    /// <summary>
    /// Linear spring frequency for position control, in cycles per second.
    /// </summary>
    public ref float LinearHertz => ref _internal.LinearHertz;
    /// <summary>
    /// Non-dimensional linear spring damping ratio.
    /// </summary>
    public ref float LinearDampingRatio => ref _internal.LinearDampingRatio;
    /// <summary>
    /// Maximum spring force in newtons
    /// </summary>
    public ref float MaxSpringForce => ref _internal.MaxSpringForce;
    /// <summary>
    /// Angular spring frequency for orientation control, in cycles per second.
    /// </summary>
    public ref float AngularHertz => ref _internal.AngularHertz;
    /// <summary>
    /// Non-dimensional angular spring damping ratio.
    /// </summary>
    public ref float AngularDampingRatio => ref _internal.AngularDampingRatio;
    /// <summary>
    /// Maximum spring torque in newton-meters
    /// </summary>
    public ref float MaxSpringTorque => ref _internal.MaxSpringTorque;
    internal MotorJointDefInternal Native
    {
        get
        {
            var value = _internal;
            if (hasLegacyAngularOffset) value.Base.LocalFrameB.Rotation = new Rotation(value.Base.LocalFrameA.Rotation.GetAngle() - legacyAngularOffset);
            return value;
        }
    }
    private float legacyAngularOffset;
    private bool hasLegacyAngularOffset;
    private float legacyCorrectionFactor = 0.3f;

    private void SyncLegacyFrames()
    {
        _internal = Native;
        hasLegacyAngularOffset = false;
    }

    //! \internal
    internal MotorJointDefInternal _internal = new();
    
    /// <summary>
    /// The first attached body
    /// </summary>
    public ref Body BodyA => ref _internal.Base.BodyA;

    /// <summary>
    /// The second attached body
    /// </summary>
    public ref Body BodyB => ref _internal.Base.BodyB;

    /// <summary>
    /// The first local joint frame
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="LocalFrameA"/>.<see cref="Transform.Position"/> instead.</para>
    /// </remarks>
    [Obsolete("Use LocalFrameA.Position instead.", false)]
    public ref Vec2 LinearOffset => ref _internal.Base.LocalFrameA.Position;

    /// <summary>
    /// Legacy angular-offset setting, in radians, converted into the local joint-frame rotations.
    /// </summary>
    /// <remarks>
    /// <para>This compatibility view can cache reconstructed state. Conversion is applied when the joint is created or the native frame view is accessed. Do not retain a reference to this compatibility field while changing <see cref="Base"/>, <see cref="LocalFrameA"/>, or <see cref="LocalFrameB"/>. Prefer editing the local frames directly.</para>
    /// </remarks>
    [Obsolete("Use LocalFrameB.Rotation instead.", false)]
    public ref float AngularOffset { get { if (!hasLegacyAngularOffset) legacyAngularOffset = _internal.Base.LocalFrameA.Rotation.GetAngle() - _internal.Base.LocalFrameB.Rotation.GetAngle(); hasLegacyAngularOffset = true; return ref legacyAngularOffset; } }

    /// <summary>
    /// Legacy alias for the motor joint's spring force limit, usually in newtons.
    /// </summary>
    /// <remarks>
    /// <para>This adapter reads and writes <see cref="MaxSpringForce"/>. Configure the separate <see cref="MaxVelocityForce"/> property when using velocity control.</para>
    /// </remarks>
    [Obsolete("Use MaxSpringForce and MaxVelocityForce instead.", false)]
    public ref float MaxForce => ref _internal.MaxSpringForce;

    /// <summary>
    /// Legacy alias for the motor joint's spring torque limit, usually in newton-meters.
    /// </summary>
    /// <remarks>
    /// <para>This adapter reads and writes <see cref="MaxSpringTorque"/>. Configure the separate <see cref="MaxVelocityTorque"/> property when using velocity control.</para>
    /// </remarks>
    [Obsolete("Use MaxSpringTorque and MaxVelocityTorque instead.", false)]
    public ref float MaxTorque => ref _internal.MaxSpringTorque;

    /// <summary>
    /// Position correction factor in the range [0,1]
    /// </summary>
    /// <remarks>
    /// <para>Box2D 3.2 removed correction factors. Use <see cref="LinearHertz"/>, <see cref="AngularHertz"/>, and damping ratios.</para>
    /// </remarks>
    [Obsolete("Box2D 3.2 removed correction factors. Use LinearHertz, AngularHertz, and damping ratios.", true)]
    public ref float CorrectionFactor => ref legacyCorrectionFactor;

    /// <summary>
    /// Set this flag to true if the attached bodies should collide
    /// </summary>
    public bool CollideConnected
    {
        get => _internal.Base.collideConnected != 0;
        set => _internal.Base.collideConnected = (byte)(value ? 1 : 0);
    }
    
    /// <summary>
    /// Application-defined managed data associated with this joint.
    /// </summary>
    /// <remarks>
    /// <para>The binding stores a managed handle in native user data. Assign null to clear it. Do not replace that native pointer outside the binding or treat it as an ordinary unmanaged context.</para>
    /// </remarks>
    public object? UserData
    {
        get => GetObjectAtPointer(_internal.Base.UserData);
        set => SetObjectAtPointer(ref _internal.Base.UserData, value);
    }
    
    /// <summary>
    /// Construct a motor joint definition with the supplied values
    /// </summary>
    /// <param name="bodyA">The first attached body</param>
    /// <param name="bodyB">The second attached body</param>
    /// <param name="linearOffset">Position of bodyB minus the position of bodyA, in bodyA's frame</param>
    /// <param name="angularOffset">The bodyB angle minus bodyA angle in radians</param>
    /// <param name="maxForce">The maximum motor force in newtons</param>
    /// <param name="maxTorque">The maximum motor torque in newton-meters</param>
    /// <param name="correctionFactor">Position correction factor in the range [0,1]</param>
    /// <param name="collideConnected">Set this flag to true if the attached bodies should collide</param>
    /// <param name="userData">User data</param>
    [Obsolete("The 3.1 motor correction-factor model was removed. Use MotorJointDef.Create() and configure frames, velocity limits, hertz, and damping ratios.", true)]
    public MotorJointDef(
        Body bodyA,
        Body bodyB,
        Vec2? linearOffset = null,
        float? angularOffset = null,
        float? maxForce = null,
        float? maxTorque = null,
        float? correctionFactor = null,
        bool? collideConnected = null,
        object? userData = null)
    {
        BodyA = bodyA;
        BodyB = bodyB;
        LinearOffset = linearOffset ?? LinearOffset;
        AngularOffset = angularOffset ?? AngularOffset;
        MaxForce = maxForce ?? MaxForce;
        MaxTorque = maxTorque ?? MaxTorque;
        if (correctionFactor.HasValue) throw new NotSupportedException("Use spring hertz and damping ratios instead of CorrectionFactor.");
        CollideConnected = collideConnected ?? CollideConnected;
        UserData = userData ?? UserData;
    }
    
    /// <summary>
    /// Construct a motor joint definition with the default values
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="Create"/>() for the redesigned Box2D 3.2 motor joint.</para>
    /// </remarks>
    /// <exception cref="NotSupportedException">The original native operation is unavailable.</exception>
    [Obsolete("Use MotorJointDef.Create() for the redesigned Box2D 3.2 motor joint.", true)]
    public MotorJointDef() => throw new NotSupportedException("Use MotorJointDef.Create().");

    private MotorJointDef(bool nativeDefaults) { }
    /// <summary>
    /// Create a motor-joint definition initialized with the Box2D 3.2 defaults.
    /// </summary>
    /// <remarks>
    /// <para>Motor joints control relative velocity and/or transform between two bodies. A zero velocity target can model top-down friction. Configure the local frames and spring or velocity force/torque limits before creating the joint.</para>
    /// </remarks>
    /// <returns>A new definition with native defaults. Unspecified settings retain their native values.</returns>
    public static MotorJointDef Create() => new(true);
}
