using Box2D.Comparers;
using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// A Box2D physics body.
/// </summary>
/// <remarks>
/// <para>The body's transform is the base transform for all shapes attached to this body.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public partial struct Body : IEquatable<Body>, IComparable<Body>
{
    internal int index1;
    internal ushort world0;
    internal ushort generation;
    
    /// <summary>
    /// Create a body in the supplied world using the supplied <see cref="BodyDef"/>
    /// </summary>
    /// <param name="world">The world in which to create the body</param>
    /// <param name="def">The <see cref="BodyDef"/> to use to create the body</param>
    public Body(World world, BodyDef def)
    {
        this = world.CreateBody(def);
    }

    /// <summary>
    /// Default comparer for <see cref="Body"/> instances.
    /// </summary>
    /// <remarks>
    /// <para>This is used for sorting and comparing <see cref="Body"/> instances.</para>
    /// <para>Using the default comparer is recommended to avoid boxing and unboxing overhead.</para>
    /// </remarks>
    public static IComparer<Body> DefaultComparer { get; } = BodyComparer.Instance;

    /// <summary>
    /// Default equality comparer for <see cref="Body"/> instances.
    /// </summary>
    /// <remarks>
    /// <para>This is used for comparing <see cref="Body"/> instances.</para>
    /// <para>Using the default equality comparer is recommended to avoid boxing and unboxing overhead.</para>
    /// </remarks>
    public static IEqualityComparer<Body> DefaultEqualityComparer { get; } = BodyComparer.Instance;

    /// <summary>
    /// Check if two <see cref="Body"/> objects represent the same <see cref="Body"/>.
    /// </summary>
    /// <param name="other">The other <see cref="Body"/> object to compare with</param>
    /// <returns>True if the two <see cref="Body"/> objects are equal, false otherwise</returns>
    public bool Equals(Body other) => index1 == other.index1 && world0 == other.world0 && generation == other.generation;

    /// <summary>
    /// Check if this <see cref="Body"/> object is equal to another object.
    /// </summary>
    /// <param name="obj">The object to compare with</param>
    /// <returns>True if the object is a <see cref="Body"/> and equal to this <see cref="Body"/>, false otherwise</returns>
    public override bool Equals(object? obj) => obj is Body other && Equals(other);

    /// <summary>
    /// Get the hash code for this <see cref="Body"/> object.
    /// </summary>
    /// <returns>The hash code for this <see cref="Body"/> object</returns>
    public override int GetHashCode() => HashCode.Combine(index1, world0, generation);

    // equality operator
    /// <summary>
    /// Check if two <see cref="Body"/> objects are equal.
    /// </summary>
    /// <param name="left">The first <see cref="Body"/> object</param>
    /// <param name="right">The second <see cref="Body"/> object</param>
    /// <returns>True if the two <see cref="Body"/> objects are equal, false otherwise</returns>
    public static bool operator ==(Body left, Body right) => left.Equals(right);

    /// <summary>
    /// Check if two <see cref="Body"/> objects are not equal
    /// </summary>
    /// <param name="left">The first <see cref="Body"/> object</param>
    /// <param name="right">The second <see cref="Body"/> object</param>
    /// <returns>True if the two <see cref="Body"/> objects are not equal, false otherwise</returns>
    public static bool operator !=(Body left, Body right) => !(left == right);

    /// <summary>
    /// Check if this <see cref="Body"/> object refers to the same <see cref="Body"/> as another <see cref="Body"/> object.
    /// </summary>
    /// <param name="other">The other <see cref="Body"/> object to compare with</param>
    /// <returns>True if this <see cref="Body"/> object refers to the same <see cref="Body"/> as the other <see cref="Body"/> object, false otherwise</returns>
    public bool ReferenceEquals(Body other) => this == other;

    /// <summary>
    /// Compare this <see cref="Body"/> object with another <see cref="Body"/> object.
    /// </summary>
    /// <param name="other">The other <see cref="Body"/> object to compare with</param>
    /// <returns>A negative number if this <see cref="Body"/> object should be ordered before the other <see cref="Body"/> object,
    /// a positive number if this <see cref="Body"/> object should be ordered after the other <see cref="Body"/> object,
    /// or zero if they are equal</returns>
    public int CompareTo(Body other)
    {
        int index1Comparison = index1.CompareTo(other.index1);
        if (index1Comparison != 0)
            return index1Comparison;
        int world0Comparison = world0.CompareTo(other.world0);
        if (world0Comparison != 0)
            return world0Comparison;
        return generation.CompareTo(other.generation);
    }
    
    /// <summary>
    /// <see cref="Destroy"/> a rigid body given an id.
    /// </summary>
    /// <remarks>
    /// <para>This destroys all shapes and joints attached to the body.</para>
    /// <para>Do not keep references to the associated shapes and joints.</para>
    /// </remarks>
    public void Destroy()
    {
        if (!Valid) return;
        // remove self from world
        World.bodies.Remove(this);
        // dealloc user data
        nint userDataPtr = b2Body_GetUserData(this);
        FreeHandle(ref userDataPtr);
        b2Body_SetUserData(this, 0);

        b2DestroyBody(this);

    }

    /// <summary>
    /// Body identifier validation.
    /// </summary>
    /// <remarks>
    /// <para>A valid body exists in a world and is non-null.</para>
    /// <para>This can be used to detect orphaned ids.</para>
    /// <para>Provides validation for up to 64K allocations.</para>
    /// </remarks>
    public bool Valid => b2Body_IsValid(this) != 0;

    /// <summary>
    /// Get the body type: static, kinematic, or dynamic
    /// </summary>
    /// <remarks>
    /// <para>Change the body type. This is an expensive operation. This automatically updates the mass properties regardless of the automatic mass setting.</para>
    /// </remarks>
    public BodyType Type
    {
        get => Valid ? b2Body_GetType(this) : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            b2Body_SetType(this, value);
        }
    }

    /// <summary>
    /// The body name.
    /// </summary>
    /// <remarks>
    /// <para><b>Warning:</b> Box2D 3.2 reduces the name limit from 31 to 10 bytes, plus a null terminator.
    /// Longer names are truncated. Names are encoded and decoded as ASCII; non-ASCII characters are replaced with '?'.</para>
    /// <para>A null value clears the name. Reading a cleared name returns an empty string. An embedded null terminates the name.</para>
    /// </remarks>
    public string? Name
    {
        get => Valid ? NativeName.Decode(b2Body_GetName(this)) : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            b2Body_SetName(this, NativeName.Encode(value));
        }
    }

    /// <summary>
    /// Application-defined managed data associated with this body.
    /// </summary>
    /// <remarks>
    /// <para>The binding stores a managed handle in native user data. Assign null to clear it. Do not replace that native pointer outside the binding or treat it as an ordinary unmanaged context.</para>
    /// </remarks>
    public object? UserData
    {
        get => Valid ? GetObjectAtPointer(b2Body_GetUserData, this) : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            SetObjectAtPointer(b2Body_GetUserData, b2Body_SetUserData, this, value);
        }
    }

    /// <summary>
    /// Get the world position of this body.
    /// </summary>
    /// <remarks>
    /// <para>This is the location of the body origin.</para>
    /// </remarks>
    public Pos2 Position => Valid ? b2Body_GetPosition(this) : throw new InvalidOperationException("Body is not valid");

    /// <summary>
    /// Get the world rotation of this body as a cosine/sine pair (complex number)
    /// </summary>
    public Rotation Rotation => Valid ? b2Body_GetRotation(this) : throw new InvalidOperationException("Body is not valid");

    /// <summary>
    /// The world transform of this body.
    /// </summary>
    /// <remarks>
    /// <para>Setting this acts as a teleport and is fairly expensive. Generally, create the body at its intended position and rotation using <see cref="BodyDef"/>.</para>
    /// </remarks>
    public Transform Transform
    {
        get => Valid ? b2Body_GetTransform(this) : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            b2Body_SetTransform(this, value.Position, value.Rotation);
        }
    }

    /// <summary>
    /// Get a local point on this body given a world point
    /// </summary>
    /// <param name="worldPoint">The world point</param>
    /// <returns>The local point on the body</returns>
    public Vec2 GetLocalPoint(Pos2 worldPoint) => Valid ? b2Body_GetLocalPoint(this, worldPoint) : throw new InvalidOperationException("Body is not valid");

    /// <summary>
    /// Get a world point on this body given a local point
    /// </summary>
    /// <param name="localPoint">The local point</param>
    /// <returns>The world point on the body</returns>
    public Pos2 GetWorldPoint(Vec2 localPoint) => Valid ? b2Body_GetWorldPoint(this, localPoint) : throw new InvalidOperationException("Body is not valid");

    /// <summary>
    /// Get a local vector on this body given a world vector
    /// </summary>
    /// <param name="worldVector">The world vector</param>
    /// <returns>The local vector on the body</returns>
    public Vec2 GetLocalVector(Vec2 worldVector) => Valid ? b2Body_GetLocalVector(this, worldVector) : throw new InvalidOperationException("Body is not valid");

    /// <summary>
    /// Get a world vector on this body given a local vector
    /// </summary>
    /// <param name="localVector">The local vector</param>
    /// <returns>The world vector on the body</returns>
    public Vec2 GetWorldVector(Vec2 localVector) => Valid ? b2Body_GetWorldVector(this, localVector) : throw new InvalidOperationException("Body is not valid");

    /// <summary>
    /// The linear velocity of this body's center of mass.
    /// </summary>
    /// <remarks>
    /// <para>Usually in meters per second.</para>
    /// </remarks>
    public Vec2 LinearVelocity
    {
        get => Valid ? b2Body_GetLinearVelocity(this) : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            b2Body_SetLinearVelocity(this, value);
        }
    }

    /// <summary>
    /// The angular velocity of this body in radians per second
    /// </summary>
    public float AngularVelocity
    {
        get => Valid ? b2Body_GetAngularVelocity(this) : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            b2Body_SetAngularVelocity(this, value);
        }
    }

    /// <summary>
    /// Set the velocity to reach the given transform after a given time step.
    /// </summary>
    /// <remarks>
    /// <para>The result will be close but may not be exact.</para>
    /// <para>This is meant for kinematic bodies.</para>
    /// <para>The target is not applied if the resulting velocity would be below the sleep threshold and the body is currently asleep.</para>
    /// </remarks>
    /// <param name="target">The target world transform for the body.</param>
    /// <param name="timeStep">The time step of the next call to <see cref="World.Step"/>.</param>
    /// <param name="wake">Whether to wake the body. Defaults to <see langword="true"/>.</param>
    public void SetTargetTransform(Transform target, float timeStep, bool wake = true) => b2Body_SetTargetTransform(this, target, timeStep, wake ? (byte)1 : (byte)0);

    /// <summary>
    /// Get the linear velocity of a local point attached to this body
    /// </summary>
    /// <remarks>
    /// <para>Usually in meters per second</para>
    /// </remarks>
    /// <param name="localPoint">The local point</param>
    /// <returns>The linear velocity of the local point attached to the body, usually in meters per second</returns>
    public Vec2 GetLocalPointVelocity(Vec2 localPoint)
    {
        if (!Valid)
            throw new InvalidOperationException("Body is not valid");
        return b2Body_GetLocalPointVelocity(this, localPoint);
    }

    /// <summary>
    /// Get the linear velocity of a world point attached to this body
    /// </summary>
    /// <remarks>
    /// <para>Usually in meters per second</para>
    /// </remarks>
    /// <param name="worldPoint">The world point</param>
    /// <returns>The linear velocity of the world point attached to the body, usually in meters per second</returns>
    public Vec2 GetWorldPointVelocity(Pos2 worldPoint)
    {
        if (!Valid)
            throw new InvalidOperationException("Body is not valid");
        return b2Body_GetWorldPointVelocity(this, worldPoint);
    }

    /// <summary>
    /// Apply a force at a world-space point.
    /// </summary>
    /// <remarks>
    /// <para>A force applied away from the center of mass also generates torque and affects angular velocity.</para>
    /// <para>The force is ignored if the body remains asleep.</para>
    /// </remarks>
    /// <param name="force">World-space force vector, usually in newtons (N).</param>
    /// <param name="point">World-space point at which to apply the force.</param>
    /// <param name="wake">Whether to wake the body before applying the force.</param>
    /// <exception cref="InvalidOperationException">The body is invalid.</exception>
    public void ApplyForce(Vec2 force, Pos2 point, bool wake)
    {
        if (!Valid)
            throw new InvalidOperationException("Body is not valid");
        b2Body_ApplyForce(this, force, point, wake ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// Apply a force to the center of mass.
    /// </summary>
    /// <remarks>
    /// <para>The force does not generate torque. It is ignored if the body remains asleep.</para>
    /// </remarks>
    /// <param name="force">World-space force vector, usually in newtons (N).</param>
    /// <param name="wake">Whether to wake the body before applying the force.</param>
    /// <exception cref="InvalidOperationException">The body is invalid.</exception>
    public void ApplyForceToCenter(Vec2 force, bool wake)
    {
        if (!Valid)
            throw new InvalidOperationException("Body is not valid");
        b2Body_ApplyForceToCenter(this, force, wake ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// Apply a torque to the body.
    /// </summary>
    /// <remarks>
    /// <para>Torque changes angular velocity without changing linear velocity. It is ignored if the body remains asleep.</para>
    /// </remarks>
    /// <param name="torque">Torque about the z-axis, usually in newton-meters (N*m).</param>
    /// <param name="wake">Whether to wake the body before applying the torque.</param>
    /// <exception cref="InvalidOperationException">The body is invalid.</exception>
    public void ApplyTorque(float torque, bool wake)
    {
        if (!Valid)
            throw new InvalidOperationException("Body is not valid");
        b2Body_ApplyTorque(this, torque, wake ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// Apply a linear impulse at a world-space point.
    /// </summary>
    /// <remarks>
    /// <para>The impulse immediately changes linear velocity. Applying it away from the center of mass also changes angular velocity. It is ignored if the body remains asleep.</para>
    /// <para>Use this for a one-shot impulse. For a steady force, use <see cref="ApplyForce"/> instead so the sub-stepping solver can distribute it over time.</para>
    /// </remarks>
    /// <param name="impulse">World-space impulse vector, usually in N*s or kg*m/s.</param>
    /// <param name="point">World-space point at which to apply the impulse.</param>
    /// <param name="wake">Whether to wake the body before applying the impulse.</param>
    /// <exception cref="InvalidOperationException">The body is invalid.</exception>
    public void ApplyLinearImpulse(Vec2 impulse, Pos2 point, bool wake)
    {
        if (!Valid)
            throw new InvalidOperationException("Body is not valid");
        b2Body_ApplyLinearImpulse(this, impulse, point, wake ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// Apply a linear impulse to the center of mass.
    /// </summary>
    /// <remarks>
    /// <para>The impulse immediately changes linear velocity without changing angular velocity. It is ignored if the body remains asleep.</para>
    /// <para>Use this for a one-shot impulse. For a steady force, use <see cref="ApplyForceToCenter"/> instead so the sub-stepping solver can distribute it over time.</para>
    /// </remarks>
    /// <param name="impulse">World-space impulse vector, usually in N*s or kg*m/s.</param>
    /// <param name="wake">Whether to wake the body before applying the impulse.</param>
    /// <exception cref="InvalidOperationException">The body is invalid.</exception>
    public void ApplyLinearImpulseToCenter(Vec2 impulse, bool wake)
    {
        if (!Valid)
            throw new InvalidOperationException("Body is not valid");
        b2Body_ApplyLinearImpulseToCenter(this, impulse, wake ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// Apply an angular impulse to the body.
    /// </summary>
    /// <remarks>
    /// <para>The impulse immediately changes angular velocity. It is ignored if the body remains asleep.</para>
    /// <para>Use this for a one-shot impulse. For a steady torque, use <see cref="ApplyTorque"/> instead so the sub-stepping solver can distribute it over time.</para>
    /// </remarks>
    /// <param name="impulse">Angular impulse, usually in kg*m*m/s.</param>
    /// <param name="wake">Whether to wake the body before applying the impulse.</param>
    /// <exception cref="InvalidOperationException">The body is invalid.</exception>
    public void ApplyAngularImpulse(float impulse, bool wake)
    {
        if (!Valid)
            throw new InvalidOperationException("Body is not valid");
        b2Body_ApplyAngularImpulse(this, impulse, wake ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// Get the mass of the body, usually in kilograms
    /// </summary>
    public float Mass => Valid ? b2Body_GetMass(this) : throw new InvalidOperationException("Body is not valid");

    /// <summary>
    /// Get the rotational inertia of the body, usually in kg*m^2
    /// </summary>
    public float RotationalInertia => Valid ? b2Body_GetRotationalInertia(this) : throw new InvalidOperationException("Body is not valid");

    /// <summary>
    /// Get the center of mass position of the body in local space.
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="LocalCenter"/> instead.</para>
    /// </remarks>
    [Obsolete("Use LocalCenter instead.", false)]
    public Vec2 LocalCenterOfMass => Valid ? b2Body_GetLocalCenter(this) : throw new InvalidOperationException("Body is not valid");

    /// <summary>
    /// Get the center of mass position of the body in world space.
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="WorldCenter"/> instead.</para>
    /// </remarks>
    [Obsolete("Use WorldCenter instead.", false)]
    public Pos2 WorldCenterOfMass => Valid ? b2Body_GetWorldCenter(this) : throw new InvalidOperationException("Body is not valid");

    /// <summary>
    /// Get the mass data for this body
    /// </summary>
    /// <remarks>
    /// <para>Override the body's mass properties. Normally this is computed automatically using the shape geometry and density. This information is lost if a shape is added or removed or if the body type changes. If motion locks are used to fix rotation then the rotational inertia value is ignored and rotational inertia remains fixed at zero.</para>
    /// </remarks>
    public MassData MassData
    {
        get => Valid ? b2Body_GetMassData(this) : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            b2Body_SetMassData(this, value);
        }
    }

    /// <summary>
    /// Recompute mass properties from the attached shapes.
    /// </summary>
    /// <remarks>
    /// <para>Use this to restore shape-derived mass after overriding mass data, or when automatic mass computation has been disabled. Call it regardless of body type; sensor shapes can contribute mass.</para>
    /// <para>Use <see cref="UpdateMassFromShapes"/> instead.</para>
    /// </remarks>
    [Obsolete("Use UpdateMassFromShapes instead.", false)]
    public void ApplyMassFromShapes()
    {
        if (!Valid)
            throw new InvalidOperationException("Body is not valid");
        b2Body_UpdateMassFromShapes(this);
    }

    /// <summary>
    /// The current linear damping.
    /// </summary>
    /// <remarks>
    /// <para>Normally configured in <see cref="BodyDef"/> before creation.</para>
    /// </remarks>
    public float LinearDamping
    {
        get => Valid ? b2Body_GetLinearDamping(this) : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            b2Body_SetLinearDamping(this, value);
        }
    }

    /// <summary>
    /// The current angular damping.
    /// </summary>
    /// <remarks>
    /// <para>Normally configured in <see cref="BodyDef"/> before creation.</para>
    /// </remarks>
    public float AngularDamping
    {
        get => Valid ? b2Body_GetAngularDamping(this) : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            b2Body_SetAngularDamping(this, value);
        }
    }

    /// <summary>
    /// The current gravity scale.
    /// </summary>
    /// <remarks>
    /// <para>Normally configured in <see cref="BodyDef"/> before creation.</para>
    /// </remarks>
    public float GravityScale
    {
        get => Valid ? b2Body_GetGravityScale(this) : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            b2Body_SetGravityScale(this, value);
        }
    }

    /// <summary>
    /// Whether this body is awake.
    /// </summary>
    /// <remarks>
    /// <para>Waking a body allows it to participate in simulation. Putting a body to sleep can put its entire island to sleep; use this only when that behavior is intended. Sleeping bodies are skipped by the solver until woken.</para>
    /// </remarks>
    public bool Awake
    {
        get => Valid ? b2Body_IsAwake(this) != 0 : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            b2Body_SetAwake(this, value ? (byte)1 : (byte)0);
        }
    }

    /// <summary>
    /// Returns true if sleeping is enabled for this body
    /// </summary>
    /// <remarks>
    /// <para>Enable or disable sleeping for this body. If sleeping is disabled the body will wake (and the entire island).</para>
    /// <para>Use <see cref="SleepingEnabled"/> instead.</para>
    /// </remarks>
    [Obsolete("Use SleepingEnabled instead.", false)]
    public bool SleepEnabled
    {
        get => Valid ? b2Body_IsSleepingEnabled(this) != 0 : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            b2Body_EnableSleeping(this, value ? (byte)1 : (byte)0);
        }
    }

    /// <summary>
    /// The sleep threshold, usually in meters per second.
    /// </summary>
    public float SleepThreshold
    {
        get => Valid ? b2Body_GetSleepThreshold(this) : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            b2Body_SetSleepThreshold(this, value);
        }
    }

    /// <summary>
    /// Returns true if this body is enabled
    /// </summary>
    /// <remarks>
    /// <para>Enable a body by adding it to the simulation. This is expensive.</para>
    /// <para>Disable a body by removing it completely from the simulation.</para>
    /// </remarks>
    public bool Enabled
    {
        get => Valid ? b2Body_IsEnabled(this) != 0 : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            if (value)
                b2Body_Enable(this);
            else
                b2Body_Disable(this);
        }
    }

    /// <summary>
    /// Compatibility flag that locks rotation around the z-axis.
    /// </summary>
    /// <remarks>
    /// <para>Changing it recomputes mass properties. The adapter changes only <see cref="MotionLocks.AngularZ"/> and preserves the independent x- and y-translation locks. Prefer <see cref="Box2D.MotionLocks"/> for new code.</para>
    /// </remarks>
    [Obsolete("Use MotionLocks.AngularZ instead.", false)]
    public bool FixedRotation
    {
        get => Valid ? b2Body_IsFixedRotation(this) != 0 : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            b2Body_SetFixedRotation(this, value ? (byte)1 : (byte)0);
        }
    }

    /// <summary>
    /// Is this body a bullet?
    /// </summary>
    /// <remarks>
    /// <para>Set this body to be a bullet. A bullet does continuous collision detection against dynamic and kinematic bodies (but not other bullets). This only works on dynamic bodies.</para>
    /// <para>A bullet does continuous collision detection against dynamic bodies (but not other bullets)</para>
    /// </remarks>
    public bool Bullet
    {
        get => Valid ? b2Body_IsBullet(this) != 0 : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            b2Body_SetBullet(this, value ? (byte)1 : (byte)0);
        }
    }

    /// <summary>
    /// Enable/disable contact events on all shapes.
    /// </summary>
    /// <remarks>
    /// <para>See: <see cref="ShapeDef.EnableContactEvents"/></para>
    /// <para>Warning: changing this at runtime may cause mismatched begin/end touch events</para>
    /// </remarks>
    /// <param name="flag">Option to enable or disable contact events on all shapes</param>
    public void EnableContactEvents(bool flag)
    {
        if (!Valid)
            throw new InvalidOperationException("Body is not valid");
        b2Body_EnableContactEvents(this, flag ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// Enable/disable hit events on all shapes
    /// </summary>
    /// <remarks>
    /// <para>See: <see cref="ShapeDef.EnableHitEvents"/></para>
    /// </remarks>
    /// <param name="flag">Option to enable or disable hit events on all shapes</param>
    public void EnableHitEvents(bool flag)
    {
        if (!Valid)
            throw new InvalidOperationException("Body is not valid");
        b2Body_EnableHitEvents(this, flag ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// Get the world that owns this body
    /// </summary>
    public World World => Valid ? World.GetWorld(b2Body_GetWorld(this)) : throw new InvalidOperationException("Body is not valid");

    /// <summary>
    /// The shapes attached to this body.
    /// </summary>
    public unsafe ReadOnlySpan<Shape> Shapes
    {
        get
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");

            int shapeCount = b2Body_GetShapeCount(this);
            if (shapeCount == 0)
                return [];

            Shape[] shapes =
#if NET5_0_OR_GREATER
                GC.AllocateUninitializedArray<Shape>(shapeCount);
#else
                new Shape[shapeCount];
#endif

            fixed (Shape* shapeArrayPtr = shapes)
                b2Body_GetShapes(this, shapeArrayPtr, shapeCount);

            return shapes.AsSpan(0, shapeCount);
        }
    }

    /// <summary>
    /// The joints attached to this body.
    /// </summary>
    public unsafe ReadOnlySpan<Joint> Joints
    {
        get
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");

            int jointCount = b2Body_GetJointCount(this);
            if (jointCount == 0)
                return [];

            JointId* jointIds = stackalloc JointId[jointCount];
            b2Body_GetJoints(this, jointIds, jointCount);

            Joint[] jointObjects =
#if NET5_0_OR_GREATER
                GC.AllocateUninitializedArray<Joint>(jointCount);
#else
                new Joint[jointCount];
#endif
            for (int i = 0; i < jointCount; i++)
                jointObjects[i] = Joint.GetJoint(jointIds[i]);

            return jointObjects.AsSpan(0, jointCount);
        }
    }

    /// <summary>
    /// Get touching-contact data for this body.
    /// </summary>
    /// <remarks>
    /// <para>The binding allocates a managed result array and lets Box2D fill it directly. The returned span contains only the contacts written, which can be fewer than the native capacity estimate.</para>
    /// <para>The manifold data is a snapshot. <see cref="Shape"/> and contact identifiers can become invalid after a later world mutation. Box2D uses speculative collision, so some manifold points can have positive separation. Use each contact's <see cref="ContactData.ShapeA"/>.<see cref="Shape.Body"/> when reconstructing world points.</para>
    /// </remarks>
    /// <exception cref="InvalidOperationException">The body is invalid.</exception>
    public unsafe ReadOnlySpan<ContactData> Contacts
    {
        get
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");

            int needed = b2Body_GetContactCapacity(this);
            if (needed == 0)
                return [];

            var contacts = new ContactData[needed];
            int written;
            fixed (ContactData* pointer = contacts) written = b2Body_GetContactData(this, pointer, needed);
            return contacts.AsSpan(0, written);
        }
    }

    /// <summary>
    /// Get the current world <see cref="Box2D.AABB"/> that contains all the attached shapes.
    /// </summary>
    /// <remarks>
    /// <para>Note that this may not encompass the body origin.</para>
    /// <para>If there are no shapes attached then the returned <see cref="Box2D.AABB"/> is empty and centered on the body origin.</para>
    /// <para>Use <see cref="Bounds"/> instead.</para>
    /// </remarks>
    [Obsolete("Use Bounds instead.", false)]
    public AABB AABB => Valid ? b2Body_ComputeBounds(this) : throw new InvalidOperationException("Body is not valid");

    /// <summary>
    /// Create a circle shape and attach it to this body.
    /// </summary>
    /// <remarks>
    /// <para>The shape definition and geometry are copied during creation. Geometry is expressed in this body's local frame.</para>
    /// </remarks>
    /// <param name="def">Shape definition, including density, surface material, filtering, and event flags.</param>
    /// <param name="circle">Local-space shape geometry.</param>
    /// <returns>The new shape identifier.</returns>
    public Shape CreateShape(in ShapeDef def, in Circle circle)
    {
        if (!Valid)
            throw new InvalidOperationException("Body is not valid");
        return b2CreateCircleShape(this, in def._internal, circle);
    }

    /// <summary>
    /// Create a segment shape and attach it to this body.
    /// </summary>
    /// <remarks>
    /// <para>The shape definition and geometry are copied during creation. Geometry is expressed in this body's local frame.</para>
    /// </remarks>
    /// <param name="def">Shape definition, including density, surface material, filtering, and event flags.</param>
    /// <param name="segment">Local-space shape geometry.</param>
    /// <returns>The new shape identifier.</returns>
    public Shape CreateShape(in ShapeDef def, in Segment segment)
    {
        if (!Valid)
            throw new InvalidOperationException("Body is not valid");
        return b2CreateSegmentShape(this, in def._internal, segment);
    }

    /// <summary>
    /// Create a capsule shape and attach it to this body.
    /// </summary>
    /// <remarks>
    /// <para>The shape definition and geometry are copied during creation. Geometry is expressed in this body's local frame.</para>
    /// </remarks>
    /// <param name="def">Shape definition, including density, surface material, filtering, and event flags.</param>
    /// <param name="capsule">Local-space shape geometry.</param>
    /// <returns>The new shape identifier.</returns>
    public Shape CreateShape(in ShapeDef def, in Capsule capsule)
    {
        if (!Valid)
            throw new InvalidOperationException("Body is not valid");
        return b2CreateCapsuleShape(this, in def._internal, capsule);
    }

    /// <summary>
    /// Create a polygon shape and attach it to this body.
    /// </summary>
    /// <remarks>
    /// <para>The shape definition and geometry are copied during creation. Geometry is expressed in this body's local frame.</para>
    /// </remarks>
    /// <param name="def">Shape definition, including density, surface material, filtering, and event flags.</param>
    /// <param name="polygon">Local-space shape geometry.</param>
    /// <returns>The new shape identifier.</returns>
    public Shape CreateShape(in ShapeDef def, in Polygon polygon) => b2CreatePolygonShape(this, in def._internal, polygon);

    /// <summary>
    /// Create a one-sided chain of connected segments on this body.
    /// </summary>
    /// <remarks>
    /// <para>The definition's points and materials are copied by Box2D during creation. Open chains use separate ghosts in the 3.2 representation; the managed adapter also accepts legacy arrays including ghost endpoints. Keep the definition alive through this call.</para>
    /// </remarks>
    /// <param name="def">Chain points, ghosts, materials, filtering, winding, and loop configuration.</param>
    /// <returns>The new chain shape.</returns>
    public ChainShape CreateChain(ChainDef def)
    {
        if (!Valid)
            throw new InvalidOperationException("Body is not valid");
        var chain = new ChainShape(b2CreateChain(this, def.Native)) { legacyLeadingMaterial = def.LegacyLeadingMaterial };
        GC.KeepAlive(def);
        return chain;
    }
    /// <summary>
    /// Get the motion locks for this body.
    /// </summary>
    /// <remarks>
    /// <para>Set the motion locks on this body. This causes mass properties to be recomputed because fixed rotation sets the rotational inertia to zero.</para>
    /// <para>Locks restrict translation along world axes and rotation about the z-axis. Changing locks updates the body mass properties as required by Box2D.</para>
    /// </remarks>
    public MotionLocks MotionLocks { get => b2Body_GetMotionLocks(this); set => b2Body_SetMotionLocks(this, value); }

    /// <summary>
    /// Returns true if sleeping is enabled for this body
    /// </summary>
    /// <remarks>
    /// <para>Enable or disable sleeping for this body. If sleeping is disabled the body will wake (and the entire island).</para>
    /// </remarks>
    public bool SleepingEnabled
    {
        get => Valid ? b2Body_IsSleepingEnabled(this) != 0 : throw new InvalidOperationException("Body is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Body is not valid");
            b2Body_EnableSleeping(this, value ? (byte)1 : (byte)0);
        }
    }
    /// <summary>
    /// Get the current world <see cref="Box2D.AABB"/> that contains all the attached shapes.
    /// </summary>
    /// <remarks>
    /// <para>Note that this may not encompass the body origin.</para>
    /// <para>If there are no shapes attached then the returned <see cref="Box2D.AABB"/> is empty and centered on the body origin.</para>
    /// <para>The bounds enclose all attached shapes. They may not enclose the body origin. A body with no shapes returns an empty box centered on the origin.</para>
    /// </remarks>
    public AABB Bounds => Valid ? b2Body_ComputeBounds(this) : throw new InvalidOperationException("Body is not valid");
    /// <summary>
    /// Get the center of mass position of the body in local space.
    /// </summary>
    public Vec2 LocalCenter => Valid ? b2Body_GetLocalCenter(this) : throw new InvalidOperationException("Body is not valid");
    /// <summary>
    /// Get the center of mass position of the body in world space.
    /// </summary>
    public Pos2 WorldCenter => Valid ? b2Body_GetWorldCenter(this) : throw new InvalidOperationException("Body is not valid");
    /// <summary>
    /// This updates the mass properties to the sum of the mass properties of the shapes.
    /// </summary>
    /// <remarks>
    /// <para>This normally does not need to be called unless you called <see cref="MassData"/> to override the mass and you later want to reset the mass.</para>
    /// <para>You may also use this when automatic mass computation has been disabled.</para>
    /// <para>You should call this regardless of body type.</para>
    /// <para>Note that sensor shapes may have mass.</para>
    /// <para>Call this to restore shape-derived mass after overriding mass data or after editing shapes with automatic mass updates disabled. Call regardless of body type; sensor shapes may contribute mass.</para>
    /// </remarks>
    public void UpdateMassFromShapes() => b2Body_UpdateMassFromShapes(this);
    /// <summary>
    /// Get the continuous collision safety factor.
    /// </summary>
    /// <remarks>
    /// <para>Non-dimensional.</para>
    /// <para>Smaller is safer but can lead to hitching. Recommended range [0.01, 0.5].</para>
    /// </remarks>
    public float SafetyFactor { get => b2Body_GetSafetyFactor(this); set => b2Body_SetSafetyFactor(this, value); }
    /// <summary>
    /// Is contact recycling enabled on this body?
    /// </summary>
    /// <remarks>
    /// <para>Enable or disable contact recycling for this body. Contact recycling is a performance optimization that reuses contact manifolds when bodies move slightly. Disabling it can avoid ghost collisions on characters at the cost of higher per-step work. Existing contacts retain their prior setting; only contacts created after this call see the new value.</para>
    /// <para>See: <see cref="BodyDef.EnableContactRecycling"/></para>
    /// </remarks>
    public bool ContactRecyclingEnabled { get => b2Body_IsContactRecyclingEnabled(this) != 0; set => b2Body_EnableContactRecycling(this, value ? (byte)1 : (byte)0); }
    /// <summary>
    /// The minimum distance from any point on the body shapes to the center of mass.
    /// </summary>
    public float MinExtent => b2Body_GetMinExtent(this);
    /// <summary>
    /// The maximum distance from any point on the body shapes to the center of mass.
    /// </summary>
    public float MaxExtent => b2Body_GetMaxExtent(this);
    /// <summary>
    /// The maximum distance from any point on the body shapes to the body origin.
    /// </summary>
    /// <remarks>
    /// <para>Conservative.</para>
    /// </remarks>
    public float MaxExtentFromOrigin => b2Body_GetMaxExtentFromOrigin(this);
    /// <summary>
    /// Clear the force and torque on this body.
    /// </summary>
    /// <remarks>
    /// <para>Forces and torques are automatically cleared after each world step.</para>
    /// <para>So this only needs to be called if the application wants to remove the effect of previous calls to apply forces and torques before the world step is called.</para>
    /// </remarks>
    public void ClearForces() => b2Body_ClearForces(this);
    /// <summary>
    /// Wake bodies touching this body.
    /// </summary>
    /// <remarks>
    /// <para>Works for static bodies.</para>
    /// </remarks>
    public void WakeTouching() => b2Body_WakeTouching(this);
}
