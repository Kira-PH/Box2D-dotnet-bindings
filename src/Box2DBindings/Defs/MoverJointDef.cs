namespace Box2D;

/// <summary>
/// Definition for a joint that drives a dynamic character mover with velocity commands.
/// </summary>
/// <remarks>
/// <para>The x- and y-directions are controlled independently; rotation is not affected. Construction uses Box2D defaults. Configure the bodies and local frames through <see cref="Base"/> before creating the joint.</para>
/// </remarks>
public sealed class MoverJointDef
{
    internal MoverJointDefInternal _internal = new();
    /// <summary>
    /// Base joint definition
    /// </summary>
    public ref JointDef Base => ref _internal.Base;
    /// <summary>
    /// The first attached body
    /// </summary>
    public ref Body BodyA => ref _internal.Base.BodyA;
    /// <summary>
    /// The second attached body
    /// </summary>
    public ref Body BodyB => ref _internal.Base.BodyB;
    /// <summary>
    /// Desired relative linear velocity, usually in meters per second.
    /// </summary>
    public ref Vec2 LinearVelocity => ref _internal.LinearVelocity;
    /// <summary>
    /// The maximum motor force in newtons.
    /// </summary>
    public ref Vec2 MaxVelocityForce => ref _internal.MaxVelocityForce;
}
