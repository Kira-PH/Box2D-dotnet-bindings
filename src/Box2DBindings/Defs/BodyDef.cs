using JetBrains.Annotations;
using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// A body definition holds all the data needed to construct a rigid body.
/// </summary>
/// <remarks>
/// <para>You can safely re-use body definitions.</para>
/// <para>Shapes are added to a body after construction.</para>
/// <para>Body definitions are temporary objects used to bundle creation parameters.</para>
/// </remarks>
[PublicAPI]
public sealed class BodyDef
{
    //! \internal
    internal BodyDefInternal _internal = new();

    //! \internal
    /// <summary>Finalizes unmanaged resources.</summary>
    ~BodyDef()
    {
        if (_internal.Name != 0)
        {
            Marshal.FreeHGlobal(_internal.Name);
            _internal.Name = 0;
        }
    }

    /// <summary>
    /// The body type: static, kinematic, or dynamic.
    /// </summary>
    public ref BodyType Type => ref _internal.Type;

    /// <summary>
    /// The initial world position of the body.
    /// </summary>
    /// <remarks>
    /// <para>Bodies should be created with the desired position.</para>
    /// <para>Note: Creating bodies at the origin and then moving them nearly doubles the cost of body creation, especially if the body is moved after shapes have been added.</para>
    /// </remarks>
    public ref Pos2 Position => ref _internal.Position;

    /// <summary>
    /// The initial world rotation of the body.
    /// </summary>
    public ref Rotation Rotation => ref _internal.Rotation;

    /// <summary>
    /// The initial linear velocity of the body's origin.
    /// </summary>
    /// <remarks>
    /// <para>Usually in meters per second.</para>
    /// </remarks>
    public ref Vec2 LinearVelocity => ref _internal.LinearVelocity;

    /// <summary>
    /// The initial angular velocity of the body.
    /// </summary>
    /// <remarks>
    /// <para>Radians per second.</para>
    /// </remarks>
    public ref float AngularVelocity => ref _internal.AngularVelocity;

    /// <summary>
    /// Linear damping is used to reduce the linear velocity.
    /// </summary>
    /// <remarks>
    /// <para>The damping parameter can be larger than 1 but the damping effect becomes sensitive to the time step when the damping parameter is large.</para>
    /// <para>Generally linear damping is undesirable because it makes objects move slowly as if they are floating.</para>
    /// </remarks>
    public ref float LinearDamping => ref _internal.LinearDamping;

    /// <summary>
    /// Angular damping is used to reduce the angular velocity.
    /// </summary>
    /// <remarks>
    /// <para>The damping parameter can be larger than 1.0f but the damping effect becomes sensitive to the time step when the damping parameter is large.</para>
    /// <para>Angular damping can be use slow down rotating bodies.</para>
    /// </remarks>
    public ref float AngularDamping => ref _internal.AngularDamping;

    /// <summary>
    /// Scale the gravity applied to this body.
    /// </summary>
    /// <remarks>
    /// <para>Non-dimensional.</para>
    /// </remarks>
    public ref float GravityScale => ref _internal.GravityScale;

    /// <summary>
    /// Sleep speed threshold, default is 0.05 meters per second
    /// </summary>
    public ref float SleepThreshold => ref _internal.SleepThreshold;

    /// <summary>
    /// Optional body name for debugging.
    /// </summary>
    /// <remarks>
    /// <para><b>Warning:</b> Box2D 3.2 reduces the name limit from 31 to 10 bytes, plus a null terminator.
    /// Longer names are truncated on assignment. Names are encoded and decoded as ASCII; non-ASCII characters are replaced with '?'.</para>
    /// <para>A null value removes the optional name. An embedded null terminates the name.</para>
    /// </remarks>
    public string? Name
    {
        get => NativeName.Decode(_internal.Name);
        set
        {
            if (_internal.Name != 0)
            {
                Marshal.FreeHGlobal(_internal.Name);
                _internal.Name = 0;
            }
            byte[]? bytes = NativeName.Encode(value);
            if (bytes != null)
            {
                _internal.Name = Marshal.AllocHGlobal(bytes.Length);
                Marshal.Copy(bytes, 0, _internal.Name, bytes.Length);
            }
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
        get => GetObjectAtPointer(_internal.UserData);
        set => SetObjectAtPointer(ref _internal.UserData, value);
    }

    /// <summary>
    /// Set this flag to false if this body should never fall asleep.
    /// </summary>
    public bool EnableSleep
    {
        get => _internal.EnableSleep != 0;
        set => _internal.EnableSleep = value ? (byte)1 : (byte)0;
    }

    /// <summary>
    /// Is this body initially awake or sleeping?
    /// </summary>
    public bool IsAwake
    {
        get => _internal.IsAwake != 0;
        set => _internal.IsAwake = value ? (byte)1 : (byte)0;
    }

    /// <summary>
    /// Should this body be prevented from rotating?
    /// </summary>
    /// <remarks>
    /// <para>Useful for characters.</para>
    /// </remarks>
    [Obsolete("Use MotionLocks.AngularZ instead.", false)]
    public bool FixedRotation
    {
        get => _internal.MotionLocks.AngularZ;
        set => _internal.MotionLocks.AngularZ = value;
    }

    /// <summary>
    /// Treat this body as high speed object that performs continuous collision detection
    /// against dynamic and kinematic bodies, but not other bullet bodies.
    /// <b>Warning: Bullets should be used sparingly. They are not a solution for general dynamic-versus-dynamic
    /// continuous collision. They may interfere with joint constraints.</b>
    /// </summary>
    public bool IsBullet
    {
        get => _internal.IsBullet != 0;
        set => _internal.IsBullet = value ? (byte)1 : (byte)0;
    }

    /// <summary>
    /// Used to disable a body.
    /// </summary>
    /// <remarks>
    /// <para>A disabled body does not move or collide.</para>
    /// </remarks>
    public bool IsEnabled
    {
        get => _internal.IsEnabled != 0;
        set => _internal.IsEnabled = value ? (byte)1 : (byte)0;
    }

    /// <summary>
    /// This allows this body to bypass rotational speed limits.
    /// </summary>
    /// <remarks>
    /// <para>Should only be used for circular objects, like wheels.</para>
    /// </remarks>
    public bool AllowFastRotation
    {
        get => _internal.AllowFastRotation != 0;
        set => _internal.AllowFastRotation = value ? (byte)1 : (byte)0;
    }

    /// <summary>
    /// Motion locks to restrict linear and angular movement.
    /// </summary>
    /// <remarks>
    /// <para>Caution: may lead to softer constraints along the locked direction</para>
    /// </remarks>
    public ref MotionLocks MotionLocks => ref _internal.MotionLocks;
    /// <summary>
    /// Continuous collision safety factor.
    /// </summary>
    /// <remarks>
    /// <para>The solver only uses continuous collision if there is a risk of tunneling.</para>
    /// <para>If the body is moving fast enough to risk tunneling then it is considered a "fast body".</para>
    /// <para>This improves performance and prevents movement hitches.</para>
    /// <para>If a body moving N meters risks tunneling, then the body will be considered fast if it moves more than a safetyFactor times N meters over one full time step.</para>
    /// <para>Non-dimensional.</para>
    /// <para>Recommended range [0.01, 0.5].</para>
    /// <para>Default is 0.5 for high performance with low tunneling risk.</para>
    /// </remarks>
    public ref float SafetyFactor => ref _internal.SafetyFactor;
    /// <summary>
    /// Enable contact recycling.
    /// </summary>
    /// <remarks>
    /// <para>True by default.</para>
    /// <para>Leaving this enabled improves performance but may lead to ghost collisions that should be avoided on characters.</para>
    /// </remarks>
    public bool EnableContactRecycling { get => _internal.EnableContactRecycling != 0; set => _internal.EnableContactRecycling = value ? (byte)1 : (byte)0; }

    /// <summary>
    /// Construct a <see cref="Body"/> Definition with the supplied values.
    /// </summary>
    /// <param name="type">The <see cref="BodyType"/> of the body.</param>
    /// <param name="position">The initial world position of the body. Bodies should be created with the desired position.</param>
    /// <param name="rotation">The initial world rotation of the body.</param>
    /// <param name="linearVelocity">The initial linear velocity of the body's origin. Usually in meters per second.</param>
    /// <param name="angularVelocity">The initial angular velocity of the body. Radians per second.</param>
    /// <param name="linearDamping">Linear damping is used to reduce the linear velocity. The damping parameter
    /// can be larger than 1 but the damping effect becomes sensitive to the
    /// time step when the damping parameter is large.
    /// Generally linear damping is undesirable because it makes objects move slowly
    /// as if they are floating.</param>
    /// <param name="angularDamping">Angular damping is used to reduce the angular velocity. The damping parameter
    /// can be larger than 1.0f but the damping effect becomes sensitive to the
    /// time step when the damping parameter is large.
    /// Angular damping can be use slow down rotating bodies.</param>
    /// <param name="gravityScale">Scale the gravity applied to this body. Non-dimensional.</param>
    /// <param name="sleepThreshold">Sleep speed threshold, default is 0.05 meters per second</param>
    /// <param name="enableSleep">Set this flag to false if this body should never fall asleep.</param>
    /// <param name="isAwake">Is this body initially awake or sleeping?</param>
    /// <param name="fixedRotation">Should this body be prevented from rotating? Useful for characters.</param>
    /// <param name="isBullet">Treat this body as high speed object that performs continuous collision detection
    /// against dynamic and kinematic bodies, but not other bullet bodies.
    /// <b>Warning: Bullets should be used sparingly. They are not a solution for general dynamic-versus-dynamic
    /// continuous collision. They may interfere with joint constraints.</b></param>
    /// <param name="isEnabled">Used to disable a body. A disabled body does not move or collide.</param>
    /// <param name="allowFastRotation">This allows this body to bypass rotational speed limits. Should only be used
    /// for circular objects, like wheels.</param>
    /// <param name="name">Optional body name for debugging. See <see cref="Name"/>.
    /// <b>Warning:</b> Box2D 3.2 reduces the limit from 31 to 10 bytes plus a null terminator.
    /// Longer names are truncated, non-ASCII characters are replaced with '?', and embedded nulls terminate the name.</param>
    /// <param name="userData">Use this to store application specific body data.</param>
    public BodyDef(
        BodyType type = BodyType.Static,
        Pos2? position = null,
        Rotation? rotation = null,
        Vec2? linearVelocity = null,
        float? angularVelocity = null,
        float? linearDamping = null,
        float? angularDamping = null,
        float? gravityScale = null,
        float? sleepThreshold = null,
        bool? enableSleep = null,
        bool? isAwake = null,
        bool? fixedRotation = null,
        bool? isBullet = null,
        bool? isEnabled = null,
        bool? allowFastRotation = null,
        string? name = null,
        object? userData = null)
    {
        Type = type;
        Position = position ?? Position;
        Rotation = rotation ?? Rotation;
        LinearVelocity = linearVelocity ?? LinearVelocity;
        AngularVelocity = angularVelocity ?? AngularVelocity;
        LinearDamping = linearDamping ?? LinearDamping;
        AngularDamping = angularDamping ?? AngularDamping;
        GravityScale = gravityScale ?? GravityScale;
        SleepThreshold = sleepThreshold ?? SleepThreshold;
        EnableSleep = enableSleep ?? EnableSleep;
        IsAwake = isAwake ?? IsAwake;
        FixedRotation = fixedRotation ?? FixedRotation;
        IsBullet = isBullet ?? IsBullet;
        IsEnabled = isEnabled ?? IsEnabled;
        AllowFastRotation = allowFastRotation ?? AllowFastRotation;
        Name = name ?? Name;
        UserData = userData ?? UserData;
    }

    /// <summary>
    /// Construct a <see cref="Body"/> Definition with the default values.
    /// </summary>
    public BodyDef()
    {
        _internal = new();
    }
}
