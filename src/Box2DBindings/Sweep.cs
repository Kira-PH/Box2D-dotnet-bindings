using JetBrains.Annotations;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// This describes the motion of a body/shape for TOI computation.
/// </summary>
/// <remarks>
/// <para>Shapes are defined with respect to the body origin, which may not coincide with the center of mass.</para>
/// <para>However, to support dynamics we must interpolate the center of mass position.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public struct Sweep
{
#if NET5_0_OR_GREATER
    private static unsafe Transform b2GetSweepTransform(in Sweep sweep, float time) => b2GetSweepTransformFunction.Pointer(sweep, time);

    private static class b2GetSweepTransformFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Sweep, float, Transform> Pointer =
            (delegate* unmanaged[Cdecl]<in Sweep, float, Transform>)NativeInterop.GetExport("b2GetSweepTransform");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2GetSweepTransform", ExactSpelling = true)]
    private static extern Transform b2GetSweepTransform(in Sweep sweep, float time);
#endif

    /// <summary>
    /// Local center of mass position
    /// </summary>
    public Vec2 LocalCenter;

    /// <summary>
    /// Starting center of mass world position
    /// </summary>
    public Vec2 C1;

    /// <summary>
    /// Ending center of mass world position
    /// </summary>
    public Vec2 C2;

    /// <summary>
    /// Starting world rotation
    /// </summary>
    public Rotation Q1;

    /// <summary>
    /// Ending world rotation
    /// </summary>
    public Rotation Q2;
    
    /// <summary>
    /// Evaluate this transform sweep at a specific time.
    /// </summary>
    /// <param name="time">The time.</param>
    public Transform GetTransform(float time) => b2GetSweepTransform(this, time);

}