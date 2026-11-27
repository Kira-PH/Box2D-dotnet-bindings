using JetBrains.Annotations;
using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// A convex hull.
/// </summary>
/// <remarks>
/// <para>Used to create convex polygons.</para>
/// <para><b>Warning: Do not modify these values directly, instead use <see cref="Hull.Compute"/></b></para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public ref struct Hull
{
#if NET5_0_OR_GREATER
    private static unsafe Hull b2ComputeHull(Vec2* points, int count) => b2ComputeHullFunction.Pointer(points, count);

    private static class b2ComputeHullFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Vec2*, int, Hull> Pointer =
            (delegate* unmanaged[Cdecl]<Vec2*, int, Hull>)NativeInterop.GetExport("b2ComputeHull");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ComputeHull", ExactSpelling = true)]
    private static extern Hull b2ComputeHull(Vec2* points, int count);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2ValidateHull(in Hull hull) => b2ValidateHullFunction.Pointer(hull);

    private static class b2ValidateHullFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Hull, byte> Pointer =
            (delegate* unmanaged[Cdecl]<in Hull, byte>)NativeInterop.GetExport("b2ValidateHull");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ValidateHull", ExactSpelling = true)]
    private static extern byte b2ValidateHull(in Hull hull);
#endif
    
    private fixed float points[MAX_POLYGON_VERTICES * 2];

    private int count;
    
    /// <summary>
    /// Computes a hull from a set of points.
    /// </summary>
    /// <param name="points">
    /// The points to compute the hull from
    /// </param>
    /// <remarks>
    /// <para>This is a copy constructor.</para>
    /// <para>The hull will be computed and stored in this instance.</para>
    /// </remarks>
    public Hull(Span<Vec2> points)
    {
        this = Compute(points);
    }
    
    /// <summary>
    /// The final points of this hull
    /// </summary>
    public unsafe ReadOnlySpan<Vec2> Points
    {
        get
        {
            fixed (float* ptr = points)
            {
                if (count > MAX_POLYGON_VERTICES)
                    throw new ArgumentOutOfRangeException(nameof(count), $"Count cannot be greater than {MAX_POLYGON_VERTICES}");
                
                return new(ptr, count);
            }
        }
    }
    
    /// <summary>
    /// Compute the convex hull of a set of points. Returns an empty hull if it fails.
    /// Some failure cases:
    /// <ul>
    /// <li>all points very close together</li>
    /// <li>all points on a line</li>
    /// <li>less than 3 points</li>
    /// <li>more than B2_MAX_POLYGON_VERTICES points</li>
    /// </ul>
    /// This welds close points and removes collinear points.
    /// </summary>
    /// <remarks>
    /// <b>Warning: Do not modify a hull once it has been computed</b>
    /// </remarks>
    public static unsafe Hull Compute(ReadOnlySpan<Vec2> points)
    {
        if (points.Length > MAX_POLYGON_VERTICES)
            throw new ArgumentException($"Hull can only contain up to {MAX_POLYGON_VERTICES} points");
        
        fixed (Vec2* pointsPtr = points)
            return b2ComputeHull(pointsPtr, points.Length);
    }
    
    /// <summary>
    /// This determines if this hull is valid.
    /// </summary>
    /// <remarks>
    /// <para>Checks for: - convexity - collinear points This is expensive and should not be called at runtime.</para>
    /// <para>This is not obsolete, but is expensive and should not be called at runtime</para>
    /// </remarks>
    [Obsolete("This is not obsolete, but is expensive and should not be called at runtime")]
    public bool Valid => b2ValidateHull(in this) != 0;
}