using JetBrains.Annotations;

namespace Box2D;

/// <summary>
/// A weld joint fully constrains the relative transform between two bodies while allowing for springiness
/// A weld joint constrains the relative rotation and translation between two bodies. Both rotation and translation
/// can have damped springs.<br/>
/// <b>Note: The accuracy of weld joint is limited by the accuracy of the solver. Long chains of weld joints may flex.</b>
/// </summary>
[PublicAPI]
public sealed partial class WeldJoint : Joint
{
    internal WeldJoint(JointId id) : base(id)
    { }

    /// <summary>
    /// Get this weld joint's linear stiffness in Hertz
    /// </summary>
    /// <remarks>
    /// <para>0 is rigid.</para>
    /// </remarks>
    public float LinearHertz
    {
        get => b2WeldJoint_GetLinearHertz(id);
        set => b2WeldJoint_SetLinearHertz(id, value);
    }

    /// <summary>
    /// This weld joint's linear damping ratio (non-dimensional)
    /// </summary>
    public float LinearDampingRatio
    {
        get => b2WeldJoint_GetLinearDampingRatio(id);
        set => b2WeldJoint_SetLinearDampingRatio(id, value);
    }

    /// <summary>
    /// Get this weld joint's angular stiffness in Hertz
    /// </summary>
    /// <remarks>
    /// <para>0 is rigid.</para>
    /// </remarks>
    public float AngularHertz
    {
        get => b2WeldJoint_GetAngularHertz(id);
        set => b2WeldJoint_SetAngularHertz(id, value);
    }

    /// <summary>
    /// Get this weld joint's angular damping ratio, non-dimensional
    /// </summary>
    public float AngularDampingRatio
    {
        get => b2WeldJoint_GetAngularDampingRatio(id);
        set => b2WeldJoint_SetAngularDampingRatio(id, value);
    }
}
