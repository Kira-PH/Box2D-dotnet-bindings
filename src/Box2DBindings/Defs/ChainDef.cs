using JetBrains.Annotations;
using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Used to create a chain of line segments. This is designed to eliminate ghost collisions with some limitations.
/// <ul>
/// <li>chains are one-sided</li>
/// <li>chains have no mass and should be used on static bodies</li>
/// <li>chains have a counter-clockwise winding order</li>
/// <li>chains are either a loop or open</li>
/// <li>new open chains need at least 2 points and explicit ghost vertices; loops need at least 3 points</li>
/// <li>the distance between any two points must be greater than B2_LINEAR_SLOP</li>
/// <li>a chain shape should not self intersect (this is not validated)</li>
/// <li>legacy open-chain <see cref="Points"/> includes two ghost endpoints, which do not produce collision edges</li>
/// <li>you may overlap two open chains on their first three and/or last three points to get smooth collision</li>
/// <li>a chain shape creates multiple line segment shapes on the body</li>
/// </ul>
/// https://en.wikipedia.org/wiki/Polygonal_chain<br/>
/// <b>Warning: Do not use chain shapes unless you understand the limitations. This is an advanced feature.</b>
/// </summary>
[PublicAPI]
public sealed class ChainDef
{
    //! \internal
    internal ChainDefInternal _internal = new();
    private bool nativePoints;
    internal SurfaceMaterial? LegacyLeadingMaterial => !nativePoints && !IsLoop && Materials.Length > 1 ? Materials[0] : null;

    /// <summary>
    /// Managed buffer of chain points used with the native explicit-ghost representation.
    /// </summary>
    /// <remarks>
    /// <para>Assigning this property selects the 3.2 representation: open chains need at least two actual points and separate <see cref="Ghost1"/>/<see cref="Ghost2"/> vertices; loops need at least three points and ignore ghosts. Points are copied into storage owned by this definition. The getter exposes the same buffer as <see cref="Points"/>; if <see cref="Points"/> was assigned using the legacy representation, it still includes the ghost endpoints.</para>
    /// </remarks>
    public ReadOnlySpan<Vec2> ChainPoints { get => Points; set { Points = value; nativePoints = true; } }
    /// <summary>
    /// Ghost vertex preceding the first actual point of an open chain.
    /// </summary>
    /// <remarks>
    /// <para>Used to suppress collisions at connected edges. Ignored for loops. With <see cref="ChainPoints"/>, supply ghosts explicitly; the legacy open-chain <see cref="Points"/> adapter derives them from the first and last stored vertices.</para>
    /// </remarks>
    public ref Vec2 Ghost1 => ref _internal.Ghost1;
    /// <summary>
    /// Ghost vertex following the last actual point of an open chain.
    /// </summary>
    /// <remarks>
    /// <para>Used to suppress collisions at connected edges. Ignored for loops. With <see cref="ChainPoints"/>, supply ghosts explicitly; the legacy open-chain <see cref="Points"/> adapter derives them from the first and last stored vertices.</para>
    /// </remarks>
    public ref Vec2 Ghost2 => ref _internal.Ghost2;
    /// <summary>
    /// Initialize an open-chain definition using actual chain points and explicit ghost vertices.
    /// </summary>
    /// <remarks>
    /// <para>Open chains need at least two actual points. Ghost vertices extend the neighboring edges to prevent ghost collisions. Points are copied into storage owned by this definition; changing <see cref="IsLoop"/> later switches to loop behavior and ignores ghosts.</para>
    /// </remarks>
    /// <param name="points">Actual chain vertices, excluding ghosts, in the owning body's local frame.</param>
    /// <param name="ghost1">Ghost vertex before the first chain point.</param>
    /// <param name="ghost2">Ghost vertex after the last chain point.</param>
    public ChainDef(ReadOnlySpan<Vec2> points, Vec2 ghost1, Vec2 ghost2)
    { ChainPoints = points; Ghost1 = ghost1; Ghost2 = ghost2; }

    internal unsafe ChainDefInternal Native
    {
        get
        {
            var value = _internal;
            if (value.IsLoop == 0 && !nativePoints)
            {
                if (value.Count < 4) throw new ArgumentException("Legacy open chains require at least four points including two ghosts.");
                value.Ghost1 = value.Points[0]; value.Ghost2 = value.Points[value.Count - 1];
                value.Points++; value.Count -= 2;
                if (value.MaterialCount > 1)
                {
                    value.Materials++; value.MaterialCount = value.Count - 1;
                }
            }
            return value;
        }
    }

    /// <summary>
    /// Creates a chain definition with the default values.
    /// </summary>
    public ChainDef()
    { }

    /// <summary>
    /// Initialize a chain definition from supplied local-space points.
    /// </summary>
    /// <remarks>
    /// <para>When autoGenerateGhostVertices is true for an open chain, extrapolated ghost vertices are generated from the first and last edges and points must contain at least two vertices.</para>
    /// <para>Otherwise this constructor uses the legacy <see cref="Points"/> representation: open-chain arrays include the two ghost endpoints, while loop arrays contain the actual loop vertices. Loops require at least three vertices.</para>
    /// </remarks>
    /// <param name="points">Chain vertices in the owning body's local frame. Points are copied into definition-owned storage.</param>
    /// <param name="autoGenerateGhostVertices">Whether to extrapolate ghosts for an open chain; defaults to false and is ignored for loops.</param>
    /// <exception cref="ArgumentException">Ghost generation is requested with fewer than two points.</exception>
    public ChainDef(ReadOnlySpan<Vec2> points, bool autoGenerateGhostVertices = false)
    {
        if (autoGenerateGhostVertices && !IsLoop)
        {
            if (points.Length < 2) throw new ArgumentException("At least two chain points are required.", nameof(points));
            ChainPoints = points;
            Ghost1 = 2 * points[0] - points[1];
            Ghost2 = 2 * points[^1] - points[^2];
        }
        else Points = points;
    }

    /// <summary>
    /// Destructor for <see cref="ChainDef"/>.
    /// </summary>
    unsafe ~ChainDef()
    {
        // Free the points and materials if they were allocated
        if ((nint)_internal.Points != 0)
        {
            Marshal.FreeHGlobal((nint)_internal.Points);
            _internal.Points = (Vec2*)0;
            _internal.Count = 0;
        }
        if ((nint)_internal.Materials != 0 && materialsAllocated)
        {
            Marshal.FreeHGlobal((nint)_internal.Materials);
            _internal.Materials = (SurfaceMaterial*)0;
            _internal.MaterialCount = 0;
        }
    }

    /// <summary>
    /// Application-defined managed data associated with this world.
    /// </summary>
    /// <remarks>
    /// <para>The binding stores a managed handle in native user data. Assign null to clear it. Do not replace that native pointer outside the binding or treat it as an ordinary unmanaged context.</para>
    /// </remarks>
    public object? UserData
    {
        get => GetObjectAtPointer(_internal.UserData);
        set => SetObjectAtPointer(ref _internal.UserData, value);
    }

    /// <summary>
    /// An array of at least 4 points.
    /// </summary>
    /// <remarks>
    /// <para>These are cloned and may be temporary.</para>
    /// </remarks>
    [Obsolete("Use ChainPoints with Ghost1 and Ghost2. Legacy open-chain Points includes the two ghost endpoints.", false)]
    public unsafe ReadOnlySpan<Vec2> Points
    {
        get
        {
            if (_internal.Points == null)
                return ReadOnlySpan<Vec2>.Empty;
            return new(_internal.Points, _internal.Count);
        }
        set
        {
            nativePoints = false;
            if (_internal.Points != null)
            {
                Marshal.FreeHGlobal((nint)_internal.Points);
                _internal.Points = (Vec2*)0;
                _internal.Count = 0;
            }
            if (value.Length > 0)
            {
                _internal.Points = (Vec2*)Marshal.AllocHGlobal(value.Length * sizeof(Vec2));
                for (int i = 0; i < value.Length; i++)
                    _internal.Points[i] = value[i];
                _internal.Count = value.Length;
            }
        }
    }

    private bool materialsAllocated;

    /// <summary>
    /// Surface materials for each segment.
    /// </summary>
    /// <remarks>
    /// <para>These are cloned.</para>
    /// </remarks>
    public unsafe ReadOnlySpan<SurfaceMaterial> Materials
    {
        get
        {
            if (_internal.Materials == null)
                return ReadOnlySpan<SurfaceMaterial>.Empty;
            return new(_internal.Materials, _internal.MaterialCount);
        }
        set
        {
            if (_internal.Materials != null && materialsAllocated)
            {
                Marshal.FreeHGlobal((nint)_internal.Materials);
                _internal.Materials = (SurfaceMaterial*)0;
                _internal.MaterialCount = 0;
            }
            if (value.Length > 0)
            {
                _internal.Materials = (SurfaceMaterial*)Marshal.AllocHGlobal(value.Length * sizeof(SurfaceMaterial));
                for (int i = 0; i < value.Length; i++)
                    _internal.Materials[i] = value[i];
                _internal.MaterialCount = value.Length;
                materialsAllocated = true;
            }
        }
    }

    /// <summary>
    /// Contact filtering data.
    /// </summary>
    public ref Filter Filter => ref _internal.Filter;

    /// <summary>
    /// Indicates a closed chain formed by connecting the first and last points
    /// </summary>
    public bool IsLoop
    {
        get => _internal.IsLoop != 0;
        set => _internal.IsLoop = value ? (byte)1 : (byte)0;
    }

    /// <summary>
    /// Enable sensors to detect this chain.
    /// </summary>
    /// <remarks>
    /// <para>False by default.</para>
    /// </remarks>
    public bool EnableSensorEvents
    {
        get => _internal.EnableSensorEvents != 0;
        set => _internal.EnableSensorEvents = value ? (byte)1 : (byte)0;
    }
}
