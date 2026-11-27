using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// The contact data for two shapes.
/// </summary>
/// <remarks>
/// <para>By convention the manifold normal points from shape A to shape B.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly struct ContactData
{
    /// <summary>
    /// The contact id.
    /// </summary>
    /// <remarks>
    /// <para>You may hold onto this to track a contact across time steps.</para>
    /// <para>This id may become orphaned.</para>
    /// <para>Use <see cref="ContactId.Valid"/> before using it for other functions.</para>
    /// </remarks>
    public readonly ContactId ContactId;
    /// <summary>
    /// The first shape in the contact
    /// </summary>
    public readonly Shape ShapeA;
    /// <summary>
    /// The second shape in the contact
    /// </summary>
    public readonly Shape ShapeB;
    /// <summary>
    /// The contact manifold
    /// </summary>
    public readonly Manifold Manifold;
}