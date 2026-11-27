using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>A box sweep for dynamic-tree broad-phase traversal.</summary>
[StructLayout(LayoutKind.Sequential)]
public struct BoxCastInput
{
    /// <summary>
    /// The <see cref="AABB"/> to cast, in the tree's frame.
    /// </summary>
    public AABB Box;
    /// <summary>
    /// The sweep translation.
    /// </summary>
    public Vec2 Translation;
    /// <summary>
    /// The maximum fraction of the translation to consider, typically 1.
    /// </summary>
    public float MaxFraction;
}

/// <summary>
/// Process the clipped <see cref="AABB"/> sweep for a broad-phase proxy.
/// </summary>
/// <remarks>
/// <para>Return zero to terminate traversal, a value less than input.<see cref="BoxCastInput.MaxFraction"/> to clip the cast, or input.<see cref="BoxCastInput.MaxFraction"/> to continue without clipping.</para>
/// <para>This is a broad-phase box test, not an exact shape intersection test. The input reference is valid only for this callback.</para>
/// </remarks>
/// <param name="input">Current clipped box, translation, and maximum fraction.</param>
/// <param name="proxyId">Identifier of the candidate proxy.</param>
/// <param name="userData">All 64 bits of the proxy's application data.</param>
/// <param name="context">Application-owned native query context.</param>
/// <returns>The updated maximum cast fraction, or zero to terminate.</returns>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate float TreeBoxCastCallback(in BoxCastInput input, int proxyId, ulong userData, nint context);
