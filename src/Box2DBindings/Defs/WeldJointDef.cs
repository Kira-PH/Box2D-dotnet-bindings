using JetBrains.Annotations;
using System;

namespace Box2D;

/// <summary>
/// Weld joint definition<br/>
///
/// A weld joint connect to bodies together rigidly. This constraint provides springs to mimic
/// soft-body simulation.
/// <i>Note: The approximate solver in Box2D cannot hold many bodies together rigidly</i>.
/// </summary>
[PublicAPI]
public sealed class WeldJointDef
{
    /// <summary>
    /// Base joint definition
    /// </summary>
    public ref JointDef Base { get { SyncLegacyFrames(); return ref _internal.Base; } }
    /// <summary>
    /// The first local joint frame
    /// </summary>
    public ref Transform LocalFrameA { get { SyncLegacyFrames(); return ref _internal.Base.LocalFrameA; } }
    /// <summary>
    /// The second local joint frame
    /// </summary>
    public ref Transform LocalFrameB { get { SyncLegacyFrames(); return ref _internal.Base.LocalFrameB; } }

    private float legacyReferenceAngle;
    private bool hasLegacyReferenceAngle;
    internal WeldJointDefInternal Native
    {
        get
        {
            var value = _internal;
            if (hasLegacyReferenceAngle) value.Base.LocalFrameB.Rotation = new Rotation(value.Base.LocalFrameA.Rotation.GetAngle() - legacyReferenceAngle);
            return value;
        }
    }

    private void SyncLegacyFrames()
    {
        _internal = Native;
        hasLegacyReferenceAngle = false;
    }

    //! \internal
    internal WeldJointDefInternal _internal = new();

    /// <summary>
    /// The first attached body
    /// </summary>
    public ref Body BodyA => ref _internal.Base.BodyA;

    /// <summary>
    /// The second attached body
    /// </summary>
    public ref Body BodyB => ref _internal.Base.BodyB;

    /// <summary>
    /// The first local joint frame
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="LocalFrameA"/>.<see cref="Transform.Position"/> instead.</para>
    /// </remarks>
    [Obsolete("Use LocalFrameA.Position instead.", false)]
    public ref Vec2 LocalAnchorA => ref _internal.Base.LocalFrameA.Position;

    /// <summary>
    /// The second local joint frame
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="LocalFrameB"/>.<see cref="Transform.Position"/> instead.</para>
    /// </remarks>
    [Obsolete("Use LocalFrameB.Position instead.", false)]
    public ref Vec2 LocalAnchorB => ref _internal.Base.LocalFrameB.Position;

    /// <summary>
    /// Legacy relative-angle setting, in radians, converted into the two local joint frames.
    /// </summary>
    /// <remarks>
    /// <para>This compatibility view can cache reconstructed state. Conversion is applied when the joint is created or the native frame view is accessed. Do not retain a reference to this compatibility field while changing <see cref="Base"/>, <see cref="LocalFrameA"/>, or <see cref="LocalFrameB"/>. Prefer editing the local frames directly.</para>
    /// </remarks>
    [Obsolete("Use LocalFrameA.Rotation and LocalFrameB.Rotation instead.", false)]
    public ref float ReferenceAngle { get { if (!hasLegacyReferenceAngle) legacyReferenceAngle = _internal.Base.LocalFrameA.Rotation.GetAngle() - _internal.Base.LocalFrameB.Rotation.GetAngle(); hasLegacyReferenceAngle = true; return ref legacyReferenceAngle; } }

    /// <summary>
    /// Linear stiffness expressed as Hertz (cycles per second).
    /// </summary>
    /// <remarks>
    /// <para>Use zero for maximum stiffness.</para>
    /// </remarks>
    public ref float LinearHertz => ref _internal.LinearHertz;

    /// <summary>
    /// Angular stiffness as Hertz (cycles per second).
    /// </summary>
    /// <remarks>
    /// <para>Use zero for maximum stiffness.</para>
    /// </remarks>
    public ref float AngularHertz => ref _internal.AngularHertz;

    /// <summary>
    /// Linear damping ratio, non-dimensional.
    /// </summary>
    /// <remarks>
    /// <para>Use 1 for critical damping.</para>
    /// </remarks>
    public ref float LinearDampingRatio => ref _internal.LinearDampingRatio;

    /// <summary>
    /// Linear damping ratio, non-dimensional.
    /// </summary>
    /// <remarks>
    /// <para>Use 1 for critical damping.</para>
    /// </remarks>
    public ref float AngularDampingRatio => ref _internal.AngularDampingRatio;

    /// <summary>
    /// Set this flag to true if the attached bodies should collide
    /// </summary>
    public bool CollideConnected
    {
        get => _internal.Base.collideConnected != 0;
        set => _internal.Base.collideConnected = (byte)(value ? 1 : 0);
    }

    /// <summary>
    /// Application-defined managed data associated with this joint.
    /// </summary>
    /// <remarks>
    /// <para>The binding stores a managed handle in native user data. Assign null to clear it. Do not replace that native pointer outside the binding or treat it as an ordinary unmanaged context.</para>
    /// </remarks>
    public object? UserData
    {
        get => GetObjectAtPointer(_internal.Base.UserData);
        set => SetObjectAtPointer(ref _internal.Base.UserData, value);
    }

    /// <summary>
    /// Construct a weld joint definition with the supplied values
    /// </summary>
    /// <param name="bodyA">The first attached body</param>
    /// <param name="bodyB">The second attached body</param>
    /// <param name="anchorA">The local anchor point relative to bodyA's origin</param>
    /// <param name="anchorB">The local anchor point relative to bodyB's origin</param>
    /// <param name="referenceAngle">The bodyB angle minus bodyA angle in the reference state (radians)</param>
    /// <param name="linearHertz">Linear stiffness expressed as Hertz (cycles per second). Use zero for maximum stiffness</param>
    /// <param name="angularHertz">Angular stiffness as Hertz (cycles per second). Use zero for maximum stiffness</param>
    /// <param name="linearDampingRatio">Linear damping ratio, non-dimensional. Use 1 for critical damping</param>
    /// <param name="angularDampingRatio">Angular damping ratio, non-dimensional. Use 1 for critical damping</param>
    /// <param name="collideConnected">Set this flag to true if the attached bodies should collide</param>
    /// <param name="userData">User data</param>
    public WeldJointDef(
        Body bodyA,
        Body bodyB,
        Vec2 anchorA,
        Vec2 anchorB,
        float? referenceAngle = null,
        float? linearHertz = null,
        float? angularHertz = null,
        float? linearDampingRatio = null,
        float? angularDampingRatio = null,
        bool? collideConnected = null,
        object? userData = null)
    {
        BodyA = bodyA;
        BodyB = bodyB;
        LocalAnchorA = anchorA;
        LocalAnchorB = anchorB;
        ReferenceAngle = referenceAngle ?? ReferenceAngle;
        LinearHertz = linearHertz ?? LinearHertz;
        AngularHertz = angularHertz ?? AngularHertz;
        LinearDampingRatio = linearDampingRatio ?? LinearDampingRatio;
        AngularDampingRatio = angularDampingRatio ?? AngularDampingRatio;
        CollideConnected = collideConnected ?? CollideConnected;
        UserData = userData;
    }

    /// <summary>
    /// Construct a weld joint definition with the default values
    /// </summary>
    public WeldJointDef()
    {
        _internal = new();
    }
}
