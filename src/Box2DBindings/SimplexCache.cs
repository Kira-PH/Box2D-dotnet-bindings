using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Used to warm start the GJK simplex.
/// </summary>
/// <remarks>
/// <para>If you call this function multiple times with nearby transforms this might improve performance.</para>
/// <para>Otherwise you can zero initialize this.</para>
/// <para>The distance cache must be initialized to zero on the first call.</para>
/// <para>Users should generally just zero initialize this structure for each call.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public struct SimplexCache
{
    /// <summary>
    /// The number of stored simplex points
    /// </summary>
    public ushort Count;

    /// <summary>
    /// The cached simplex indices on shape A
    /// </summary>
    public fixed byte IndexA[3];

    /// <summary>
    /// The cached simplex indices on shape B
    /// </summary>
    public fixed byte IndexB[3];
}