using JetBrains.Annotations;

namespace Box2D;

/// <summary>
/// Base class for unsafe debug draw implementations - i.e. those that use pointers.
/// </summary>
[PublicAPI]
public abstract class DebugDrawUnsafeBase : DebugDraw
{
    private bool initialized;

    /// <summary>
    /// Constructor for <see cref="DebugDrawUnsafeBase"/>.
    /// </summary>
    protected DebugDrawUnsafeBase()
    { 
        DrawBodyNames = true;
        DrawBounds = true;
        DrawShapes = true;
        DrawJoints = true;
        DrawContactFeatures = true;
        DrawContactImpulses = true;
        DrawContactNormals = true;
        DrawContacts = true;
        DrawGraphColors = true;
        DrawFrictionImpulses = true;
        DrawIslands = true;
        DrawJointExtras = true;
        DrawMass = true;
    }

    internal override unsafe ref DebugDrawInternal Internal
    {
        get
        {
            if (!initialized)
            {
                initialized = true;

                @internal.DrawPolygon = DrawPolygon;
                @internal.DrawSolidPolygon = DrawSolidPolygon;

                @internal.DrawCircle = DrawCircle;
                @internal.DrawSolidCircle = DrawSolidCircle;
                @internal.DrawSolidCapsule = DrawSolidCapsule;
                @internal.DrawSegment = DrawSegment;
                @internal.DrawTransform = DrawTransform;
                @internal.DrawPoint = DrawPoint;
                @internal.DrawString = DrawString;

            }
            return ref @internal;
        }
    }

    /// <summary>
    /// Draw a closed, counter-clockwise polygon in world coordinates.
    /// </summary>
    /// <remarks>
    /// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
    /// </remarks>
    /// <param name="vertices">Counter-clockwise vertices; world-space for <see cref="DrawPolygon"/>, local-space for <see cref="DrawSolidPolygon"/>.</param>
    /// <param name="vertexCount">Number of vertices in the supplied buffer.</param>
    /// <param name="color">Drawing color.</param>
    /// <param name="context">Application drawing context.</param>
    protected abstract void DrawPolygon(Pos2* vertices, int vertexCount, HexColor color, nint context);
    /// <summary>
    /// Draw a solid polygon using the supplied world transform and local vertices.
    /// </summary>
    /// <remarks>
    /// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
    /// </remarks>
    /// <param name="transform"><see cref="World"/> transform for the local geometry.</param>
    /// <param name="vertices">Counter-clockwise vertices; world-space for <see cref="DrawPolygon"/>, local-space for <see cref="DrawSolidPolygon"/>.</param>
    /// <param name="vertexCount">Number of vertices in the supplied buffer.</param>
    /// <param name="radius">Shape radius, usually in meters.</param>
    /// <param name="color">Drawing color.</param>
    /// <param name="context">Application drawing context.</param>
    protected abstract void DrawSolidPolygon(Transform transform, Vec2* vertices, int vertexCount, float radius, HexColor color, nint context);
    /// <summary>
    /// Draw a circle at its world-space center.
    /// </summary>
    /// <remarks>
    /// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
    /// </remarks>
    /// <param name="center">World-space center of the circle.</param>
    /// <param name="radius">Shape radius, usually in meters.</param>
    /// <param name="color">Drawing color.</param>
    /// <param name="context">Application drawing context.</param>
    protected abstract void DrawCircle(Pos2 center, float radius, HexColor color, nint context);
    /// <summary>
    /// Draw a solid circle using its world transform.
    /// </summary>
    /// <remarks>
    /// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
    /// </remarks>
    /// <param name="transform"><see cref="World"/> transform for the local geometry.</param>
    /// <param name="radius">Shape radius, usually in meters.</param>
    /// <param name="color">Drawing color.</param>
    /// <param name="context">Application drawing context.</param>
    protected abstract void DrawSolidCircle(Transform transform, float radius, HexColor color, nint context);
    /// <summary>
    /// Draw a solid capsule between two world-space endpoint centers.
    /// </summary>
    /// <remarks>
    /// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
    /// </remarks>
    /// <param name="center1">World-space endpoint or position at which to draw.</param>
    /// <param name="center2">World-space endpoint or position at which to draw.</param>
    /// <param name="radius">Shape radius, usually in meters.</param>
    /// <param name="color">Drawing color.</param>
    /// <param name="context">Application drawing context.</param>
    protected abstract void DrawSolidCapsule(Pos2 center1, Pos2 center2, float radius, HexColor color, nint context);
    /// <summary>
    /// Draw a line segment between world-space endpoints.
    /// </summary>
    /// <remarks>
    /// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
    /// </remarks>
    /// <param name="point1">World-space endpoint or position at which to draw.</param>
    /// <param name="point2">World-space endpoint or position at which to draw.</param>
    /// <param name="color">Drawing color.</param>
    /// <param name="context">Application drawing context.</param>
    protected abstract void DrawSegment(Pos2 point1, Pos2 point2, HexColor color, nint context);
    /// <summary>
    /// Draw a world transform using the implementation's chosen axis length.
    /// </summary>
    /// <remarks>
    /// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
    /// </remarks>
    /// <param name="transform"><see cref="World"/> transform for the local geometry.</param>
    /// <param name="context">Application drawing context.</param>
    protected abstract void DrawTransform(Transform transform, nint context);
    /// <summary>
    /// Draw a point at a world-space position.
    /// </summary>
    /// <remarks>
    /// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
    /// </remarks>
    /// <param name="ppsition">World-space endpoint or position at which to draw.</param>
    /// <param name="size">Display size of the point.</param>
    /// <param name="color">Drawing color.</param>
    /// <param name="context">Application drawing context.</param>
    protected abstract void DrawPoint(Pos2 ppsition, float size, HexColor color, nint context);
    /// <summary>
    /// Draw a string at a world-space position.
    /// </summary>
    /// <remarks>
    /// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
    /// </remarks>
    /// <param name="position">World-space endpoint or position at which to draw.</param>
    /// <param name="text">String to draw; nint overloads point to a UTF-8 null-terminated string.</param>
    /// <param name="color">Drawing color.</param>
    /// <param name="context">Application drawing context.</param>
    protected abstract void DrawString(Pos2 position, nint text, HexColor color, nint context);
}