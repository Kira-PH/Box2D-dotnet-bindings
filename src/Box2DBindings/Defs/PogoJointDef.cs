namespace Box2D;

/// <summary>
/// Definition for a spring-like support joint acting along a contact normal.
/// </summary>
/// <remarks>
/// <para>Set the contact normal, spring frequency, damping, rest length, and tension/compression limits. A pogo joint is typically recreated each frame; <see cref="Impulse"/> and <see cref="Velocity"/> carry its internal state forward for smoother spring behavior. Construction uses the native defaults.</para>
/// </remarks>
public sealed class PogoJointDef
{
    internal PogoJointDefInternal _internal = new();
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
    /// <see cref="Normal"/> vector at the contact
    /// </summary>
    public ref Vec2 Normal => ref _internal.Normal;
    /// <summary>
    /// The spring stiffness Hertz, cycles per second
    /// </summary>
    public ref float Hertz => ref _internal.Hertz;
    /// <summary>
    /// The spring damping ratio, non-dimensional
    /// </summary>
    public ref float DampingRatio => ref _internal.DampingRatio;
    /// <summary>
    /// Spring length.
    /// </summary>
    public ref float RestLength => ref _internal.RestLength;
    /// <summary>
    /// Maximum tension force.
    /// </summary>
    /// <remarks>
    /// <para>Controls how sticky the mover is to ground.</para>
    /// </remarks>
    public ref float MaxTensionForce => ref _internal.MaxTensionForce;
    /// <summary>
    /// Maximum compression force.
    /// </summary>
    /// <remarks>
    /// <para>How hard the pogo pushes the mover up from the ground.</para>
    /// </remarks>
    public ref float MaxCompressionForce => ref _internal.MaxCompressionForce;
    /// <summary>
    /// The initial pogo internal impulse.
    /// </summary>
    /// <remarks>
    /// <para>The pogo is typically recreated every frame.</para>
    /// <para>This gives a way to move the internal state forward for smoother spring behavior.</para>
    /// </remarks>
    public ref float Impulse => ref _internal.Impulse;
    /// <summary>
    /// The initial pogo internal velocity.
    /// </summary>
    /// <remarks>
    /// <para>The pogo is typically recreated every frame.</para>
    /// <para>This gives a way to move the internal state forward for smoother spring behavior.</para>
    /// </remarks>
    public ref float Velocity => ref _internal.Velocity;
}
