using System.Runtime.InteropServices;
using JetBrains.Annotations;
using System;

namespace Box2D;

/// <summary>
/// Utility functions for collecting profiling and memory statistics from Box2D.
/// </summary>
[PublicAPI]
public static class Stats
{
#if NET5_0_OR_GREATER
    private static unsafe nuint b2GetByteCount() => b2GetByteCountFunction.Pointer();

    private static class b2GetByteCountFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nuint> Pointer =
            (delegate* unmanaged[Cdecl]<nuint>)NativeInterop.GetExport("b2GetByteCount");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2GetByteCount", ExactSpelling = true)]
    private static extern nuint b2GetByteCount();
#endif
    
    /// <summary>
    /// Legacy signed 32-bit view of Box2D's total allocated bytes.
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="GetAllocatedByteCount"/> for the complete native-sized count. This adapter performs unchecked truncation.</para>
    /// </remarks>
    /// <returns>The low 32 bits of the allocation count interpreted as a signed integer.</returns>
    [Obsolete("Use GetAllocatedByteCount for a pointer-sized byte count.", false)]
    public static int GetAllocatedBytes() => unchecked((int)GetAllocatedByteCount());

    /// <summary>
    /// Get the total number of bytes currently allocated by Box2D.
    /// </summary>
    /// <remarks>
    /// <para>The result uses a native pointer-sized unsigned count and includes allocations across worlds.</para>
    /// </remarks>
    /// <returns>The current Box2D allocation count in bytes.</returns>
    public static nuint GetAllocatedByteCount() => b2GetByteCount();

    /// <summary>
    /// Get timings for the supplied world's most recent step.
    /// </summary>
    /// <param name="world">World whose statistics are requested.</param>
    /// <returns>Step timings in milliseconds.</returns>
    public static Profile GetWorldProfile(World world) => world.Profile;

    /// <summary>
    /// Get object counts, memory usage, and broad-phase statistics for a world.
    /// </summary>
    /// <param name="world">World whose statistics are requested.</param>
    /// <returns>A snapshot of the world counters.</returns>
    public static Counters GetWorldCounters(World world) => world.Counters;

    /// <summary>
    /// Write the supplied world's memory statistics to box2d_memory.txt.
    /// </summary>
    /// <param name="world">World whose statistics are requested.</param>
    public static void DumpMemoryStats(World world) => world.DumpMemoryStats();
}
