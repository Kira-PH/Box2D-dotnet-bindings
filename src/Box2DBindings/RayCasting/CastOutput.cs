using JetBrains.Annotations;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Low level ray cast or shape-cast output data.
/// </summary>
/// <remarks>
/// <para>Returns a zero fraction and normal in the case of initial overlap.</para>
/// <para>Also represents <c>b2WorldCastOutput</c> in single precision. The hit point is expressed in the cast's coordinate frame.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public readonly struct CastOutput
{
    /// <summary>
    /// The surface normal at the hit point
    /// </summary>
    public readonly Vec2 Normal;

    /// <summary>
    /// The surface hit point
    /// </summary>
    public readonly Pos2 Point;

    /// <summary>
    /// The fraction of the input translation at collision
    /// </summary>
    public readonly float Fraction;

    /// <summary>
    /// The number of iterations used
    /// </summary>
    public readonly int Iterations;

    private readonly byte hit;
    
    /// <summary>
    /// Did the cast hit?
    /// </summary>
    public bool Hit => hit != 0;
    internal CastOutput(CastOutput local, Transform frame)
    {
        Normal = Rotate(frame.Rotation, local.Normal); Point = TransformPoint(frame, local.Point);
        Fraction = local.Fraction; Iterations = local.Iterations; hit = local.hit;
    }
    internal CastOutput(CastOutput output, float fractionScale)
    {
        Normal = output.Normal; Point = output.Point; Fraction = output.Fraction * fractionScale;
        Iterations = output.Iterations; hit = output.hit;
    }
}
