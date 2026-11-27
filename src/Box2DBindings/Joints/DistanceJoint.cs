using JetBrains.Annotations;
using System;

namespace Box2D;

/// <summary>
/// A distance joint.<br/>
/// This requires defining an anchor point on both
/// bodies and the non-zero distance of the distance joint. The definition uses
/// local anchor points so that the initial configuration can violate the
/// constraint slightly. This helps when saving and loading a game.
/// </summary>
[PublicAPI]
public sealed partial class DistanceJoint : Joint
{
    internal DistanceJoint(JointId id) : base(id)
    { }

    /// <summary>
    /// Get the rest length of this distance joint
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="RestLength"/> instead.</para>
    /// </remarks>
    [Obsolete("Use RestLength instead.", false)]
    public float Length
    {
        get => b2DistanceJoint_GetRestLength(id);
        set => b2DistanceJoint_SetRestLength(id, value);
    }

    /// <summary>
    /// Enable/disable this distance joint's spring.
    /// </summary>
    /// <remarks>
    /// <para>When disabled the distance joint is rigid.</para>
    /// </remarks>
    /// <param name="enableSpring">True to enable the spring, false to disable the spring</param>
    public void EnableSpring(bool enableSpring) => b2DistanceJoint_EnableSpring(id, enableSpring ? (byte)1 : (byte)0);

    /// <summary>
    /// Is this distance joint's spring enabled?
    /// </summary>
    public bool SpringEnabled
    {
        get => b2DistanceJoint_IsSpringEnabled(id) != 0;
        set => EnableSpring(value);
    }

    /// <summary>
    /// Get the spring Hertz
    /// </summary>
    /// <remarks>
    /// <para>Set the spring stiffness in Hertz</para>
    /// </remarks>
    public float SpringHertz
    {
        get => b2DistanceJoint_GetSpringHertz(id);
        set => b2DistanceJoint_SetSpringHertz(id, value);
    }

    /// <summary>
    /// Get the spring damping ratio
    /// </summary>
    /// <remarks>
    /// <para>Set the spring damping ratio, non-dimensional</para>
    /// </remarks>
    public float SpringDampingRatio
    {
        get => b2DistanceJoint_GetSpringDampingRatio(id);
        set => b2DistanceJoint_SetSpringDampingRatio(id, value);
    }

    /// <summary>
    /// Whether this distance joint's limit is enabled.
    /// </summary>
    /// <remarks>
    /// <para>The limit applies only when the spring is enabled. Otherwise, the joint is rigid and the limit has no effect.</para>
    /// </remarks>
    public bool LimitEnabled
    {
        get => b2DistanceJoint_IsLimitEnabled(id) != 0;
        set => b2DistanceJoint_EnableLimit(id, value ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// Set the minimum and maximum length parameters of this distance joint
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="SetLimits"/> instead.</para>
    /// </remarks>
    /// <param name="minLength">The minimum length</param>
    /// <param name="maxLength">The maximum length</param>
    [Obsolete("Use SetLimits instead.", false)]
    public void SetLengthRange(float minLength, float maxLength) => b2DistanceJoint_SetLimits(id, minLength, maxLength);

    /// <summary>
    /// Get this distance joint's minimum length
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="LowerLimit"/> instead.</para>
    /// </remarks>
    [Obsolete("Use LowerLimit instead.", false)]
    public float MinLength => b2DistanceJoint_GetLowerLimit(id);

    /// <summary>
    /// Get this distance joint's maximum length
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="UpperLimit"/> instead.</para>
    /// </remarks>
    [Obsolete("Use UpperLimit instead.", false)]
    public float MaxLength => b2DistanceJoint_GetUpperLimit(id);

    /// <summary>
    /// Get the current length of this distance joint
    /// </summary>
    public float CurrentLength => b2DistanceJoint_GetCurrentLength(id);

    /// <summary>
    /// Is this distance joint's motor enabled?
    /// </summary>
    /// <remarks>
    /// <para>Enable/disable the distance joint motor</para>
    /// </remarks>
    public bool MotorEnabled
    {
        get => b2DistanceJoint_IsMotorEnabled(id) != 0;
        set => b2DistanceJoint_EnableMotor(id, value ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// Get this distance joint's motor speed, usually in meters per second
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="TargetMotorSpeed"/> instead.</para>
    /// </remarks>
    [Obsolete("Use TargetMotorSpeed instead.", false)]
    public float MotorSpeed
    {
        get => b2DistanceJoint_GetTargetMotorSpeed(id);
        set => b2DistanceJoint_SetTargetMotorSpeed(id, value);
    }

    /// <summary>
    /// This distance joint's maximum motor force, usually in newtons
    /// </summary>
    public float MaxMotorForce
    {
        get => b2DistanceJoint_GetMaxMotorForce(id);
        set => b2DistanceJoint_SetMaxMotorForce(id, value);
    }

    /// <summary>
    /// Get this distance joint's current motor force, usually in newtons
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="CurrentMotorForce"/> instead.</para>
    /// </remarks>
    [Obsolete("Use CurrentMotorForce instead.", false)]
    public float MotorForce => b2DistanceJoint_GetCurrentMotorForce(id);

    /// <summary>
    /// The rest length of this distance joint
    /// </summary>
    public float RestLength
    {
        get => b2DistanceJoint_GetRestLength(id);
        set => b2DistanceJoint_SetRestLength(id, value);
    }

    /// <summary>
    /// Get this distance joint's minimum length
    /// </summary>
    public float LowerLimit => b2DistanceJoint_GetLowerLimit(id);

    /// <summary>
    /// Get this distance joint's maximum length
    /// </summary>
    public float UpperLimit => b2DistanceJoint_GetUpperLimit(id);

    /// <summary>
    /// This distance joint's motor speed, usually in meters per second
    /// </summary>
    public float TargetMotorSpeed
    {
        get => b2DistanceJoint_GetTargetMotorSpeed(id);
        set => b2DistanceJoint_SetTargetMotorSpeed(id, value);
    }

    /// <summary>
    /// Get this distance joint's current motor force, usually in newtons
    /// </summary>
    public float CurrentMotorForce => b2DistanceJoint_GetCurrentMotorForce(id);
    /// <summary>
    /// Set the minimum and maximum length parameters of this distance joint
    /// </summary>
    /// <param name="lower">Minimum permitted length, usually in meters; clamped to a stable minimum.</param>
    /// <param name="upper">Maximum permitted length, usually in meters; must be at least the minimum length.</param>
    public void SetLimits(float lower, float upper) => b2DistanceJoint_SetLimits(id, lower, upper);
    /// <summary>
    /// Lower tension and upper compression force limits for the distance spring, usually in newtons.
    /// </summary>
    /// <remarks>
    /// <para>Lower controls the tension the spring can sustain; Upper controls the compression. These limits apply to the spring when it is enabled.</para>
    /// </remarks>
    public (float Lower, float Upper) SpringForceRange
    {
        get { b2DistanceJoint_GetSpringForceRange(id, out float lower, out float upper); return (lower, upper); }
        set => b2DistanceJoint_SetSpringForceRange(id, value.Lower, value.Upper);
    }
    /// <summary>
    /// Get the current spring force.
    /// </summary>
    public float SpringForce => b2DistanceJoint_GetSpringForce(id);
}
