using JetBrains.Annotations;

namespace Box2D;

/// <summary>
/// The filter joint is used to disable collision between two bodies.
/// </summary>
/// <remarks>
/// <para>As a side effect of being a joint, it also keeps the two bodies in the same simulation island.</para>
/// </remarks>
[PublicAPI]
public sealed class FilterJointDef
{
    /// <summary>
    /// Base joint definition
    /// </summary>
    public ref JointDef Base => ref _internal.Base;
    /// <summary>
    /// The first local joint frame
    /// </summary>
    public ref Transform LocalFrameA => ref _internal.Base.LocalFrameA;
    /// <summary>
    /// The second local joint frame
    /// </summary>
    public ref Transform LocalFrameB => ref _internal.Base.LocalFrameB;

    //! \internal
    internal FilterJointDefInternal _internal = new();

    /// <summary>
    /// The first attached body
    /// </summary>
    public ref Body BodyA => ref _internal.Base.BodyA;

    /// <summary>
    /// The second attached body
    /// </summary>
    public ref Body BodyB => ref _internal.Base.BodyB;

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
    /// Constructs a new filter joint definition with the supplied values.
    /// </summary>
    /// <param name="bodyA">The first attached body.</param>
    /// <param name="bodyB">The second attached body.</param>
    /// <param name="userData">User data</param>
    public FilterJointDef(
        Body bodyA,
        Body bodyB,
        object? userData = null)
    {
        BodyA = bodyA;
        BodyB = bodyB;
        UserData = userData;
    }
    
    /// <summary>
    /// Constructs a filter joint definition with the default values.
    /// </summary>
    public FilterJointDef()
    {
        _internal = new ();
    }
}
