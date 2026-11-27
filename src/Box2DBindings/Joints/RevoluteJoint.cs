using JetBrains.Annotations;
using System;

namespace Box2D;

/// <summary>
/// A revolute joint allows for relative rotation in the 2D plane with no relative translation.
///
/// The revolute joint is probably the most common joint. It can be used for ragdolls and chains.
/// Also called a <i>hinge</i> or <i>pin</i> joint.
/// </summary>
[PublicAPI]
public sealed partial class RevoluteJoint : Joint
{
    internal RevoluteJoint(JointId id) : base(id)
    { }

    /// <summary>
    /// Enable/disable this revolute joint's spring
    /// </summary>
    /// <param name="enableSpring">True to enable the spring, false to disable the spring</param>
    public void EnableSpring(bool enableSpring) => b2RevoluteJoint_EnableSpring(id, enableSpring ? (byte)1 : (byte)0);

    /// <summary>
    /// Is the revolute angular spring enabled?
    /// </summary>
    public bool SpringEnabled
    {
        get => b2RevoluteJoint_IsSpringEnabled(id) != 0;
        set => EnableSpring(value);
    }

    /// <summary>
    /// This revolute joint's spring stiffness in Hertz
    /// </summary>
    public float SpringHertz
    {
        get => b2RevoluteJoint_GetSpringHertz(id);
        set => b2RevoluteJoint_SetSpringHertz(id, value);
    }

    /// <summary>
    /// This revolute joint's spring damping ratio, non-dimensional
    /// </summary>
    public float SpringDampingRatio
    {
        get => b2RevoluteJoint_GetSpringDampingRatio(id);
        set => b2RevoluteJoint_SetSpringDampingRatio(id, value);
    }
    
    
    /// <summary>
    /// This revolute joint's spring target angle, radians
    /// </summary>
    public float TargetAngle
    {
        get => b2RevoluteJoint_GetTargetAngle(id);
        set => b2RevoluteJoint_SetTargetAngle(id, value);
    }

    /// <summary>
    /// Get this revolute joint's current angle in radians.
    /// </summary>
    /// <remarks>
    /// <para>This is the relative rotation of the joint frames.</para>
    /// <para>Use <see cref="CurrentAngle"/> instead.</para>
    /// </remarks>
    [Obsolete("Use CurrentAngle instead.", false)]
    public float Angle => b2RevoluteJoint_GetCurrentAngle(id);

    /// <summary>
    /// Is this revolute joint's limit enabled?
    /// </summary>
    /// <remarks>
    /// <para>Enable/disable the revolute joint limit</para>
    /// </remarks>
    public bool LimitEnabled
    {
        get => b2RevoluteJoint_IsLimitEnabled(id) != 0;
        set => b2RevoluteJoint_EnableLimit(id, value ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// Set this revolute joint's limits in radians.
    /// </summary>
    /// <remarks>
    /// <para>The limits must satisfy lower &lt;= upper, with lower at least -0.99 times <see cref="Constants.PI"/> and upper at most 0.99 times <see cref="Constants.PI"/>.</para>
    /// </remarks>
    /// <param name="lower">The lower limit in radians</param>
    /// <param name="upper">The upper limit in radians</param>
    public void SetLimits(float lower, float upper) => b2RevoluteJoint_SetLimits(id, lower, upper);

    /// <summary>
    /// Get this revolute joint's lower limit in radians
    /// </summary>
    public float LowerLimit => b2RevoluteJoint_GetLowerLimit(id);

    /// <summary>
    /// Get this revolute joint's upper limit in radians
    /// </summary>
    public float UpperLimit => b2RevoluteJoint_GetUpperLimit(id);

    /// <summary>
    /// Is this revolute joint's motor enabled?
    /// </summary>
    /// <remarks>
    /// <para>Enable/disable a revolute joint motor</para>
    /// </remarks>
    public bool MotorEnabled
    {
        get => b2RevoluteJoint_IsMotorEnabled(id) != 0;
        set => b2RevoluteJoint_EnableMotor(id, value ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// Get this revolute joint's motor speed in radians per second
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="TargetMotorSpeed"/> instead.</para>
    /// </remarks>
    [Obsolete("Use TargetMotorSpeed instead.", false)]
    public float MotorSpeed
    {
        get => b2RevoluteJoint_GetTargetMotorSpeed(id);
        set => b2RevoluteJoint_SetTargetMotorSpeed(id, value);
    }

    /// <summary>
    /// Get this revolute joint's current motor torque, usually in newton-meters
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="CurrentMotorTorque"/> instead.</para>
    /// </remarks>
    [Obsolete("Use CurrentMotorTorque instead.", false)]
    public float MotorTorque => b2RevoluteJoint_GetCurrentMotorTorque(id);

    /// <summary>
    /// This revolute joint's maximum motor torque, usually in newton-meters
    /// </summary>
    public float MaxMotorTorque
    {
        get => b2RevoluteJoint_GetMaxMotorTorque(id);
        set => b2RevoluteJoint_SetMaxMotorTorque(id, value);
    }

    /// <summary>
    /// Get this revolute joint's current angle in radians.
    /// </summary>
    /// <remarks>
    /// <para>This is the relative rotation of the joint frames.</para>
    /// </remarks>
    public float CurrentAngle => b2RevoluteJoint_GetCurrentAngle(id);

    /// <summary>
    /// This revolute joint's motor speed in radians per second
    /// </summary>
    public float TargetMotorSpeed
    {
        get => b2RevoluteJoint_GetTargetMotorSpeed(id);
        set => b2RevoluteJoint_SetTargetMotorSpeed(id, value);
    }

    /// <summary>
    /// Get this revolute joint's current motor torque, usually in newton-meters
    /// </summary>
    public float CurrentMotorTorque => b2RevoluteJoint_GetCurrentMotorTorque(id);
}
