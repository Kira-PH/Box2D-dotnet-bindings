using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Initialize common joint settings with the Box2D defaults.
/// </summary>
/// <remarks>
/// <para>Set <see cref="BodyA"/> and <see cref="BodyB"/> and the two local joint frames before creating a joint. The managed initializer obtains the common defaults from the native distance-joint definition.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public struct JointDef
{
    /// <summary>
    /// Initialize common joint settings with the Box2D defaults.
    /// </summary>
    /// <remarks>
    /// <para>Set <see cref="BodyA"/> and <see cref="BodyB"/> and the two local joint frames before creating a joint. The managed initializer obtains the common defaults from the native distance-joint definition.</para>
    /// </remarks>
    public JointDef() { this = new DistanceJointDefInternal().Base; }

    internal nint UserData;
    /// <summary>
    /// The first attached body
    /// </summary>
    public Body BodyA;
    /// <summary>
    /// The second attached body
    /// </summary>
    public Body BodyB;
    /// <summary>
    /// The first local joint frame
    /// </summary>
    /// <remarks>
    /// <para>Position and rotation are expressed in body A's local frame.</para>
    /// </remarks>
    public Transform LocalFrameA;
    /// <summary>
    /// The second local joint frame
    /// </summary>
    /// <remarks>
    /// <para>Position and rotation are expressed in body B's local frame.</para>
    /// </remarks>
    public Transform LocalFrameB;
    /// <summary>
    /// Force threshold for joint events
    /// </summary>
    /// <remarks>
    /// <para>Usually measured in newtons. An awake joint exceeding its force or torque threshold is reported through <see cref="World.JointEvents"/>; the event does not include the measured force or torque.</para>
    /// </remarks>
    public float ForceThreshold;
    /// <summary>
    /// Torque threshold for joint events
    /// </summary>
    /// <remarks>
    /// <para>Usually measured in newton-meters. An awake joint exceeding its force or torque threshold is reported through <see cref="World.JointEvents"/>; the event does not include the measured force or torque.</para>
    /// </remarks>
    public float TorqueThreshold;
    /// <summary>
    /// Constraint hertz (advanced feature)
    /// </summary>
    /// <remarks>
    /// <para>An advanced solver setting, measured in cycles per second.</para>
    /// </remarks>
    public float ConstraintHertz;
    /// <summary>
    /// Constraint damping ratio (advanced feature)
    /// </summary>
    /// <remarks>
    /// <para>An advanced solver setting. The damping ratio is non-dimensional.</para>
    /// </remarks>
    public float ConstraintDampingRatio;
    /// <summary>
    /// Debug draw scale
    /// </summary>
    /// <remarks>
    /// <para>Controls the joint's size in debug drawing.</para>
    /// </remarks>
    public float DrawScale;
    internal byte collideConnected;
    /// <summary>
    /// Set this flag to true if the attached bodies should collide
    /// </summary>
    public bool CollideConnected { get => collideConnected != 0; set => collideConnected = value ? (byte)1 : (byte)0; }
}
