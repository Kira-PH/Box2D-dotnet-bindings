using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// <see cref="World"/> storage-capacity hints used to reserve native memory.
/// </summary>
/// <remarks>
/// <para>Dynamic counts include kinematic bodies and shapes. These values do not impose simulation limits. Reuse <see cref="World.MaxCapacity"/> from a representative world to reduce later allocations.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public struct Capacity
{
    /// <summary>
    /// Number of expected static shapes.
    /// </summary>
    public int StaticShapeCount;
    /// <summary>
    /// Number of expected dynamic and kinematic shapes.
    /// </summary>
    public int DynamicShapeCount;
    /// <summary>
    /// Number of expected static bodies.
    /// </summary>
    public int StaticBodyCount;
    /// <summary>
    /// Number of expected dynamic and kinematic bodies.
    /// </summary>
    public int DynamicBodyCount;
    /// <summary>
    /// Number of expected contacts.
    /// </summary>
    public int ContactCount;
    /// <summary>
    /// Reserve arena allocator space, used for temporary allocations.
    /// </summary>
    /// <remarks>
    /// <para>The capacity is in bytes and reserves temporary allocation storage.</para>
    /// </remarks>
    public int ArenaByteCount;
}
