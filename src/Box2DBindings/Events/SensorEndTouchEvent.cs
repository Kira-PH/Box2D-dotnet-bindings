using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// An end touch event is generated when a shape stops overlapping a sensor shape.
/// </summary>
/// <remarks>
/// <para>These include things like setting the transform, destroying a body or shape, or changing a filter.</para>
/// <para>You will also get an end event if the sensor or visitor are destroyed.</para>
/// <para>Therefore you should always confirm the shape is valid using <see cref="Shape.Valid"/>.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly struct SensorEndTouchEvent
{
    /// <summary>
    /// The id of the sensor shape<br/>
    ///	<b>Warning: this shape may have been destroyed</b>
    /// </summary>
    public readonly Shape SensorShape;

    /// <summary>
    /// The id of the dynamic shape that stopped touching the sensor shape<br/>
    ///	<b>Warning: this shape may have been destroyed</b>
    /// </summary>
    public readonly Shape VisitorShape;
}