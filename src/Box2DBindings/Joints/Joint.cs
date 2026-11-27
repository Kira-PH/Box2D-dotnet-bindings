using JetBrains.Annotations;
using System;

namespace Box2D;

/// <summary>
/// Joints allow you to connect rigid bodies together while allowing various forms of relative motions.
/// </summary>
[PublicAPI]
public partial class Joint
{
    internal JointId id;

    internal Joint(JointId id)
    {
        this.id = id;
    }

    internal static Joint GetJoint(JointId id)
    {
        JointType t = GetManagedJointType(id);
        switch (t)
        {
            case JointType.Distance:
                return new DistanceJoint(id);
            case JointType.Motor:
                return new MotorJoint(id);
            case JointType.Prismatic:
                return new PrismaticJoint(id);
            case JointType.Revolute:
                return new RevoluteJoint(id);
            case JointType.Weld:
                return new WeldJoint(id);
            case JointType.Wheel:
                return new WheelJoint(id);
            case JointType.Filter:
                return new(id);
            case JointType.Mover: return new MoverJoint(id);
            case JointType.Pogo: return new PogoJoint(id);
            default:
                throw new NotSupportedException($"Joint type {t} is not supported");

        }
    }
    
    /// <summary>
    /// <see cref="Destroy"/> this joint.
    /// </summary>
    public void Destroy()
    {
        if (!Valid) return;
        nint userDataPtr = b2Joint_GetUserData(id);
        FreeHandle(ref userDataPtr);
        b2Joint_SetUserData(id, 0);

        b2DestroyJoint(id);
    }

    /// <summary>
    /// Joint identifier validation.
    /// </summary>
    /// <remarks>
    /// <para>Provides validation for up to 64K allocations.</para>
    /// </remarks>
    public bool Valid => b2Joint_IsValid(id) != 0;

    /// <summary>
    /// Managed joint kind corresponding to this native joint.
    /// </summary>
    /// <remarks>
    /// <para>Managed enum values preserve the earlier binding's numeric assignments; Box2D 3.2 native enum values are translated at the boundary. Do not pass these numeric values directly to native code.</para>
    /// </remarks>
    /// <exception cref="InvalidOperationException">The joint is invalid.</exception>
    public JointType Type => Valid ? GetManagedJointType(id) : throw new InvalidOperationException("Joint is not valid");

    /// <summary>
    /// Get body A id on this joint
    /// </summary>
    public Body BodyA => Valid ? b2Joint_GetBodyA(id) : throw new InvalidOperationException("Joint is not valid");

    /// <summary>
    /// Get body B id on this joint
    /// </summary>
    public Body BodyB => Valid ? b2Joint_GetBodyB(id) : throw new InvalidOperationException("Joint is not valid");

    /// <summary>
    /// Get the world that owns this joint
    /// </summary>
    public World World => Valid ? World.GetWorld(b2Joint_GetWorld(id)) : throw new InvalidOperationException("Joint is not valid");

    /// <summary>
    /// The local anchor on body A
    /// </summary>
    [Obsolete("Use LocalFrameA.Position instead.", false)]
    public Vec2 LocalAnchorA
    {
        get => Valid ? b2Joint_GetLocalAnchorA(id) : throw new InvalidOperationException("Joint is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Joint is not valid");
            b2Joint_SetLocalAnchorA(id, value);
        }
    }

    /// <summary>
    /// The local anchor on body B
    /// </summary>
    [Obsolete("Use LocalFrameB.Position instead.", false)]
    public Vec2 LocalAnchorB
    {
        get => Valid ? b2Joint_GetLocalAnchorB(id) : throw new InvalidOperationException("Joint is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Joint is not valid");
            b2Joint_SetLocalAnchorB(id, value);
        }
    }

    /// <summary>
    /// Whether collision is allowed between the connected bodies.
    /// </summary>
    public bool CollideConnected
    {
        get => Valid ? b2Joint_GetCollideConnected(id) != 0 : throw new InvalidOperationException("Joint is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Joint is not valid");
            b2Joint_SetCollideConnected(id, value ? (byte)1 : (byte)0);
        }
    }

    /// <summary>
    /// Application-defined managed data associated with this joint.
    /// </summary>
    /// <remarks>
    /// <para>The binding stores a managed handle in native user data. Assign null to clear it. Do not replace that native pointer outside the binding or treat it as an ordinary unmanaged context.</para>
    /// </remarks>
    public object? UserData
    {
        get => Valid ? GetObjectAtPointer(b2Joint_GetUserData, id) : throw new InvalidOperationException("Joint is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Joint is not valid");
            SetObjectAtPointer(b2Joint_GetUserData, b2Joint_SetUserData, id, value);
        }
    }

    /// <summary>
    /// Wake the bodies connected to this joint
    /// </summary>
    public void WakeBodies() => b2Joint_WakeBodies(id);

    /// <summary>
    /// Get the current constraint force for this joint.
    /// </summary>
    /// <remarks>
    /// <para>Usually in Newtons.</para>
    /// </remarks>
    public Vec2 ConstraintForce => Valid ? b2Joint_GetConstraintForce(id) : throw new InvalidOperationException("Joint is not valid");

    /// <summary>
    /// Get the current constraint torque for this joint.
    /// </summary>
    /// <remarks>
    /// <para>Usually in Newton * meters.</para>
    /// </remarks>
    public float ConstraintTorque => Valid ? b2Joint_GetConstraintTorque(id) : throw new InvalidOperationException("Joint is not valid");

    /// <summary>
    /// Get the current linear separation error for this joint.
    /// </summary>
    /// <remarks>
    /// <para>Does not consider admissible movement.</para>
    /// <para>Usually in meters.</para>
    /// </remarks>
    public float LinearSeparation => Valid ? b2Joint_GetLinearSeparation(id) : throw new InvalidOperationException("Joint is not valid");

    /// <summary>
    /// Get the current angular separation error for this joint.
    /// </summary>
    /// <remarks>
    /// <para>Does not consider admissible movement.</para>
    /// <para>Radians.</para>
    /// <para>Usually in meters.</para>
    /// </remarks>
    public float AngularSeparation => Valid ? b2Joint_GetAngularSeparation(id) : throw new InvalidOperationException("Joint is not valid");

    /// <summary>
    /// The reference angle in radians for joints that support it.
    /// </summary>
    [Obsolete("Use LocalFrameA.Rotation and LocalFrameB.Rotation instead.", false)]
    public float ReferenceAngle
    {
        get => Valid ? b2Joint_GetReferenceAngle(id) : throw new InvalidOperationException("Joint is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Joint is not valid");
            float angleInRadians = MathF.IEEERemainder(value, MathF.PI * 2);
            b2Joint_SetReferenceAngle(id, angleInRadians);
        }
    }

    /// <summary>
    /// The local axis on body A for joints that support it.
    /// </summary>
    [Obsolete("Use LocalFrameA.Rotation instead.", false)]
    public Vec2 LocalAxisA
    {
        get => Valid ? b2Joint_GetLocalAxisA(id) : throw new InvalidOperationException("Joint is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Joint is not valid");
            b2Joint_SetLocalAxisA(id, value);
        }
    }

    /// <summary>
    /// Advanced tuning for this joint's constraints: frequency in cycles per second and a non-dimensional damping ratio.
    /// </summary>
    /// <remarks>
    /// <para>This controls the native joint constraint solver. Set the pair together when changing solver tuning.</para>
    /// </remarks>
    public (float hertz, float dampingRatio) ConstraintTuning
    {
        get 
        {
            if (!Valid)
                throw new InvalidOperationException("Joint is not valid");
            b2Joint_GetConstraintTuning(id, out float hertz, out float dampingRatio);
            return (hertz, dampingRatio);
        }
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Joint is not valid");
            b2Joint_SetConstraintTuning(id, value.hertz, value.dampingRatio);
        }
    }
    
    /// <summary>
    /// Get the local frame on bodyA
    /// </summary>
    public Transform LocalFrameA { get => b2Joint_GetLocalFrameA(id); set => b2Joint_SetLocalFrameA(id, value); }
    /// <summary>
    /// Get the local frame on bodyB
    /// </summary>
    public Transform LocalFrameB { get => b2Joint_GetLocalFrameB(id); set => b2Joint_SetLocalFrameB(id, value); }
    /// <summary>
    /// Get the force threshold for joint events (Newtons)
    /// </summary>
    public float ForceThreshold { get => b2Joint_GetForceThreshold(id); set => b2Joint_SetForceThreshold(id, value); }
    /// <summary>
    /// Get the torque threshold for joint events (N-m)
    /// </summary>
    public float TorqueThreshold { get => b2Joint_GetTorqueThreshold(id); set => b2Joint_SetTorqueThreshold(id, value); }
}
