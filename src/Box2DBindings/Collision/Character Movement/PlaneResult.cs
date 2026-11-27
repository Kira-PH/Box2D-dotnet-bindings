using JetBrains.Annotations;
using System.Runtime.InteropServices;

namespace Box2D.Character_Movement;

/// <summary>
/// These are the collision planes returned from <see cref="World.CollideMover(in Capsule, QueryFilter, PlaneResultCallback)"/>.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public readonly struct PlaneResult
{
    /// <summary>
    /// The collision plane between the mover and a convex shape.
    /// </summary>
    public readonly Plane Plane;

    /// <summary>
    /// The collision point on the shape.
    /// </summary>
    public readonly Vec2 Point;
    
    private readonly byte hit;

    /// <summary>
    /// Did the collision register a hit?
    /// </summary>
    /// <remarks>
    /// <para>If not this plane should be ignored.</para>
    /// </remarks>
    public bool Hit => hit != 0;
}