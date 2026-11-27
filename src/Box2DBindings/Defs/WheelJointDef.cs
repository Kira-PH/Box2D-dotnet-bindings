using JetBrains.Annotations;
using System;

namespace Box2D;

/// <summary>
/// Wheel joint definition This requires defining a line of motion using an axis and an anchor point.
/// </summary>
/// <remarks>
/// <para>The definition uses local anchor points and a local axis so that the initial configuration can violate the constraint slightly.</para>
/// <para>The joint translation is zero when the local anchor points coincide in world space.</para>
/// </remarks>
[PublicAPI]
public sealed class WheelJointDef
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

    private Vec2 legacyAxis = Vec2.UnitX;
    private bool hasLegacyAxis;
    internal WheelJointDefInternal Native
    {
        get
        {
            var value = _internal;
            if (hasLegacyAxis) value.Base.LocalFrameA.Rotation = new Rotation(MathF.Atan2(legacyAxis.Y, legacyAxis.X));
            return value;
        }
    }

    private void SyncLegacyFrames()
    {
        _internal = Native;
        hasLegacyAxis = false;
    }

    //! \internal
    internal WheelJointDefInternal _internal = new();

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
    /// Enable a linear spring along the local axis
    /// </summary>
    public bool EnableSpring
    {
        get => _internal.EnableSpring != 0;
        set => _internal.EnableSpring = value ? (byte)1 : (byte)0;
    }

    /// <summary>
    /// Spring stiffness in Hertz
    /// </summary>
    public ref float Hertz => ref _internal.Hertz;

    /// <summary>
    /// Spring damping ratio, non-dimensional
    /// </summary>
    public ref float DampingRatio => ref _internal.DampingRatio;

    /// <summary>
    /// Enable/disable the joint linear limit
    /// </summary>
    public bool EnableLimit
    {
        get => _internal.EnableLimit != 0;
        set => _internal.EnableLimit = value ? (byte)1 : (byte)0;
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
    /// Enable/disable the joint rotational motor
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
    /// Construct a wheel joint definition with the supplied values
    /// </summary>
    /// <param name="bodyA">The first attached body</param>
    /// <param name="bodyB">The second attached body</param>
    /// <param name="anchorA">The local anchor point relative to bodyA's origin</param>
    /// <param name="anchorB">The local anchor point relative to bodyB's origin</param>
    /// <param name="axisA">The local translation unit axis in bodyA</param>
    /// <param name="enableSpring">Enable a linear spring along the local axis</param>
    /// <param name="hertz">Spring stiffness in Hertz</param>
    /// <param name="dampingRatio">Spring damping ratio, non-dimensional</param>
    /// <param name="enableLimit">Enable/disable the joint linear limit</param>
    /// <param name="lowerTranslation">The lower translation limit</param>
    /// <param name="upperTranslation">The upper translation limit</param>
    /// <param name="enableMotor">Enable/disable the joint rotational motor</param>
    /// <param name="maxMotorTorque">The maximum motor torque, typically in newton-meters</param>
    /// <param name="motorSpeed">The desired motor speed in radians per second</param>
    /// <param name="collideConnected">Set this flag to true if the attached bodies should collide</param>
    /// <param name="userData">User data</param>
    public WheelJointDef(
        Body bodyA,
        Body bodyB,
        Vec2 anchorA,
        Vec2 anchorB,
        Vec2 axisA,
        bool? enableSpring = null,
        float? hertz = null,
        float? dampingRatio = null,
        bool? enableLimit = null,
        float? lowerTranslation = null,
        float? upperTranslation = null,
        bool? enableMotor = null,
        float? maxMotorTorque = null,
        float? motorSpeed = null,
        bool? collideConnected = null,
        object? userData = null)
    {
        _internal.Base.BodyA = bodyA;
        _internal.Base.BodyB = bodyB;
        _internal.Base.LocalFrameA.Position = anchorA;
        _internal.Base.LocalFrameB.Position = anchorB;
        LocalAxisA = axisA;
        EnableSpring = enableSpring ?? EnableSpring;
        Hertz = hertz ?? Hertz;
        DampingRatio = dampingRatio ?? DampingRatio;
        EnableLimit = enableLimit ?? EnableLimit;
        LowerTranslation = lowerTranslation ?? LowerTranslation;
        UpperTranslation = upperTranslation ?? UpperTranslation;
        EnableMotor = enableMotor ?? EnableMotor;
        MaxMotorTorque = maxMotorTorque ?? MaxMotorTorque;
        MotorSpeed = motorSpeed ?? MotorSpeed;
        CollideConnected = collideConnected ?? CollideConnected;
        UserData = userData;
    }

    /// <summary>
    /// Construct a wheel joint definition with the default values
    /// </summary>
    public WheelJointDef()
    {
        _internal = new();
    }
}
