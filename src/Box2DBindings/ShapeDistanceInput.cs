using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Initialize shape-distance input with an identity relative transform and radius adjustment disabled.
/// </summary>
/// <remarks>
/// <para>Assign both proxies before querying. default(<see cref="ShapeDistanceInput"/>) bypasses this constructor and leaves a zero rotation rather than the identity.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public struct ShapeDistanceInput
{
    /// <summary>
    /// The proxy for shape A
    /// </summary>
    public ShapeProxy ProxyA;
    /// <summary>
    /// The proxy for shape B
    /// </summary>
    public ShapeProxy ProxyB;
    /// <summary>
    /// Transform of shape B in shape A's frame, the relative pose B in A (see <see cref="Core.RelativeTransform"/>).
    /// </summary>
    /// <remarks>
    /// <para>The query is origin independent and runs in frame A.</para>
    /// </remarks>
    public Transform Transform;
    private byte useRadii;
    /// <summary>
    /// Should the proxy radius be considered?
    /// </summary>
    public bool UseRadii { get => useRadii != 0; set => useRadii = value ? (byte)1 : (byte)0; }
    /// <summary>
    /// Initialize shape-distance input with an identity relative transform and radius adjustment disabled.
    /// </summary>
    /// <remarks>
    /// <para>Assign both proxies before querying. default(<see cref="ShapeDistanceInput"/>) bypasses this constructor and leaves a zero rotation rather than the identity.</para>
    /// </remarks>
    public ShapeDistanceInput() { ProxyA = default; ProxyB = default; Transform = Transform.Identity; useRadii = 0; }
}
