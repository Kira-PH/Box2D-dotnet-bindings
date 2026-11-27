using JetBrains.Annotations;
using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// A manifold point is a contact point belonging to a contact manifold.
/// </summary>
/// <remarks>
/// <para>It holds details related to the geometry and dynamics of the contact points.</para>
/// <para>Box2D uses speculative collision so some contact points may be separated.</para>
/// <para>You may use the maxNormalImpulse to determine if there was an interaction during the time step.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public readonly struct ManifoldPoint
{
    /// <summary>
    /// Removed stored world position.
    /// </summary>
    /// <remarks>
    /// <para>Use with body A for contacts, or for standalone queries.</para>
    /// <para>Use <see cref="GetWorldPoint"/> for contacts, or <see cref="LocalManifoldPoint.Point"/> for standalone queries.</para>
    /// </remarks>
    /// <exception cref="NotSupportedException">The original native operation is unavailable.</exception>
    [Obsolete("Use GetWorldPoint(bodyA) for contacts, or LocalManifoldPoint.Point for standalone queries.", true)]
    public Pos2 Point => throw new NotSupportedException("A world point requires body context. Use GetWorldPoint(bodyA), or LocalManifoldPoint.Point for standalone queries.");

    /// <summary>
    /// Location of the contact point relative to body A's center of mass in world axes (shape origin for standalone queries)
    /// </summary>
    public readonly Vec2 AnchorA;

    /// <summary>
    /// Location of the contact point relative to body B's center of mass in world axes (shape origin for standalone queries)
    /// </summary>
    public readonly Vec2 AnchorB;

    /// <summary>
    /// The separation of the contact point, negative if penetrating
    /// </summary>
    public readonly float Separation;

    /// <summary>
    /// The impulse along the manifold normal vector.
    /// </summary>
    public readonly float NormalImpulse;

    /// <summary>
    /// The friction impulse
    /// </summary>
    public readonly float TangentImpulse;

    /// <summary>
    /// The total normal impulse applied across sub-stepping and restitution.
    /// </summary>
    /// <remarks>
    /// <para>This is important to identify speculative contact points that had an interaction in the time step.</para>
    /// </remarks>
    public readonly float TotalNormalImpulse;

    /// <summary>
    /// Relative normal velocity pre-solve.
    /// </summary>
    /// <remarks>
    /// <para>Used for hit events.</para>
    /// <para>If the normal impulse is zero then there was no hit.</para>
    /// <para>Negative means shapes are approaching.</para>
    /// </remarks>
    public readonly float NormalVelocity;

    /// <summary>
    /// Cached separation used for contact recycling
    /// </summary>
    public readonly float BaseSeparation;

    /// <summary>
    /// Uniquely identifies a contact point between two shapes
    /// </summary>
    public readonly ushort Id;

    private readonly byte persisted;
    
    /// <summary>
    /// Did this contact point exist the previous step?
    /// </summary>
    public bool Persisted => persisted != 0;
    /// <summary>
    /// Reconstruct the contact point in world coordinates using body A's current center of mass.
    /// </summary>
    /// <remarks>
    /// <para><see cref="AnchorA"/> is an offset in world axes. Read the center from the same simulation state as the manifold; moving or destroying body A before this call can invalidate that interpretation. For standalone collision queries, use <see cref="LocalManifoldPoint.Point"/> in frame A instead.</para>
    /// </remarks>
    /// <param name="bodyA">Body A of the contact that supplied this manifold point.</param>
    /// <returns>The current world center of mass of body A plus <see cref="AnchorA"/>.</returns>
    public Pos2 GetWorldPoint(Body bodyA) => bodyA.WorldCenter + AnchorA;
    internal ManifoldPoint(Vec2 anchorA, Vec2 anchorB, float separation, ushort id)
    {
        AnchorA = anchorA; AnchorB = anchorB; Separation = separation; Id = id;
        NormalImpulse = TangentImpulse = TotalNormalImpulse = NormalVelocity = BaseSeparation = 0; persisted = 0;
    }
}
