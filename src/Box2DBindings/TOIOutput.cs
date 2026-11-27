using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// State, hit point, hit normal, and sweep fraction from a time-of-impact query.
/// </summary>
/// <remarks>
/// <para>Check <see cref="State"/> before interpreting the hit geometry. <see cref="Fraction"/> is a time fraction within the input sweep interval.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly struct TOIOutput
{
    /// <summary>
    /// The type of result
    /// </summary>
    public readonly TOIState State;

    /// <summary>
    /// The hit point
    /// </summary>
    public readonly Vec2 Point;
    /// <summary>
    /// The hit normal
    /// </summary>
    public readonly Vec2 Normal;
    /// <summary>Sweep time as a fraction of the full motion.</summary>
    public readonly float Fraction;
}
