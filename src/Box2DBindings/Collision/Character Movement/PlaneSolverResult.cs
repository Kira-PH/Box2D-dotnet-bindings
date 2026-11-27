using JetBrains.Annotations;
using System;
using System.Runtime.InteropServices;

namespace Box2D.Character_Movement;

/// <summary>
/// Result returned by <see cref="Mover.SolvePlanes(in Vec2, CollisionPlane[])"/>.
/// </summary>
[StructLayout(LayoutKind.Explicit)]
[PublicAPI]
public readonly struct PlaneSolverResult
{
    /// <summary>
    /// The final relative translation.
    /// </summary>
    [FieldOffset(0)]
    public readonly Vec2 Delta;
    /// <summary>Legacy name for the solved translation delta.</summary>
    [Obsolete("Use Delta instead.", false)]
    [FieldOffset(0)]
    public readonly Vec2 Translation;

    /// <summary>
    /// The number of iterations used by the plane solver.
    /// </summary>
    /// <remarks>
    /// <para>For diagnostics.</para>
    /// </remarks>
    [FieldOffset(8)]
    public readonly int IterationCount;
}
