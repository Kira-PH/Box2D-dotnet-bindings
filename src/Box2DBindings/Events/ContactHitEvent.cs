using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// A hit touch event is generated when two shapes collide with a speed faster than the hit speed threshold.
/// </summary>
/// <remarks>
/// <para>This may be reported for speculative contacts that have a confirmed impulse.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly struct ContactHitEvent
{
    /// <summary>
    /// The first shape
    /// </summary>
    public readonly Shape ShapeA;

    /// <summary>
    /// The second shape
    /// </summary>
    public readonly Shape ShapeB;

    /// <summary>
    /// Id of the contact.
    /// </summary>
    /// <remarks>
    /// <para>Warning: this contact may have been destroyed</para>
    /// <para>See: <see cref="ContactId.Valid"/></para>
    /// </remarks>
    public readonly ContactId ContactId;

    /// <summary>
    /// Point where the shapes hit.
    /// </summary>
    /// <remarks>
    /// <para>This is a mid-point between the two surfaces.</para>
    /// <para>It could be a speculative point where the shapes were not touching at the beginning of the time step.</para>
    /// <para>The point is reconstructed after the step, so when both bodies are moving it may trail the impact by up to one step of motion.</para>
    /// </remarks>
    public readonly Pos2 Point;

    /// <summary>
    /// <see cref="Normal"/> vector pointing from shape A to shape B
    /// </summary>
    public readonly Vec2 Normal;

    /// <summary>
    /// The speed the shapes are approaching.
    /// </summary>
    /// <remarks>
    /// <para>Always positive.</para>
    /// <para>Typically in meters per second.</para>
    /// </remarks>
    public readonly float ApproachSpeed;
}