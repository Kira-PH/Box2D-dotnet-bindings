using JetBrains.Annotations;
using System;

namespace Box2D;

/// <summary>
/// Revolute joint definition<br/>
///
/// This requires defining an anchor point where the bodies are joined.<br/>
/// The definition uses local anchor points so that the initial configuration can violate the constraint slightly. You also need to specify the initial relative angle for joint limits. This helps when saving and loading a game.<br/>
/// The local anchor points are measured from the body's origin rather than the center of mass because:<br/>
/// 1. you might not know where the center of mass will be<br/>
/// 2. if you add/remove shapes from a body and recompute the mass, the joints will be broken
/// </summary>
[PublicAPI]
public sealed class RevoluteJointDef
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

    private float legacyReferenceAngle;
    private bool hasLegacyReferenceAngle;
    internal RevoluteJointDefInternal Native
    {
        get
        {
            var value = _internal;
            if (hasLegacyReferenceAngle) value.Base.LocalFrameB.Rotation = new Rotation(value.Base.LocalFrameA.Rotation.GetAngle() - legacyReferenceAngle);
            return value;
        }
    }

    private void SyncLegacyFrames()
    {
        _internal = Native;
        hasLegacyReferenceAngle = false;
    }

    //! \internal
    internal RevoluteJointDefInternal _internal = new();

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
    public ref Vec2 LocalAnchorA => ref _internal.Base.LocalFrameA.Position;

    /// <summary>
    /// The second local joint frame
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="LocalFrameB"/>.<see cref="Transform.Position"/> instead.</para>
    /// </remarks>
    [Obsolete("Use LocalFrameB.Position instead.", false)]
    public ref Vec2 LocalAnchorB => ref _internal.Base.LocalFrameB.Position;

    /// <summary>
    /// Legacy relative-angle setting, in radians, converted into the two local joint frames.
    /// </summary>
    /// <remarks>
    /// <para>This compatibility view can cache reconstructed state. Conversion is applied when the joint is created or the native frame view is accessed. Do not retain a reference to this compatibility field while changing <see cref="Base"/>, <see cref="LocalFrameA"/>, or <see cref="LocalFrameB"/>. Prefer editing the local frames directly.</para>
    /// </remarks>
    [Obsolete("Use LocalFrameA.Rotation and LocalFrameB.Rotation instead.", false)]
    public ref float ReferenceAngle { get { if (!hasLegacyReferenceAngle) legacyReferenceAngle = _internal.Base.LocalFrameA.Rotation.GetAngle() - _internal.Base.LocalFrameB.Rotation.GetAngle(); hasLegacyReferenceAngle = true; return ref legacyReferenceAngle; } }

    /// <summary>
    /// The target angle for the joint in radians.
    /// </summary>
    /// <remarks>
    /// <para>The spring-damper will drive to this angle.</para>
    /// </remarks>
    public ref float TargetAngle => ref _internal.TargetAngle;

    /// <summary>
    /// Enable a rotational spring on the revolute hinge axis
    /// </summary>
    public bool EnableSpring
    {
        get => _internal.EnableSpring != 0;
        set => _internal.EnableSpring = value ? (byte)1 : (byte)0;
    }

    /// <summary>
    /// The spring stiffness Hertz, cycles per second
    /// </summary>
    public ref float Hertz => ref _internal.Hertz;

    /// <summary>
    /// The spring damping ratio, non-dimensional
    /// </summary>
    public ref float DampingRatio => ref _internal.DampingRatio;

    /// <summary>
    /// A flag to enable joint limits
    /// </summary>
    public bool EnableLimit
    {
        get => _internal.EnableLimit != 0;
        set => _internal.EnableLimit = value ? (byte)1 : (byte)0;
    }

    /// <summary>
    /// The lower angle for the joint limit in radians.
    /// </summary>
    /// <remarks>
    /// <para>Minimum of -0.99*pi radians.</para>
    /// </remarks>
    public ref float LowerAngle => ref _internal.LowerAngle;

    /// <summary>
    /// The upper angle for the joint limit in radians.
    /// </summary>
    /// <remarks>
    /// <para>Maximum of 0.99*pi radians.</para>
    /// </remarks>
    public ref float UpperAngle => ref _internal.UpperAngle;

    /// <summary>
    /// A flag to enable the joint motor
    /// </summary>
    public bool EnableMotor
    {
        get => _internal.EnableMotor != 0;
        set => _internal.EnableMotor = value ? (byte)1 : (byte)0;
    }

    /// <summary>
    /// The maximum motor torque, typically in newton-meters
    /// </summary>
    public ref float MaxMotorTorque => ref _internal.MaxMotorTorque;

    /// <summary>
    /// The desired motor speed in radians per second
    /// </summary>
    public ref float MotorSpeed => ref _internal.MotorSpeed;

    /// <summary>
    /// Debug draw scale
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="Base"/>.<see cref="JointDef.DrawScale"/> instead.</para>
    /// </remarks>
    [Obsolete("Use Base.DrawScale instead.", false)]
    public ref float DrawSize => ref _internal.Base.DrawScale;

    /// <summary>
    /// Set this flag to true if the attached bodies should collide
    /// </summary>
    public bool CollideConnected
    {
        get => _internal.Base.collideConnected != 0;
        set => _internal.Base.collideConnected = value ? (byte)1 : (byte)0;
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
    /// Construct a revolute joint definition with the supplied values
    /// </summary>
    /// <param name="bodyA">The first attached body</param>
    /// <param name="bodyB">The second attached body</param>
    /// <param name="anchorA">The local anchor point relative to bodyA's origin</param>
    /// <param name="anchorB">The local anchor point relative to bodyB's origin</param>
    /// <param name="referenceAngle">The bodyB angle minus bodyA angle in the reference state (radians)</param>
    /// <param name="enableSpring">Enable a rotational spring on the revolute hinge axis</param>
    /// <param name="hertz">The spring stiffness Hertz, cycles per second</param>
    /// <param name="dampingRatio">The spring damping ratio, non-dimensional</param>
    /// <param name="enableLimit">A flag to enable joint limits</param>
    /// <param name="lowerAngle">The lower angle for the joint limit in radians</param>
    /// <param name="upperAngle">The upper angle for the joint limit in radians</param>
    /// <param name="enableMotor">A flag to enable the joint motor</param>
    /// <param name="maxMotorTorque">The maximum motor torque, typically in newton-meters</param>
    /// <param name="motorSpeed">The desired motor speed in radians per second</param>
    /// <param name="collideConnected">Set this flag to true if the attached bodies should collide</param>
    /// <param name="userData">User data</param>
    [Obsolete("Warning: The constructor signature has changed, and now includes targetAngle after referenceAngle.")]
    public RevoluteJointDef(
        Body bodyA,
        Body bodyB,
        Vec2 anchorA,
        Vec2 anchorB,
        float? referenceAngle = null,
        bool? enableSpring = null,
        float? hertz = null,
        float? dampingRatio = null,
        bool? enableLimit = null,
        float? lowerAngle = null,
        float? upperAngle = null,
        bool? enableMotor = null,
        float? maxMotorTorque = null,
        float? motorSpeed = null,
        bool? collideConnected = null,
        object? userData = null)
    {
        BodyA = bodyA;
        BodyB = bodyB;
        LocalAnchorA = anchorA;
        LocalAnchorB = anchorB;
        ReferenceAngle = referenceAngle ?? ReferenceAngle;
        EnableSpring = enableSpring ?? EnableSpring;
        Hertz = hertz ?? Hertz;
        DampingRatio = dampingRatio ?? DampingRatio;
        EnableLimit = enableLimit ?? EnableLimit;
        LowerAngle = lowerAngle ?? LowerAngle;
        UpperAngle = upperAngle ?? UpperAngle;
        EnableMotor = enableMotor ?? EnableMotor;
        MaxMotorTorque = maxMotorTorque ?? MaxMotorTorque;
        MotorSpeed = motorSpeed ?? MotorSpeed;
        CollideConnected = collideConnected ?? CollideConnected;

        UserData = userData;
    }

    /// <summary>
    /// Construct a revolute joint definition with the supplied values
    /// </summary>
    /// <param name="bodyA">The first attached body</param>
    /// <param name="bodyB">The second attached body</param>
    /// <param name="anchorA">The local anchor point relative to bodyA's origin</param>
    /// <param name="anchorB">The local anchor point relative to bodyB's origin</param>
    /// <param name="referenceAngle">The bodyB angle minus bodyA angle in the reference state (radians)</param>
    /// <param name="targetAngle">The target angle for the joint limit in radians</param>
    /// <param name="enableSpring">Enable a rotational spring on the revolute hinge axis</param>
    /// <param name="hertz">The spring stiffness Hertz, cycles per second</param>
    /// <param name="dampingRatio">The spring damping ratio, non-dimensional</param>
    /// <param name="enableLimit">A flag to enable joint limits</param>
    /// <param name="lowerAngle">The lower angle for the joint limit in radians</param>
    /// <param name="upperAngle">The upper angle for the joint limit in radians</param>
    /// <param name="enableMotor">A flag to enable the joint motor</param>
    /// <param name="maxMotorTorque">The maximum motor torque, typically in newton-meters</param>
    /// <param name="motorSpeed">The desired motor speed in radians per second</param>
    /// <param name="collideConnected">Set this flag to true if the attached bodies should collide</param>
    /// <param name="userData">User data</param>
    public RevoluteJointDef(
        Body bodyA,
        Body bodyB,
        Vec2 anchorA,
        Vec2 anchorB,
        float? referenceAngle = null,
        float? targetAngle = null,
        bool? enableSpring = null,
        float? hertz = null,
        float? dampingRatio = null,
        bool? enableLimit = null,
        float? lowerAngle = null,
        float? upperAngle = null,
        bool? enableMotor = null,
        float? maxMotorTorque = null,
        float? motorSpeed = null,
        bool? collideConnected = null,
        object? userData = null)
    {
        BodyA = bodyA;
        BodyB = bodyB;
        LocalAnchorA = anchorA;
        LocalAnchorB = anchorB;
        ReferenceAngle = referenceAngle ?? ReferenceAngle;
        TargetAngle = targetAngle ?? TargetAngle;
        EnableSpring = enableSpring ?? EnableSpring;
        Hertz = hertz ?? Hertz;
        DampingRatio = dampingRatio ?? DampingRatio;
        EnableLimit = enableLimit ?? EnableLimit;
        LowerAngle = lowerAngle ?? LowerAngle;
        UpperAngle = upperAngle ?? UpperAngle;
        EnableMotor = enableMotor ?? EnableMotor;
        MaxMotorTorque = maxMotorTorque ?? MaxMotorTorque;
        MotorSpeed = motorSpeed ?? MotorSpeed;
        CollideConnected = collideConnected ?? CollideConnected;

        UserData = userData;
    }

    /// <summary>
    /// Construct a revolute joint definition with the default values
    /// </summary>
    public RevoluteJointDef()
    {
        _internal = new();
    }
}
