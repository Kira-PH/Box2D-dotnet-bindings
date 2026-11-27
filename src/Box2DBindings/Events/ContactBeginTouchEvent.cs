using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Event generated when two shapes begin touching.
/// </summary>
/// <remarks>
/// <para><see cref="Box2D.ContactId"/> can be retained to track the contact, but must be validated before later queries. <see cref="ContactId.GetData"/> returns the current manifold, not the initial pre-solver snapshot removed in 3.2.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly struct ContactBeginTouchEvent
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
    /// The transient contact id.
    /// </summary>
    /// <remarks>
    /// <para>This contact may be destroyed automatically when the world is modified or simulated.</para>
    /// <para>Use <see cref="ContactId.Valid"/> before using this id.</para>
    /// </remarks>
    public readonly ContactId ContactId;

    /// <summary>
    /// The removed initial manifold snapshot.
    /// </summary>
    /// <remarks>
    /// <para>The begin event no longer snapshots a manifold. Use <see cref="ContactId.GetData"/>().<see cref="ContactData.Manifold"/> for the current manifold.</para>
    /// </remarks>
    /// <exception cref="NotSupportedException">The original native operation is unavailable.</exception>
    [Obsolete("The begin event no longer snapshots a manifold. Use ContactId.GetData().Manifold for the current manifold.", true)]
    public Manifold Manifold => throw new NotSupportedException("The initial manifold snapshot is unavailable. Use ContactId.GetData().Manifold for the current manifold.");
}