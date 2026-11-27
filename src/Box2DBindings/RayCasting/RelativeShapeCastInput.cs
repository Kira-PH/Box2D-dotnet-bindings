using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Initialize an identity relative transform, zero translation, and maximum fraction of one.
/// </summary>
/// <remarks>
/// <para>Both proxies are initially empty and encroachment is disabled. Assign the proxies before casting. default(<see cref="RelativeShapeCastInput"/>) bypasses this constructor and leaves <see cref="MaxFraction"/> at zero.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public struct RelativeShapeCastInput
{
    /// <summary>
    /// Stationary shape A, with proxy points in its local coordinate frame.
    /// </summary>
    public ShapeProxy ProxyA;
    /// <summary>
    /// Moving shape B, with proxy points in its local coordinate frame.
    /// </summary>
    public ShapeProxy ProxyB;
    /// <summary>
    /// Initial pose of shape B relative to shape A's local frame.
    /// </summary>
    public Transform Transform;
    /// <summary>
    /// Translation of shape B expressed in shape A's frame, usually in meters.
    /// </summary>
    public Vec2 TranslationB;
    /// <summary>
    /// Maximum fraction of <see cref="TranslationB"/> to test.
    /// </summary>
    /// <remarks>
    /// <para>The constructor initializes this to one. The cast travels at most <see cref="MaxFraction"/> times <see cref="TranslationB"/>.</para>
    /// </remarks>
    public float MaxFraction;
    private byte canEncroach;
    /// <summary>
    /// Allow shapes initially touching to encroach within the shape-cast tolerance.
    /// </summary>
    /// <remarks>
    /// <para>This can improve mover sliding. The proxies must have a radius for encroachment to work.</para>
    /// </remarks>
    public bool CanEncroach { get => canEncroach != 0; set => canEncroach = value ? (byte)1 : (byte)0; }
    /// <summary>
    /// Initialize an identity relative transform, zero translation, and maximum fraction of one.
    /// </summary>
    /// <remarks>
    /// <para>Both proxies are initially empty and encroachment is disabled. Assign the proxies before casting. default(<see cref="RelativeShapeCastInput"/>) bypasses this constructor and leaves <see cref="MaxFraction"/> at zero.</para>
    /// </remarks>
    public RelativeShapeCastInput() { ProxyA = default; ProxyB = default; Transform = Transform.Identity; TranslationB = default; MaxFraction = 1; canEncroach = 0; }
}
