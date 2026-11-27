using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary><see cref="World"/> counters with compatibility properties over the native layout.</summary>
[StructLayout(LayoutKind.Sequential)]
public unsafe ref struct Counters
{
    /// <summary>
    /// Number of bytes currently allocated for this world, using a native pointer-sized count.
    /// </summary>
    public readonly nuint AllocatedByteCount;
    /// <summary>
    /// Number of bodies in the world.
    /// </summary>
    public readonly int BodyCount;
    /// <summary>
    /// Number of shapes in the world.
    /// </summary>
    public readonly int ShapeCount;
    /// <summary>
    /// Number of contacts tracked by the world, including contacts that are not touching.
    /// </summary>
    public readonly int ContactCount;
    /// <summary>
    /// Number of joints in the world.
    /// </summary>
    public readonly int JointCount;
    /// <summary>
    /// Number of simulation islands in the world.
    /// </summary>
    public readonly int IslandCount;
    /// <summary>
    /// Temporary allocator usage, in bytes.
    /// </summary>
    public readonly int StackUsed;
    /// <summary>
    /// Height of the static-shape broad-phase tree.
    /// </summary>
    public readonly int StaticTreeHeight;
    /// <summary>
    /// Height of the dynamic-shape broad-phase tree.
    /// </summary>
    public readonly int TreeHeight;
    /// <summary>
    /// Number of tasks submitted during the most recent world step.
    /// </summary>
    public readonly int TaskCount;
    private fixed int nativeColors[24];
    /// <summary>
    /// Number of contacts touched by the collide pass (graph contacts + awake-set non-touching).
    /// </summary>
    public readonly int AwakeContactCount;
    /// <summary>
    /// Number of contacts recycled in the most recent step.
    /// </summary>
    public readonly int RecycledContactCount;
    /// <summary>
    /// Legacy 32-bit view of the number of bytes allocated for this world.
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="Counters.AllocatedByteCount"/> for the full native-sized value. This property uses unchecked truncation and can become negative when the count exceeds the signed 32-bit range.</para>
    /// </remarks>
    [Obsolete("Use AllocatedByteCount for a pointer-sized count.", false)]
    public int ByteCount => unchecked((int)AllocatedByteCount);
    /// <summary>
    /// Writable view of the first 12 constraint-graph color counts.
    /// </summary>
    /// <remarks>
    /// <para>This compatibility view aliases the same storage as <see cref="Counters.ConstraintColorCounts"/>; it does not copy the values. Use <see cref="Counters.ConstraintColorCounts"/> to inspect all 24 colors. The span must not outlive this counters value.</para>
    /// </remarks>
    [Obsolete("Use ConstraintColorCounts to access all 24 colors.", false)]
    public Span<int> ColorCounts
    {
        get { fixed (int* colors = nativeColors) return new(colors, 12); }
    }
    /// <summary>
    /// Counts of constraints in each of the 24 native constraint-graph colors.
    /// </summary>
    /// <remarks>
    /// <para>The span aliases this counters value and must not outlive it.</para>
    /// </remarks>
    public ReadOnlySpan<int> ConstraintColorCounts
    {
        get { fixed (int* colors = nativeColors) return new(colors, 24); }
    }
}
