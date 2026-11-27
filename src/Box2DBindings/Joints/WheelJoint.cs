using JetBrains.Annotations;
using System;

namespace Box2D;

/// <summary>
/// The wheel joint can be used to simulate wheels on vehicles.
/// </summary>
/// <remarks>
/// <para>The wheel joint restricts body B to move along a local axis in body A.</para>
/// <para>Body B is free to rotate.</para>
/// <para>Supports a linear spring, linear limits, and a rotational motor.</para>
/// </remarks>
[PublicAPI]
public sealed partial class WheelJoint : Joint
{
    internal WheelJoint(JointId id) : base(id)
    { }
    
    /// <summary>
    /// Enable/disable this wheel joint's spring
    /// </summary>
    /// <param name="enableSpring">True to enable the spring, false to disable the spring</param>
    public void EnableSpring(bool enableSpring) => b2WheelJoint_EnableSpring(id, enableSpring ? (byte)1 : (byte)0);
    
    /// <summary>
    /// Is this wheel joint's spring enabled?
    /// </summary>
    public bool SpringEnabled
    {
        get => b2WheelJoint_IsSpringEnabled(id) != 0;
        set => EnableSpring(value);
    }

    /// <summary>
    /// This wheel joint's stiffness in Hertz
    /// </summary>
    public float SpringHertz
    {
        get => b2WheelJoint_GetSpringHertz(id);
        set => b2WheelJoint_SetSpringHertz(id, value);
    }
    
    /// <summary>
    /// This wheel joint's damping ratio, non-dimensional
    /// </summary>
    public float SpringDampingRatio
    {
        get => b2WheelJoint_GetSpringDampingRatio(id);
        set => b2WheelJoint_SetSpringDampingRatio(id, value);
    }
    
    /// <summary>
    /// Is this wheel joint's limit enabled?
    /// </summary>
    /// <remarks>
    /// <para>Enable/disable the wheel joint limit</para>
    /// </remarks>
    public bool LimitEnabled
    {
        get => b2WheelJoint_IsLimitEnabled(id) != 0;
        set => b2WheelJoint_EnableLimit(id, value ? (byte)1 : (byte)0);
    }
    
    /// <summary>
    /// Set this wheel joint's limits
    /// </summary>
    /// <param name="lower">The lower limit</param>
    /// <param name="upper">The upper limit</param>
    public void SetLimits(float lower, float upper) => b2WheelJoint_SetLimits(id, lower, upper);
    
    /// <summary>
    /// Get this wheel joint's lower limit
    /// </summary>
    public float LowerLimit => b2WheelJoint_GetLowerLimit(id);
    
    /// <summary>
    /// Get this wheel joint's upper limit
    /// </summary>
    public float UpperLimit => b2WheelJoint_GetUpperLimit(id);
    
    /// <summary>
    /// Is this wheel joint's motor enabled?
    /// </summary>
    /// <remarks>
    /// <para>Enable/disable the wheel joint motor</para>
    /// </remarks>
    public bool MotorEnabled
    {
        get => b2WheelJoint_IsMotorEnabled(id) != 0;
        set => b2WheelJoint_EnableMotor(id, value ? (byte)1 : (byte)0);
    }
    
    /// <summary>
    /// Get this wheel joint's motor speed in radians per second
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="TargetMotorSpeed"/> instead.</para>
    /// </remarks>
    [Obsolete("Use TargetMotorSpeed instead.", false)]
    public float MotorSpeed
    {
        get => b2WheelJoint_GetTargetMotorSpeed(id);
        set => b2WheelJoint_SetTargetMotorSpeed(id, value);
    }
    
    /// <summary>
    /// This wheel joint's maximum motor torque, usually in newton-meters
    /// </summary>
    public float MaxMotorTorque
    {
        get => b2WheelJoint_GetMaxMotorTorque(id);
        set => b2WheelJoint_SetMaxMotorTorque(id, value);
    }
    
    /// <summary>
    /// Get this wheel joint's current motor torque, usually in newton-meters
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="CurrentMotorTorque"/> instead.</para>
    /// </remarks>
    [Obsolete("Use CurrentMotorTorque instead.", false)]
    public float MotorTorque => b2WheelJoint_GetCurrentMotorTorque(id);

    /// <summary>
    /// This wheel joint's motor speed in radians per second
    /// </summary>
    public float TargetMotorSpeed
    {
        get => b2WheelJoint_GetTargetMotorSpeed(id);
        set => b2WheelJoint_SetTargetMotorSpeed(id, value);
    }

    /// <summary>
    /// Get this wheel joint's current motor torque, usually in newton-meters
    /// </summary>
    public float CurrentMotorTorque => b2WheelJoint_GetCurrentMotorTorque(id);
}