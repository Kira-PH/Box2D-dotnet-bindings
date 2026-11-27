using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Contact begin, end, and hit events buffered by the most recent world step.
/// </summary>
/// <remarks>
/// <para>All three event spans alias native world storage. Consume them before another step or world mutation; destroying bodies or shapes can invalidate their contents. Begin events identify contacts and do not contain the old pre-solver manifold snapshot.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe struct ContactEvents
{
    internal readonly ContactBeginTouchEvent* beginEvents;
    internal readonly ContactEndTouchEvent* endEvents;
    internal readonly ContactHitEvent* hitEvents;
    internal readonly int beginCount, endCount, hitCount;
    /// <summary>Begin events with persistent contact identifiers.</summary>
    public ReadOnlySpan<ContactBeginTouchEvent> BeginEvents => new(beginEvents, beginCount);
    /// <summary>End touch events.</summary>
    public ReadOnlySpan<ContactEndTouchEvent> EndEvents => new(endEvents, endCount);
    /// <summary>Hit events.</summary>
    public ReadOnlySpan<ContactHitEvent> HitEvents => new(hitEvents, hitCount);
}
