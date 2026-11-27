using Box2D.Comparers;
using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// A shape is a geometric object used for collision detection.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public partial struct Shape : IEquatable<Shape>, IComparable<Shape>
{
    internal int index1;
    internal ushort world0;
    internal ushort generation;
    
    /// <summary>
    /// Create a shape on the specified body with the specified definition.
    /// </summary>
    /// <param name="body">The body on which to create the shape</param>
    /// <param name="def">The shape definition</param>
    /// <param name="circle">The shape to create</param>
    public Shape(Body body, in ShapeDef def, in Circle circle)
    {
        this = body.CreateShape(def, circle);
    }
    
    /// <summary>
    /// Create a shape on the specified body with the specified definition.
    /// </summary>
    /// <param name="body">The body on which to create the shape</param>
    /// <param name="def">The shape definition</param>
    /// <param name="segment">The shape to create</param>
    public Shape(Body body, in ShapeDef def, in Segment segment)
    {
        this = body.CreateShape(def, segment);
    }
    
    /// <summary>
    /// Create a shape on the specified body with the specified definition.
    /// </summary>
    /// <param name="body">The body on which to create the shape</param>
    /// <param name="def">The shape definition</param>
    /// <param name="capsule">The shape to create</param>
    public Shape(Body body, in ShapeDef def, in Capsule capsule)
    {
        this = body.CreateShape(def, capsule);
    }
    
    /// <summary>
    /// Create a shape on the specified body with the specified definition.
    /// </summary>
    /// <param name="body">The body on which to create the shape</param>
    /// <param name="def">The shape definition</param>
    /// <param name="polygon">The shape to create</param>
    public Shape(Body body, in ShapeDef def, in Polygon polygon)
    {
        this = body.CreateShape(def, polygon);
    }
    
    /// <summary>
    /// Default comparer for <see cref="Shape"/> instances.
    /// </summary>
    /// <remarks>
    /// <para>This is used for sorting and comparing shapes.</para>
    /// <para>Using the default comparer is recommended to avoid boxing and unboxing overhead.</para>
    /// </remarks>
    public static IComparer<Shape> DefaultComparer { get; } = ShapeComparer.Instance;
    
    /// <summary>
    /// Default equality comparer for <see cref="Shape"/> instances.
    /// </summary>
    /// <remarks>
    /// <para>This is used for comparing shapes.</para>
    /// <para>Using the default equality comparer is recommended to avoid boxing and unboxing overhead.</para>
    /// </remarks>
    public static IEqualityComparer<Shape> DefaultEqualityComparer { get; } = ShapeComparer.Instance;
    
    /// <summary>
    /// Checks if this <see cref="Shape"/> and another <see cref="Shape"/> refer to the same shape
    /// </summary>
    public bool Equals(Shape other) => index1 == other.index1 && world0 == other.world0 && generation == other.generation;

    /// <summary>
    /// Checks if this <see cref="Shape"/> and another <see cref="Shape"/> refer to the same shape
    /// </summary>
    public override bool Equals(object? obj) => obj is Shape other && Equals(other);

    /// <summary>
    /// Returns a hash code for this shape
    /// </summary>
    public override int GetHashCode() => HashCode.Combine(index1, world0, generation);

    /// <summary>
    /// Checks if this shape and another shape refer to the same shape
    /// </summary>
    /// <returns>true if this shape and the other shape refer to the same shape</returns>
    public static bool operator ==(Shape left, Shape right) => left.Equals(right);
    
    /// <summary>
    /// Checks if this shape and another shape refer to different shapes
    /// </summary>
    /// <returns>true if this shape and the other shape refer to different shapes</returns>
    public static bool operator !=(Shape left, Shape right) => !left.Equals(right);

    /// <summary>
    /// <see cref="Destroy"/> this shape.
    /// </summary>
    /// <remarks>
    /// <para>You may defer the body mass update which can improve performance if several shapes on a body are destroyed at once.</para>
    /// <para>See: <see cref="Body.UpdateMassFromShapes"/></para>
    /// </remarks>
    /// <param name="updateBodyMass">Option to defer the body mass update</param>
    public void Destroy(bool updateBodyMass)
    {
        if (!Valid) return;
        // dealloc user data
        nint userDataPtr = b2Shape_GetUserData(this);
        FreeHandle(ref userDataPtr);
        b2Shape_SetUserData(this, 0);

        b2DestroyShape(this, updateBodyMass ? (byte)1 : (byte)0);
    }

    /// <summary>
    /// Shape identifier validation.
    /// </summary>
    /// <remarks>
    /// <para>Provides validation for up to 64K allocations.</para>
    /// </remarks>
    public bool Valid => b2Shape_IsValid(this) != 0;

    /// <summary>
    /// Get the type of this shape
    /// </summary>
    public ShapeType Type => Valid ? b2Shape_GetType(this) : throw new InvalidOperationException("Shape is not valid");

    /// <summary>
    /// Get the id of the body that this shape is attached to
    /// </summary>
    public Body Body => Valid ? b2Shape_GetBody(this) : throw new InvalidOperationException("Shape is not valid");

    /// <summary>
    /// Get the world that owns this shape
    /// </summary>
    public World World => Valid ? World.GetWorld(b2Shape_GetWorld(this)) : throw new InvalidOperationException("Shape is not valid");

    /// <summary>
    /// Returns true if this shape is a sensor.
    /// </summary>
    /// <remarks>
    /// <para>It is not possible to change a shape from sensor to solid dynamically because this breaks the contract for sensor events.</para>
    /// </remarks>
    public bool Sensor => Valid ? b2Shape_IsSensor(this) != 0 : throw new InvalidOperationException("Shape is not valid");

    /// <summary>
    /// Gets or sets the Sensor Events Enabled state for this shape
    /// </summary>
    private bool SensorEventsEnabled
    {
        get => Valid ? b2Shape_AreSensorEventsEnabled(this) != 0 : throw new InvalidOperationException("Shape is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Shape is not valid");
            b2Shape_EnableSensorEvents(this, value ? (byte)1 : (byte)0);
        }
    }

    /// <summary>
    /// Application-defined managed data associated with this shape.
    /// </summary>
    /// <remarks>
    /// <para>The binding stores a managed handle in native user data. Assign null to clear it. Do not replace that native pointer outside the binding or treat it as an ordinary unmanaged context.</para>
    /// </remarks>
    public object? UserData
    {
        get => Valid ? GetObjectAtPointer(b2Shape_GetUserData, this) : throw new InvalidOperationException("Shape is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Shape is not valid");
            SetObjectAtPointer(b2Shape_GetUserData, b2Shape_SetUserData, this, value);
        }
    }

    /// <summary>
    /// Set the mass density of this shape, usually in kg/m^2.
    /// </summary>
    /// <remarks>
    /// <para>This will optionally update the mass properties on the parent body.</para>
    /// <para>See: <see cref="ShapeDef.Density"/>, <see cref="Body.UpdateMassFromShapes"/></para>
    /// </remarks>
    /// <param name="density">The mass density</param>
    /// <param name="updateBodyMass">Option to update the mass properties on the parent body</param>
    public void SetDensity(float density, bool updateBodyMass) => b2Shape_SetDensity(this, density, updateBodyMass ? (byte)1 : (byte)0);

    /// <summary>
    /// Get the density of this shape, usually in kg/m^2
    /// </summary>
    /// <remarks>
    /// <para>Set the mass density of a shape, usually in kg/m^2. This will optionally update the mass properties on the parent body.</para>
    /// <para>See: <see cref="ShapeDef.Density"/>, <see cref="Body.UpdateMassFromShapes"/></para>
    /// <para>This will update the mass properties on the parent body. To avoid this, use <see cref="SetDensity(float,bool)"/></para>
    /// </remarks>
    public float Density
    {
        get => Valid ? b2Shape_GetDensity(this) : throw new InvalidOperationException("Shape is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Shape is not valid");
            b2Shape_SetDensity(this, value, 1);
        }
    }

    /// <summary>
    /// Get the friction of this shape
    /// </summary>
    /// <remarks>
    /// <para>Set the friction on a shape</para>
    /// </remarks>
    public float Friction
    {
        get => Valid ? b2Shape_GetFriction(this) : throw new InvalidOperationException("Shape is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Shape is not valid");
            b2Shape_SetFriction(this, value);
        }
    }

    /// <summary>
    /// Get this shape's restitution
    /// </summary>
    /// <remarks>
    /// <para>Set the shape restitution (bounciness)</para>
    /// <para>This is the coefficient of restitution (bounce) usually in the range [0,1].</para>
    /// </remarks>
    public float Restitution
    {
        get => Valid ? b2Shape_GetRestitution(this) : throw new InvalidOperationException("Shape is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Shape is not valid");
            b2Shape_SetRestitution(this, value);
        }
    }

    /// <summary>
    /// Legacy signed 32-bit view of this shape's material identifier.
    /// </summary>
    /// <remarks>
    /// <para>Reading truncates the native 64-bit identifier to its low signed 32 bits. Writing zero-extends the supplied 32-bit bit pattern and replaces the full native identifier. Use <see cref="UserMaterial"/> to preserve all 64 bits.</para>
    /// </remarks>
    [Obsolete("Use UserMaterial for 64-bit material identifiers.", false)]
    public int Material
    {
        get => Valid ? b2Shape_GetMaterial(this) : throw new InvalidOperationException("Shape is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Shape is not valid");
            b2Shape_SetMaterial(this, value);
        }
    }

    
    /// <summary>
    /// This shape's surface material
    /// </summary>
    public SurfaceMaterial SurfaceMaterial
    {
        get => Valid ? b2Shape_GetSurfaceMaterial(this) : throw new InvalidOperationException("Shape is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Shape is not valid");
            b2Shape_SetSurfaceMaterial(this, value);
        }
    }

    /// <summary>
    /// This shape's filter
    /// </summary>
    /// <remarks>
    /// <para>Set the current filter. This is almost as expensive as recreating the shape. This may cause contacts to be immediately destroyed. However contacts are not created until the next world step. Sensor overlap state is also not updated until the next world step.</para>
    /// <para>See: <see cref="ShapeDef.Filter"/></para>
    /// </remarks>
    public Filter Filter
    {
        get => Valid ? b2Shape_GetFilter(this) : throw new InvalidOperationException("Shape is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Shape is not valid");
            b2Shape_SetFilter(this, value);
        }
    }

    /// <summary>
    /// Returns true if contact events are enabled
    /// </summary>
    /// <remarks>
    /// <para>Enable contact events for this shape. Only applies to kinematic and dynamic bodies. Ignored for sensors.</para>
    /// <para>See: <see cref="ShapeDef.EnableContactEvents"/></para>
    /// <para>Warning: changing this at run-time may lead to lost begin/end events</para>
    /// </remarks>
    public bool ContactEventsEnabled
    {
        get => Valid ? b2Shape_AreContactEventsEnabled(this) != 0 : throw new InvalidOperationException("Shape is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Shape is not valid");
            b2Shape_EnableContactEvents(this, value ? (byte)1 : (byte)0);
        }
    }

    /// <summary>
    /// Returns true if pre-solve events are enabled
    /// </summary>
    /// <remarks>
    /// <para>Enable pre-solve contact events for this shape. Only applies to dynamic bodies. These are expensive and must be carefully handled due to multithreading. Ignored for sensors.</para>
    /// <para>See: <see cref="PreSolveManifoldCallback"/></para>
    /// <para><b>Warning: These are expensive and must be carefully handled due to multithreading.</b></para>
    /// </remarks>
    public bool PreSolveEventsEnabled
    {
        get => Valid ? b2Shape_ArePreSolveEventsEnabled(this) != 0 : throw new InvalidOperationException("Shape is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException( "Shape is not valid");
            b2Shape_EnablePreSolveEvents(this, value ? (byte)1 : (byte)0);
        }
    }

    /// <summary>
    /// Returns true if hit events are enabled
    /// </summary>
    /// <remarks>
    /// <para>Enable contact hit events for this shape. Ignored for sensors.</para>
    /// <para>See: <see cref="WorldDef.HitEventThreshold"/></para>
    /// </remarks>
    public bool HitEventsEnabled
    {
        get => Valid ? b2Shape_AreHitEventsEnabled(this) != 0 : throw new InvalidOperationException("Shape is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("Shape is not valid");
            b2Shape_EnableHitEvents(this, value ? (byte)1 : (byte)0);
        }
    }

    /// <summary>
    /// Test a world point for overlap with this shape
    /// </summary>
    /// <param name="point">The point</param>
    /// <returns>true if the point overlaps with this shape</returns>
    public bool TestPoint(Pos2 point) => b2Shape_TestPoint(this, point) != 0;

    /// <summary>
    /// Cast a ray against this shape and return the world-space hit.
    /// </summary>
    /// <remarks>
    /// <para>The managed adapter preserves <see cref="RayCastInput.MaxFraction"/> when calling the native origin/translation API. The native 3.2 cast reports initial overlap with a zero fraction and zero normal.</para>
    /// </remarks>
    /// <param name="input">World-space ray origin, translation vector, and maximum fraction.</param>
    /// <returns>Hit point, world-space surface normal, translation fraction, hit flag, and iteration count.</returns>
    [Obsolete("Use CastRay(origin, translation). Scale translation by MaxFraction when clipping the ray.", false)]
    public CastOutput RayCast(in RayCastInput input) => b2Shape_RayCast(this, input);

    /// <summary>
    /// Get a copy of this shape's circle.
    /// </summary>
    /// <remarks>
    /// <para>Asserts the type is correct.</para>
    /// </remarks>
    /// <returns>The circle</returns>
    public Circle GetCircle() => b2Shape_GetCircle(this);

    /// <summary>
    /// Get a copy of this shape's line segment.
    /// </summary>
    /// <remarks>
    /// <para>Asserts the type is correct.</para>
    /// </remarks>
    /// <returns>The segment</returns>
    public Segment GetSegment() => b2Shape_GetSegment(this);

    /// <summary>
    /// Get a copy of this shape's chain segment.
    /// </summary>
    /// <remarks>
    /// <para>These come from chain shapes.</para>
    /// <para>Asserts the type is correct.</para>
    /// </remarks>
    /// <returns>The chain segment</returns>
    public ChainSegment GetChainSegment() => b2Shape_GetChainSegment(this);

    /// <summary>
    /// Get a copy of this shape's capsule.
    /// </summary>
    /// <remarks>
    /// <para>Asserts the type is correct.</para>
    /// </remarks>
    /// <returns>The capsule</returns>
    public Capsule GetCapsule() => b2Shape_GetCapsule(this);

    /// <summary>
    /// Get a copy of this shape's convex polygon.
    /// </summary>
    /// <remarks>
    /// <para>Asserts the type is correct.</para>
    /// </remarks>
    /// <returns>The polygon</returns>
    public Polygon GetPolygon() => b2Shape_GetPolygon(this);

    /// <summary>
    /// Allows you to change this shape to be a circle or update the current circle.
    /// </summary>
    /// <remarks>
    /// <para>This does not modify the mass properties.</para>
    /// <para>See: <see cref="Body.UpdateMassFromShapes"/></para>
    /// </remarks>
    /// <param name="circle">The circle</param>
    public void SetCircle(in Circle circle) => b2Shape_SetCircle(this, circle);

    /// <summary>
    /// Allows you to change this shape to be a capsule or update the current capsule.
    /// </summary>
    /// <remarks>
    /// <para>This does not modify the mass properties.</para>
    /// <para>See: <see cref="Body.UpdateMassFromShapes"/></para>
    /// </remarks>
    /// <param name="capsule">The capsule</param>
    public void SetCapsule(in Capsule capsule) => b2Shape_SetCapsule(this, capsule);

    /// <summary>
    /// Allows you to change this shape to be a segment or update the current segment.
    /// </summary>
    /// <param name="segment">The segment</param>
    public void SetSegment(in Segment segment) => b2Shape_SetSegment(this, segment);

    /// <summary>
    /// Allows you to change this shape to be a polygon or update the current polygon.
    /// </summary>
    /// <remarks>
    /// <para>This does not modify the mass properties.</para>
    /// <para>See: <see cref="Body.UpdateMassFromShapes"/></para>
    /// </remarks>
    /// <param name="polygon">The polygon</param>
    public void SetPolygon(in Polygon polygon) => b2Shape_SetPolygon(this, polygon);

    /// <summary>
    /// Get the parent chain if this shape is a chain segment; otherwise the returned chain has <see cref="ChainShape.Valid"/> set to false.
    /// </summary>
    /// <returns>The parent chain id if the shape type is a chain segment, otherwise returns 0</returns>
    public ChainShape GetParentChain() => ChainShape.GetChain(b2Shape_GetParentChain(this));

    /// <summary>
    /// Get touching-contact data for this shape.
    /// </summary>
    /// <remarks>
    /// <para>The binding allocates a managed result array and lets Box2D fill it directly. The returned span contains only the contacts written, which can be fewer than the native capacity estimate.</para>
    /// <para>The manifold data is a snapshot. <see cref="Shape"/> and contact identifiers can become invalid after a later world mutation. Box2D uses speculative collision, so some manifold points can have positive separation. Use each contact's <see cref="ContactData.ShapeA"/>.<see cref="Body"/> when reconstructing world points.</para>
    /// </remarks>
    /// <exception cref="InvalidOperationException">The shape is invalid.</exception>
    public unsafe ReadOnlySpan<ContactData> ContactData
    {
        get
        {
            if (!Valid)
                throw new InvalidOperationException("Shape is not valid");
            int needed = b2Shape_GetContactCapacity(this);
            if (needed == 0)
                return [];

            var contacts = new ContactData[needed];
            int written;
            fixed (ContactData* pointer = contacts) written = b2Shape_GetContactData(this, pointer, needed);
            return contacts.AsSpan(0, written);
        }
    }

    /// <summary>
    /// Gets the overlapped shapes for this sensor shape
    /// </summary>
    /// <remarks>
    /// Overlaps may contain destroyed shapes so use <see cref="Valid"/> to confirm each overlap.<br/><br/>
    /// <b>Warning: Do not fetch this property during the contact callbacks</b>
    /// </remarks>
    public unsafe ReadOnlySpan<Shape> SensorOverlaps
    {
        get
        {
            if (!Valid)
                throw new InvalidOperationException("Shape is not valid");
            int needed = b2Shape_GetSensorCapacity(this);
            Shape[] buffer = 
#if NET5_0_OR_GREATER
                GC.AllocateUninitializedArray<Shape>(needed);
#else
                new Shape[needed];
#endif
            int written;
            fixed (Shape* p = buffer)
            {
                written = b2Shape_GetSensorData(this, p, buffer.Length);
            }
            return buffer.AsSpan(0, written);
        }
    }

    /// <summary>
    /// Get this shape's current world <see cref="Box2D.AABB"/>
    /// </summary>
    /// <remarks>
    /// <para>This is the axis-aligned bounding box in world coordinates</para>
    /// <para>Use <see cref="Bounds"/> instead.</para>
    /// </remarks>
    [Obsolete("Use Bounds instead.", false)]
    public AABB AABB => Valid ? b2Shape_GetBounds(this) : throw new InvalidOperationException("Shape is not valid");

    /// <summary>
    /// Compute the mass data for this shape
    /// </summary>
    public MassData MassData => Valid ? b2Shape_ComputeMassData(this) : throw new InvalidOperationException("Shape is not valid");

    /// <summary>
    /// Get the closest point on this shape to a target point.
    /// </summary>
    /// <remarks>
    /// <para>Target and result are world positions.</para>
    /// </remarks>
    /// <param name="target">The target point</param>
    /// <returns>The closest point on this shape to the target point</returns>
    public Pos2 GetClosestPoint(Pos2 target)
    {
        return b2Shape_GetClosestPoint(this, target);
    }

    /// <summary>
    /// Gets the local vertices of this shape
    /// </summary>
    public ReadOnlySpan<Vec2> LocalVertices
    {
        get
        {
            if (!Valid)
                throw new InvalidOperationException("Shape is not valid");
            switch (Type)
            {
                case ShapeType.Circle:
                    return new([GetCircle().Center]);
                case ShapeType.Segment:
                    var segment = GetSegment();
                    return new([segment.Point1, segment.Point2]);
                case ShapeType.Polygon:
                    return GetPolygon().CopyVertices();
                case ShapeType.Capsule:
                    var capsule = GetCapsule();
                    return new([capsule.Center1, capsule.Center2]);
                case ShapeType.ChainSegment:
                    var chainSegment = GetChainSegment();
                    return new([chainSegment.Segment.Point1, chainSegment.Segment.Point2]);
                default:
                    return [];
            }
        }
    }

    /// <summary>
    /// Copy this shape's local vertices into world coordinates.
    /// </summary>
    /// <remarks>
    /// <para>The property allocates a managed array and transforms each vertex by the body's current world transform. The result is a snapshot, not a live native vertex buffer.</para>
    /// </remarks>
    public ReadOnlySpan<Pos2> WorldVertices
    {
        get
        {
            if (!Valid)
                throw new InvalidOperationException("Shape is not valid");

            var localVertices = LocalVertices;

            Pos2[] worldVertices = new Pos2[localVertices.Length];

            var body = Body;

            for (int i = 0; i < localVertices.Length; i++)
                worldVertices[i] = body.GetWorldPoint(localVertices[i]);

            return worldVertices;
        }
    }
    /// <summary>
    /// Compare this shape identifier with another using the binding's default ordering.
    /// </summary>
    /// <param name="other">Shape identifier to compare with this one.</param>
    /// <returns>A negative value, zero, or a positive value when this identifier sorts before, equals, or sorts after the other.</returns>

    public int CompareTo(Shape other)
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
    /// Get the user material identifier
    /// </summary>
    public ulong UserMaterial { get => b2Shape_GetUserMaterial(this); set => b2Shape_SetUserMaterial(this, value); }
    /// <summary>
    /// Ray cast this shape.
    /// </summary>
    /// <remarks>
    /// <para>The ray starts at the origin and extends by the translation.</para>
    /// <para>The output point is a world position.</para>
    /// </remarks>
    /// <param name="origin">World-space origin relative to which the query geometry is expressed.</param>
    /// <param name="translation">Sweep translation, usually in meters; this vector also determines the maximum travel distance.</param>
    public CastOutput CastRay(Pos2 origin, Vec2 translation) => b2Shape_CastRay(this, origin, translation);
    /// <summary>
    /// Get this shape's current world <see cref="Box2D.AABB"/>
    /// </summary>
    public AABB Bounds => Valid ? b2Shape_GetBounds(this) : throw new InvalidOperationException("Shape is not valid");
}
