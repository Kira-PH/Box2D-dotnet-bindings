using JetBrains.Annotations;
using System;

namespace Box2D;

/// <summary>
/// A mouse joint is used to make a point on a body track a specified world point.<br/>
///
/// This a soft constraint and allows the constraint to stretch without
/// applying huge forces. This also applies rotation constraint heuristic to improve control.
/// </summary>
[PublicAPI]
[Obsolete("Mouse joints were removed in Box2D 3.2. Use MotorJointDef.Create() with linear spring settings and local frames.", true)]
public sealed class MouseJointDef
{
    //! \internal
    internal MouseJointDefInternal _internal = new();
    
    /// <summary>
    /// The first attached body.
    /// </summary>
    /// <remarks>
    /// <para>This is assumed to be static.</para>
    /// </remarks>
    public ref Body BodyA => ref _internal.BodyA;

    /// <summary>
    /// The second attached body.
    /// </summary>
    public ref Body BodyB => ref _internal.BodyB;

    /// <summary>
    /// The initial target point in world space
    /// </summary>
    public ref Vec2 Target => ref _internal.Target;

    /// <summary>
    /// Stiffness in hertz
    /// </summary>
    public ref float Hertz => ref _internal.Hertz;

    /// <summary>
    /// Damping ratio, non-dimensional
    /// </summary>
    public ref float DampingRatio => ref _internal.DampingRatio;

    /// <summary>
    /// Maximum force, typically in newtons
    /// </summary>
    public ref float MaxForce => ref _internal.MaxForce;

    /// <summary>
    /// Set this flag to true if the attached bodies should collide.
    /// </summary>
    public bool CollideConnected
    {
        get => _internal.CollideConnected != 0;
        set => _internal.CollideConnected = (byte)(value ? 1 : 0);
    }

    /// <summary>
    /// Application-defined managed data associated with this joint.
    /// </summary>
    /// <remarks>
    /// <para>The binding stores a managed handle in native user data. Assign null to clear it. Do not replace that native pointer outside the binding or treat it as an ordinary unmanaged context.</para>
    /// </remarks>
    public object? UserData
    {
        get => GetObjectAtPointer(_internal.UserData);
        set => SetObjectAtPointer(ref _internal.UserData, value);
    }
    
    /// <summary>
    /// Construct a mouse joint definition with the supplied values
    /// </summary>
    /// <param name="bodyA">The first attached body</param>
    /// <param name="bodyB">The second attached body</param>
    /// <param name="target">The target point in world space</param>
    /// <param name="hertz">Stiffness in hertz</param>
    /// <param name="dampingRatio">Damping ratio, non-dimensional</param>
    /// <param name="maxForce">Maximum force, typically in newtons</param>
    /// <param name="collideConnected">Set this flag to true if the attached bodies should collide</param>
    /// <param name="userData">User data</param>
    public MouseJointDef(
        Body bodyA,
        Body bodyB,
        Vec2 target,
        float? hertz = null,
        float? dampingRatio = null,
        float? maxForce = null,
        bool? collideConnected = null,
        object? userData = null)
    {
        BodyA = bodyA;
        BodyB = bodyB;
        Target = target;
        Hertz = hertz ?? Hertz;
        DampingRatio = dampingRatio ?? DampingRatio;
        MaxForce = maxForce ?? MaxForce;
        CollideConnected = collideConnected ?? CollideConnected;
        UserData = userData ?? UserData;
    }
    
    /// <summary>
    /// Construct a mouse joint definition with the default values
    /// </summary>
    public MouseJointDef()
    {
        _internal = new();
    }
}
