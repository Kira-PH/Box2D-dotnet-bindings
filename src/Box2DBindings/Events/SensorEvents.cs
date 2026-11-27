using JetBrains.Annotations;
using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Sensor events are buffered in the Box2D world and are available as begin/end overlap event arrays after
/// the time step is complete.
/// </summary>
/// <remarks>
/// <para>Note: these may become invalid if bodies and/or shapes are destroyed</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public readonly unsafe ref struct SensorEvents
{
    internal readonly SensorBeginTouchEvent* beginEvents;

    internal readonly SensorEndTouchEvent* endEvents;

    internal readonly int beginCount;
	
    internal readonly int endCount;
	
    /// <summary>
    /// Array of sensor begin touch events
    /// </summary>
    public ReadOnlySpan<SensorBeginTouchEvent> BeginEvents => new(beginEvents, beginCount);

    /// <summary>
    /// Array of sensor end touch events
    /// </summary>
    public ReadOnlySpan<SensorEndTouchEvent> EndEvents => new(endEvents, endCount);
}