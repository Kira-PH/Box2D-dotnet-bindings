using JetBrains.Annotations;
using System;

namespace Box2D;

/// <summary>
/// Prismatic joint definition<br/>
///
/// This requires defining a line of motion using an axis and an anchor point.
/// The definition uses local anchor points and a local axis so that the initial
/// configuration can violate the constraint slightly. The joint translation is zero
/// when the local anchor points coincide in world space.
/// </summary>
[PublicAPI]
public sealed class PrismaticJointDef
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
    private Vec2 legacyAxis = Vec2.UnitX;
    private bool hasLegacyAxis;
    internal PrismaticJointDefInternal Native
    {
        get
        {
            var value = _internal;
            if (hasLegacyAxis)
            {
                float delta = MathF.Atan2(legacyAxis.Y, legacyAxis.X) - value.Base.LocalFrameA.Rotation.GetAngle();
                value.Base.LocalFrameA.Rotation = new Rotation(value.Base.LocalFrameA.Rotation.GetAngle() + delta);
                value.Base.LocalFrameB.Rotation = new Rotation(value.Base.LocalFrameB.Rotation.GetAngle() + delta);
            }
            if (hasLegacyReferenceAngle) value.Base.LocalFrameB.Rotation = new Rotation(value.Base.LocalFrameA.Rotation.GetAngle() - legacyReferenceAngle);
            return value;
        }
    }

    private void SyncLegacyFrames()
    {
        _internal = Native;
        hasLegacyAxis = false;
        hasLegacyReferenceAngle = false;
    }

    //! \internal
    internal PrismaticJointDefInternal _internal = new();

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
    /// Legacy joint axis expressed in body A's local frame, converted into <see cref="LocalFrameA"/>.<see cref="Transform.Rotation"/>.
    /// </summary>
    /// <remarks>
    /// <para>This compatibility view can cache reconstructed state. Conversion is applied when the joint is created or the native frame view is accessed. Do not retain a reference to this compatibility field while changing <see cref="Base"/>, <see cref="LocalFrameA"/>, or <see cref="LocalFrameB"/>. Prefer editing the local frames directly.</para>
    /// </remarks>
    [Obsolete("Use LocalFrameA.Rotation to define the joint axis.", false)]
    public ref Vec2 LocalAxisA { get { if (!hasLegacyAxis) legacyAxis = Rotate(_internal.Base.LocalFrameA.Rotation, Vec2.UnitX); hasLegacyAxis = true; return ref legacyAxis; } }

    /// <summary>
    /// Legacy relative-angle setting, in radians, converted into the two local joint frames.
    /// </summary>
    /// <remarks>
    /// <para>This compatibility view can cache reconstructed state. Conversion is applied when the joint is created or the native frame view is accessed. Do not retain a reference to this compatibility field while changing <see cref="Base"/>, <see cref="LocalFrameA"/>, or <see cref="LocalFrameB"/>. Prefer editing the local frames directly.</para>
    /// </remarks>
    [Obsolete("Use LocalFrameA.Rotation and LocalFrameB.Rotation instead.", false)]
    public ref float ReferenceAngle { get { if (!hasLegacyReferenceAngle) legacyReferenceAngle = _internal.Base.LocalFrameA.Rotation.GetAngle() - _internal.Base.LocalFrameB.Rotation.GetAngle(); hasLegacyReferenceAngle = true; return ref legacyReferenceAngle; } }

    /// <summary>
    /// The target translation for the joint in meters.
    /// </summary>
    /// <remarks>
    /// <para>The spring-damper will drive to this translation.</para>
    /// </remarks>
    public ref float TargetTranslation => ref _internal.TargetTranslation;

    /// <summary>
    /// Enable a linear spring along the prismatic joint axis
    /// </summary>
    public bool EnableSpring
    {
        get => _internal.EnableSpring != 0;
        set => _internal.EnableSpring = (byte)(value ? 1 : 0);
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
    /// Enable/disable the joint limit
    /// </summary>
    public bool EnableLimit
    {
        get => _internal.EnableLimit != 0;
        set => _internal.EnableLimit = (byte)(value ? 1 : 0);
    }

    /// <summary>
    /// The lower translation limit
    /// </summary>
    public ref float LowerTranslation => ref _internal.LowerTranslation;

    /// <summary>
    /// The upper translation limit
    /// </summary>
    public ref float UpperTranslation => ref _internal.UpperTranslation;

    /// <summary>
    /// Enable/disable the joint motor
    /// </summary>
    public bool EnableMotor
    {
        get => _internal.EnableMotor != 0;
        set => _internal.EnableMotor = (byte)(value ? 1 : 0);
    }

    /// <summary>
    /// The maximum motor force, typically in newtons
    /// </summary>
    public ref float MaxMotorForce => ref _internal.MaxMotorForce;

    /// <summary>
    /// The desired motor speed, typically in meters per second
    /// </summary>
    public ref float MotorSpeed => ref _internal.MotorSpeed;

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
    /// Construct a prismatic joint definition with the supplied values
    /// </summary>
    /// <param name="bodyA">The first attached body</param>
    /// <param name="bodyB">The second attached body</param>
    /// <param name="localAnchorA">The local anchor point relative to bodyA's origin</param>
    /// <param name="localAnchorB">The local anchor point relative to bodyB's origin</param>
    /// <param name="localAxisA">The local translation unit axis in bodyA</param>
    /// <param name="referenceAngle">The constrained angle between the bodies: bodyB_angle - bodyA_angle</param>
    /// <param name="enableSpring">Enable a linear spring along the prismatic joint axis</param>
    /// <param name="hertz">The spring stiffness Hertz, cycles per second</param>
    /// <param name="dampingRatio">The spring damping ratio, non-dimensional</param>
    /// <param name="enableLimit">Enable/disable the joint limit</param>
    /// <param name="lowerTranslation">The lower translation limit</param>
    /// <param name="upperTranslation">The upper translation limit</param>
    /// <param name="enableMotor">Enable/disable the joint motor</param>
    /// <param name="maxMotorForce">The maximum motor force, typically in newtons</param>
    /// <param name="motorSpeed">The desired motor speed, typically in meters per second</param>
    /// <param name="collideConnected">Set this flag to true if the attached bodies should collide</param>
    /// <param name="userData">User data</param>
    [Obsolete("Warning: The constructor signature has changed, and now includes targetTranslation after referenceAngle.")]
    public PrismaticJointDef(
        Body bodyA,
        Body bodyB,
        Vec2 localAnchorA,
        Vec2 localAnchorB,
        Vec2 localAxisA,
        float? referenceAngle = null,
        bool? enableSpring = null,
        float? hertz = null,
        float? dampingRatio = null,
        bool? enableLimit = null,
        float? lowerTranslation = null,
        float? upperTranslation = null,
        bool? enableMotor = null,
        float? maxMotorForce = null,
        float? motorSpeed = null,
        bool? collideConnected = null,
        object? userData = null)
    {
        BodyA = bodyA;
        BodyB = bodyB;
        LocalAnchorA = localAnchorA;
        LocalAnchorB = localAnchorB;
        LocalAxisA = localAxisA;
        ReferenceAngle = referenceAngle ?? ReferenceAngle;
        EnableSpring = enableSpring ?? EnableSpring;
        Hertz = hertz ?? Hertz;
        DampingRatio = dampingRatio ?? DampingRatio;
        EnableLimit = enableLimit ?? EnableLimit;
        LowerTranslation = lowerTranslation ?? LowerTranslation;
        UpperTranslation = upperTranslation ?? UpperTranslation;
        EnableMotor = enableMotor ?? EnableMotor;
        MaxMotorForce = maxMotorForce ?? MaxMotorForce;
        MotorSpeed = motorSpeed ?? MotorSpeed;
        CollideConnected = collideConnected ?? CollideConnected;
        UserData = userData;
    }

    /// <summary>
    /// Construct a prismatic joint definition with the supplied values
    /// </summary>
    /// <param name="bodyA">The first attached body</param>
    /// <param name="bodyB">The second attached body</param>
    /// <param name="localAnchorA">The local anchor point relative to bodyA's origin</param>
    /// <param name="localAnchorB">The local anchor point relative to bodyB's origin</param>
    /// <param name="localAxisA">The local translation unit axis in bodyA</param>
    /// <param name="referenceAngle">The constrained angle between the bodies: bodyB_angle - bodyA_angle</param>
    /// <param name="targetTranslation">The target translation along the prismatic joint axis</param>
    /// <param name="enableSpring">Enable a linear spring along the prismatic joint axis</param>
    /// <param name="hertz">The spring stiffness Hertz, cycles per second</param>
    /// <param name="dampingRatio">The spring damping ratio, non-dimensional</param>
    /// <param name="enableLimit">Enable/disable the joint limit</param>
    /// <param name="lowerTranslation">The lower translation limit</param>
    /// <param name="upperTranslation">The upper translation limit</param>
    /// <param name="enableMotor">Enable/disable the joint motor</param>
    /// <param name="maxMotorForce">The maximum motor force, typically in newtons</param>
    /// <param name="motorSpeed">The desired motor speed, typically in meters per second</param>
    /// <param name="collideConnected">Set this flag to true if the attached bodies should collide</param>
    /// <param name="userData">User data</param>
    public PrismaticJointDef(
        Body bodyA,
        Body bodyB,
        Vec2 localAnchorA,
        Vec2 localAnchorB,
        Vec2 localAxisA,
        float? referenceAngle = null,
        float? targetTranslation = null,
        bool? enableSpring = null,
        float? hertz = null,
        float? dampingRatio = null,
        bool? enableLimit = null,
        float? lowerTranslation = null,
        float? upperTranslation = null,
        bool? enableMotor = null,
        float? maxMotorForce = null,
        float? motorSpeed = null,
        bool? collideConnected = null,
        object? userData = null)
    {
        BodyA = bodyA;
        BodyB = bodyB;
        LocalAnchorA = localAnchorA;
        LocalAnchorB = localAnchorB;
        LocalAxisA = localAxisA;
        ReferenceAngle = referenceAngle ?? ReferenceAngle;
        TargetTranslation = targetTranslation ?? TargetTranslation;
        EnableSpring = enableSpring ?? EnableSpring;
        Hertz = hertz ?? Hertz;
        DampingRatio = dampingRatio ?? DampingRatio;
        EnableLimit = enableLimit ?? EnableLimit;
        LowerTranslation = lowerTranslation ?? LowerTranslation;
        UpperTranslation = upperTranslation ?? UpperTranslation;
        EnableMotor = enableMotor ?? EnableMotor;
        MaxMotorForce = maxMotorForce ?? MaxMotorForce;
        MotorSpeed = motorSpeed ?? MotorSpeed;
        CollideConnected = collideConnected ?? CollideConnected;
        UserData = userData;
    }

    /// <summary>
    /// Construct a prismatic joint definition with the default values
    /// </summary>
    public PrismaticJointDef()
    {
        _internal = new();
    }
}
