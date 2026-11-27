using JetBrains.Annotations;
using System;

namespace Box2D;

/// <summary>
/// A prismatic joint allows for translation along a single axis with no rotation.
///
/// The prismatic joint is useful for things like pistons and moving platforms, where you want a body to translate
/// along an axis and have no rotation. Also called a <i>slider</i> joint.
/// </summary>
[PublicAPI]
public sealed partial class PrismaticJoint : Joint
{
    internal PrismaticJoint(JointId id) : base(id)
    { }


    /// <summary>
    /// Is this prismatic joint's spring enabled or not?
    /// </summary>
    /// <remarks>
    /// <para>Enable/disable the joint spring.</para>
    /// </remarks>
    public bool SpringEnabled
    {
        get => b2PrismaticJoint_IsSpringEnabled(id) != 0;
        set => b2PrismaticJoint_EnableSpring(id, value ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// This prismatic joint's stiffness in Hertz
    /// </summary>
    /// <remarks>
    /// <para>This should usually be less than a quarter of the simulation rate. For example, if the simulation runs at 60Hz then the joint stiffness should be 15Hz or less.</para>
    /// </remarks>
    public float SpringHertz
    {
        get => b2PrismaticJoint_GetSpringHertz(id);
        set => b2PrismaticJoint_SetSpringHertz(id, value);
    }

    /// <summary>
    /// Get the prismatic spring damping ratio (non-dimensional)
    /// </summary>
    public float SpringDampingRatio
    {
        get => b2PrismaticJoint_GetSpringDampingRatio(id);
        set => b2PrismaticJoint_SetSpringDampingRatio(id, value);
    }
    
    
    /// <summary>
    /// This prismatic joint's spring target translation, usually in meters
    /// </summary>
    public float TargetTranslation
    {
        get => b2PrismaticJoint_GetTargetTranslation(id);
        set => b2PrismaticJoint_SetTargetTranslation(id, value);
    }

    /// <summary>
    /// Is this prismatic joint's limit enabled?
    /// </summary>
    /// <remarks>
    /// <para>Enable/disable a prismatic joint limit</para>
    /// </remarks>
    public bool LimitEnabled
    {
        get => b2PrismaticJoint_IsLimitEnabled(id) != 0;
        set => b2PrismaticJoint_EnableLimit(id, value ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// Set this prismatic joint's limits
    /// </summary>
    /// <param name="lower">The lower prismatic joint limit</param>
    /// <param name="upper">The upper prismatic joint limit</param>
    public void SetLimits(float lower, float upper) => b2PrismaticJoint_SetLimits(id, lower, upper);
    
    /// <summary>
    /// Get this prismatic joint's lower limit
    /// </summary>
    public float LowerLimit => b2PrismaticJoint_GetLowerLimit(id);
    
    /// <summary>
    /// Get this prismatic joint's upper limit
    /// </summary>
    public float UpperLimit => b2PrismaticJoint_GetUpperLimit(id);

    /// <summary>
    /// Is this prismatic joint's motor enabled?
    /// </summary>
    /// <remarks>
    /// <para>Enable/disable a prismatic joint motor</para>
    /// </remarks>
    public bool MotorEnabled
    {
        get => b2PrismaticJoint_IsMotorEnabled(id) != 0;
        set => b2PrismaticJoint_EnableMotor(id, value ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// Get this prismatic joint's motor speed, usually in meters per second
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="TargetMotorSpeed"/> instead.</para>
    /// </remarks>
    [Obsolete("Use TargetMotorSpeed instead.", false)]
    public float MotorSpeed
    {
        get => b2PrismaticJoint_GetTargetMotorSpeed(id);
        set => b2PrismaticJoint_SetTargetMotorSpeed(id, value);
    }

    /// <summary>
    /// This prismatic joint's maximum motor force, usually in newtons
    /// </summary>
    public float MaxMotorForce
    {
        get => b2PrismaticJoint_GetMaxMotorForce(id);
        set => b2PrismaticJoint_SetMaxMotorForce(id, value);
    }
    
    /// <summary>
    /// Get this prismatic joint's current motor force, usually in newtons
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="CurrentMotorForce"/> instead.</para>
    /// </remarks>
    [Obsolete("Use CurrentMotorForce instead.", false)]
    public float MotorForce => b2PrismaticJoint_GetCurrentMotorForce(id);

    /// <summary>
    /// Get this joint's current translation, usually in meters.
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="CurrentTranslation"/> instead.</para>
    /// </remarks>
    [Obsolete("Use CurrentTranslation instead.", false)]
    public float Translation =>  b2PrismaticJoint_GetCurrentTranslation(id);

    /// <summary>
    /// Get this joint's current translation velocity, usually in meters per second.
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="CurrentSpeed"/> instead.</para>
    /// </remarks>
    [Obsolete("Use CurrentSpeed instead.", false)]
    public float Speed => b2PrismaticJoint_GetCurrentSpeed(id);

    /// <summary>
    /// Get this joint's current translation, usually in meters.
    /// </summary>
    public float CurrentTranslation =>  b2PrismaticJoint_GetCurrentTranslation(id);

    /// <summary>
    /// Get this joint's current translation velocity, usually in meters per second.
    /// </summary>
    public float CurrentSpeed => b2PrismaticJoint_GetCurrentSpeed(id);

    /// <summary>
    /// This prismatic joint's motor speed, usually in meters per second
    /// </summary>
    public float TargetMotorSpeed
    {
        get => b2PrismaticJoint_GetTargetMotorSpeed(id);
        set => b2PrismaticJoint_SetTargetMotorSpeed(id, value);
    }

    /// <summary>
    /// Get this prismatic joint's current motor force, usually in newtons
    /// </summary>
    public float CurrentMotorForce => b2PrismaticJoint_GetCurrentMotorForce(id);
}
