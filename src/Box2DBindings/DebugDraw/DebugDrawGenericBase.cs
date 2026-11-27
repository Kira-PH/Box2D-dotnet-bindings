using JetBrains.Annotations;
using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Base class for <see cref="DebugDrawGeneric{TContext}"/> implementations - i.e. those that receive a managed type context.
/// </summary>
[PublicAPI]
public abstract class DebugDrawGenericBase<TContext> : DebugDraw where TContext : class
{
    private TContext context;

    private bool initialized;
    
    /// <summary>
    /// Constructor for <see cref="DebugDrawGenericBase{TContext}"/>.
    /// </summary>
    /// <param name="context">The context object to be passed to the callback functions.</param>
    protected DebugDrawGenericBase(TContext context)
    {
        this.context = context;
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
    
    //! \internal
    internal override unsafe ref DebugDrawInternal Internal
    {
        get
        {
            if (!initialized)
            {
                initialized = true;
                @internal.DrawPolygon = (vertexPtr, vertexCount, color, _) =>
                {
                    var vertices = new ReadOnlySpan<Pos2>(vertexPtr, vertexCount);
                    DrawPolygon(vertices, color, context);
                };
                @internal.DrawSolidPolygon = (transform, vertexPtr, vertexCount, radius, color, _) =>
                {
                    var vertices = new ReadOnlySpan<Vec2>(vertexPtr, vertexCount);
                    DrawSolidPolygon(transform, vertices, radius, color, context);
                };
                @internal.DrawCircle = (center, radius, color, _) => DrawCircle(center, radius, color, context);
                @internal.DrawSolidCircle = (transform, radius, color, _) => DrawSolidCircle(transform, radius, color, context);
                @internal.DrawSolidCapsule = (center1, center2, radius, color, _) => DrawSolidCapsule(center1, center2, radius, color, context);
                @internal.DrawSegment = (p1, p2, color, _) => DrawSegment(p1, p2, color, context);
                @internal.DrawTransform = (transform, _) => DrawTransform(transform, context);
                @internal.DrawPoint = (p, size, color, _) => DrawPoint(p, size, color, context);
                @internal.DrawString = (p, s, color, _) =>
                {
                    string? str = Marshal.PtrToStringUTF8(s);
                    DrawString(p, str, color, context);
                };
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
    /// <param name="color">Drawing color.</param>
    /// <param name="context">Application drawing context.</param>
    protected abstract void DrawPolygon(ReadOnlySpan<Pos2> vertices, HexColor color, TContext context);
    
    /// <summary>
    /// Draw a solid polygon using the supplied world transform and local vertices.
    /// </summary>
    /// <remarks>
    /// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
    /// </remarks>
    /// <param name="transform"><see cref="World"/> transform for the local geometry.</param>
    /// <param name="vertices">Counter-clockwise vertices; world-space for <see cref="DrawPolygon"/>, local-space for <see cref="DrawSolidPolygon"/>.</param>
    /// <param name="radius">Shape radius, usually in meters.</param>
    /// <param name="color">Drawing color.</param>
    /// <param name="context">Application drawing context.</param>
    protected abstract void DrawSolidPolygon(Transform transform, ReadOnlySpan<Vec2> vertices, float radius, HexColor color, TContext context);
    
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
    protected abstract void DrawCircle(Pos2 center, float radius, HexColor color, TContext context);
    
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
    protected abstract void DrawSolidCircle(Transform transform, float radius, HexColor color, TContext context);
    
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
    protected abstract void DrawSolidCapsule(Pos2 center1, Pos2 center2, float radius, HexColor color, TContext context);
    
    /// <summary>
    /// Draw a line segment between world-space endpoints.
    /// </summary>
    /// <remarks>
    /// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
    /// </remarks>
    /// <param name="p1">World-space endpoint or position at which to draw.</param>
    /// <param name="p2">World-space endpoint or position at which to draw.</param>
    /// <param name="color">Drawing color.</param>
    /// <param name="context">Application drawing context.</param>
    protected abstract void DrawSegment(Pos2 p1, Pos2 p2, HexColor color, TContext context);
    
    /// <summary>
    /// Draw a world transform using the implementation's chosen axis length.
    /// </summary>
    /// <remarks>
    /// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
    /// </remarks>
    /// <param name="transform"><see cref="World"/> transform for the local geometry.</param>
    /// <param name="context">Application drawing context.</param>
    protected abstract void DrawTransform(Transform transform, TContext context);
    
    /// <summary>
    /// Draw a point at a world-space position.
    /// </summary>
    /// <remarks>
    /// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
    /// </remarks>
    /// <param name="p">World-space endpoint or position at which to draw.</param>
    /// <param name="size">Display size of the point.</param>
    /// <param name="color">Drawing color.</param>
    /// <param name="context">Application drawing context.</param>
    protected abstract void DrawPoint(Pos2 p, float size, HexColor color, TContext context);
    
    /// <summary>
    /// Draw a string at a world-space position.
    /// </summary>
    /// <remarks>
    /// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
    /// </remarks>
    /// <param name="p">World-space endpoint or position at which to draw.</param>
    /// <param name="s">String to draw. Native pointer overloads use a UTF-8 null-terminated string.</param>
    /// <param name="color">Drawing color.</param>
    /// <param name="context">Application drawing context.</param>
    protected abstract void DrawString(Pos2 p, string? s, HexColor color, TContext context);
}