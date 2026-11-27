using JetBrains.Annotations;
using System;

namespace Box2D;

/// <summary>
/// Distance joint definition<br/>
/// This requires defining an anchor point on both
/// bodies and the non-zero distance of the distance joint. The definition uses
/// local anchor points so that the initial configuration can violate the
/// constraint slightly. This helps when saving and loading a game.
/// </summary>
[PublicAPI]
public sealed class DistanceJointDef
{
    /// <summary>
    /// Base joint definition
    /// </summary>
    public ref JointDef Base => ref _internal.Base;
    /// <summary>
    /// The first local joint frame
    /// </summary>
    public ref Transform LocalFrameA => ref _internal.Base.LocalFrameA;
    /// <summary>
    /// The second local joint frame
    /// </summary>
    public ref Transform LocalFrameB => ref _internal.Base.LocalFrameB;

    //! \internal
    internal DistanceJointDefInternal _internal = new();
    /// <summary>
    /// The lower spring force controls how much tension it can sustain.
    /// </summary>
    public ref float LowerSpringForce => ref _internal.LowerSpringForce;
    /// <summary>
    /// The upper spring force controls how much compression it can sustain.
    /// </summary>
    public ref float UpperSpringForce => ref _internal.UpperSpringForce;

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
    /// The rest length of this joint.
    /// </summary>
    /// <remarks>
    /// <para>Clamped to a stable minimum value.</para>
    /// </remarks>
    public ref float Length => ref _internal.Length;

    /// <summary>
    /// Enable the distance constraint to behave like a spring.
    /// </summary>
    /// <remarks>
    /// <para>If false then the distance joint will be rigid, overriding the limit and motor.</para>
    /// </remarks>
    public bool EnableSpring
    {
        get => _internal.EnableSpring != 0;
        set => _internal.EnableSpring = (byte)(value ? 1 : 0);
    }

    /// <summary>
    /// The spring linear stiffness Hertz, cycles per second
    /// </summary>
    public ref float Hertz => ref _internal.Hertz;

    /// <summary>
    /// The spring linear damping ratio, non-dimensional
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
    /// Minimum length.
    /// </summary>
    /// <remarks>
    /// <para>Clamped to a stable minimum value.</para>
    /// </remarks>
    public ref float MinLength => ref _internal.MinLength;

    /// <summary>
    /// Maximum length.
    /// </summary>
    /// <remarks>
    /// <para>Must be greater than or equal to the minimum length.</para>
    /// </remarks>
    public ref float MaxLength => ref _internal.MaxLength;

    /// <summary>
    /// Enable/disable the joint motor
    /// </summary>
    public bool EnableMotor
    {
        get => _internal.EnableMotor != 0;
        set => _internal.EnableMotor = (byte)(value ? 1 : 0);
    }

    /// <summary>
    /// The maximum motor force, usually in newtons
    /// </summary>
    public ref float MaxMotorForce => ref _internal.MaxMotorForce;

    /// <summary>
    /// The desired motor speed, usually in meters per second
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
    /// Construct a distance joint definition with the supplied values
    /// </summary>
    /// <param name="bodyA">The first attached body</param>
    /// <param name="bodyB">The second attached body</param>
    /// <param name="anchorA">The local anchor point on the first body</param>
    /// <param name="anchorB">The local anchor point on the second body</param>
    /// <param name="length">The rest length of the joint</param>
    /// <param name="enableSpring">Enable the spring</param>
    /// <param name="hertz">The spring frequency in Hertz</param>
    /// <param name="dampingRatio">The damping ratio</param>
    /// <param name="enableLimit">Enable the joint limit</param>
    /// <param name="minLength">The minimum length of the joint</param>
    /// <param name="maxLength">The maximum length of the joint</param>
    /// <param name="enableMotor">Enable the joint motor</param>
    /// <param name="maxMotorForce">The maximum motor force</param>
    /// <param name="motorSpeed">The desired motor speed</param>
    /// <param name="collideConnected">Set this flag to true if the attached bodies should collide</param>
    /// <param name="userData">User data</param>
    public DistanceJointDef(
        Body bodyA,
        Body bodyB,
        Vec2 anchorA,
        Vec2 anchorB,
        float? length = null,
        bool? enableSpring = null,
        float? hertz = null,
        float? dampingRatio = null,
        bool? enableLimit = null,
        float? minLength = null,
        float? maxLength = null,
        bool? enableMotor = null,
        float? maxMotorForce = null,
        float? motorSpeed = null,
        bool? collideConnected = null,
        object? userData = null)
    {
        BodyA = bodyA;
        BodyB = bodyB;
        LocalAnchorA = anchorA;
        LocalAnchorB = anchorB;
        Length = length ?? Length;
        EnableSpring = enableSpring ?? EnableSpring;
        Hertz = hertz ?? Hertz;
        DampingRatio = dampingRatio ?? DampingRatio;
        EnableLimit = enableLimit ?? EnableLimit;
        MinLength = minLength ?? MinLength;
        MaxLength = maxLength ?? MaxLength;
        EnableMotor = enableMotor ?? EnableMotor;
        MaxMotorForce = maxMotorForce ?? MaxMotorForce;
        MotorSpeed = motorSpeed ?? MotorSpeed;
        CollideConnected = collideConnected ?? CollideConnected;

        UserData = userData;
    }

    /// <summary>
    /// Construct a distance joint definition with the default values
    /// </summary>
    public DistanceJointDef()
    {
        _internal = new();
    }
}
