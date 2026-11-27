using JetBrains.Annotations;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// The explosion definition is used to configure options for explosions.
/// </summary>
/// <remarks>
/// <para>Explosions consider shape geometry when computing the impulse.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public struct ExplosionDef
{
#if NET5_0_OR_GREATER
    private static unsafe ExplosionDef b2DefaultExplosionDef() => b2DefaultExplosionDefFunction.Pointer();

    private static class b2DefaultExplosionDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ExplosionDef> Pointer =
            (delegate* unmanaged[Cdecl]<ExplosionDef>)NativeInterop.GetExport("b2DefaultExplosionDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultExplosionDef", ExactSpelling = true)]
    private static extern ExplosionDef b2DefaultExplosionDef();
#endif
    
    /// <summary>
    /// Mask bits to filter shapes
    /// </summary>
    public ulong MaskBits;

    /// <summary>
    /// The center of the explosion in world space
    /// </summary>
    public Pos2 Position;

    /// <summary>
    /// The radius of the explosion
    /// </summary>
    public float Radius;

    /// <summary>
    /// The falloff distance beyond the radius.
    /// </summary>
    /// <remarks>
    /// <para>Impulse is reduced to zero at this distance.</para>
    /// </remarks>
    public float Falloff;

    /// <summary>
    /// Impulse per unit length.
    /// </summary>
    /// <remarks>
    /// <para>This applies an impulse according to the shape perimeter that is facing the explosion.</para>
    /// <para>Explosions only apply to circles, capsules, and polygons.</para>
    /// <para>This may be negative for implosions.</para>
    /// </remarks>
    public float ImpulsePerLength;
    
    /// <summary>
    /// The default explosion definition.
    /// </summary>
    private static ExplosionDef Default => b2DefaultExplosionDef();
    
    /// <summary>
    /// Creates a new explosion definition with the default values.
    /// </summary>
    public ExplosionDef()
    {
        this = Default;
    }
    
    /// <summary>
    /// Initialize an explosion definition using the supplied settings.
    /// </summary>
    /// <remarks>
    /// <para>Explosions consider shape geometry and only apply to circles, capsules, and polygons. Negative impulse permits an implosion. Impulse is weighted by the shape perimeter facing the explosion.</para>
    /// </remarks>
    /// <param name="maskBits">Category mask used to filter affected shapes.</param>
    /// <param name="position">Explosion center in world coordinates.</param>
    /// <param name="radius">Radius within which the full explosion impulse applies, usually in meters.</param>
    /// <param name="falloff">Additional distance over which the impulse falls to zero, usually in meters.</param>
    /// <param name="impulsePerLength">Impulse per unit of exposed shape perimeter; may be negative for an implosion.</param>
    public ExplosionDef(ulong maskBits, Pos2 position, float radius, float falloff, float impulsePerLength)
    {
        this = Default;
        MaskBits = maskBits;
        Position = position;
        Radius = radius;
        Falloff = falloff;
        ImpulsePerLength = impulsePerLength;
    }
    
}