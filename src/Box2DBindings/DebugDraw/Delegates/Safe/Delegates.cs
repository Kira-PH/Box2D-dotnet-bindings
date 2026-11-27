using System;

namespace Box2D.Delegates.Safe;

/// <summary>
/// Draw a circle at its world-space center.
/// </summary>
/// <remarks>
/// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
/// </remarks>
/// <param name="center">World-space center of the circle.</param>
/// <param name="radius">Shape radius, usually in meters.</param>
/// <param name="color">Drawing color.</param>
public delegate void DrawCircleDelegateSafe(Pos2 center, float radius, HexColor color);

/// <summary>
/// Draw a point at a world-space position.
/// </summary>
/// <remarks>
/// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
/// </remarks>
/// <param name="p">World-space endpoint or position at which to draw.</param>
/// <param name="size">Display size of the point.</param>
/// <param name="color">Drawing color.</param>
public delegate void DrawPointDelegateSafe(Pos2 p, float size, HexColor color);

/// <summary>
/// Draw a closed, counter-clockwise polygon in world coordinates.
/// </summary>
/// <remarks>
/// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
/// </remarks>
/// <param name="vertices">Counter-clockwise vertices; world-space for <see cref="DebugDrawSimpleBase.DrawPolygon"/>, local-space for <see cref="DebugDrawSimpleBase.DrawSolidPolygon"/>.</param>
/// <param name="color">Drawing color.</param>
public delegate void DrawPolygonDelegateSafe(ReadOnlySpan<Pos2> vertices, HexColor color);

/// <summary>
/// Draw a line segment between world-space endpoints.
/// </summary>
/// <remarks>
/// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
/// </remarks>
/// <param name="p1">World-space endpoint or position at which to draw.</param>
/// <param name="p2">World-space endpoint or position at which to draw.</param>
/// <param name="color">Drawing color.</param>
public delegate void DrawSegmentDelegateSafe(Pos2 p1, Pos2 p2, HexColor color);

/// <summary>
/// Draw a solid capsule between two world-space endpoint centers.
/// </summary>
/// <remarks>
/// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
/// </remarks>
/// <param name="p1">World-space endpoint or position at which to draw.</param>
/// <param name="p2">World-space endpoint or position at which to draw.</param>
/// <param name="radius">Shape radius, usually in meters.</param>
/// <param name="color">Drawing color.</param>
public delegate void DrawSolidCapsuleDelegateSafe(Pos2 p1, Pos2 p2, float radius, HexColor color);
    
    
/// <summary>
/// Draw a solid circle using its world transform.
/// </summary>
/// <remarks>
/// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
/// </remarks>
/// <param name="transform"><see cref="World"/> transform for the local geometry.</param>
/// <param name="radius">Shape radius, usually in meters.</param>
/// <param name="color">Drawing color.</param>
public delegate void DrawSolidCircleDelegateSafe(Transform transform, float radius, HexColor color);
    
    
/// <summary>
/// Draw a solid polygon using the supplied world transform and local vertices.
/// </summary>
/// <remarks>
/// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
/// </remarks>
/// <param name="transform"><see cref="World"/> transform for the local geometry.</param>
/// <param name="vertices">Counter-clockwise vertices; world-space for <see cref="DebugDrawSimpleBase.DrawPolygon"/>, local-space for <see cref="DebugDrawSimpleBase.DrawSolidPolygon"/>.</param>
/// <param name="radius">Shape radius, usually in meters.</param>
/// <param name="color">Drawing color.</param>
public delegate void DrawSolidPolygonDelegateSafe(Transform transform, ReadOnlySpan<Vec2> vertices, float radius, HexColor color);
    
/// <summary>
/// Draw a string at a world-space position.
/// </summary>
/// <remarks>
/// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
/// </remarks>
/// <param name="position">World-space endpoint or position at which to draw.</param>
/// <param name="text">String to draw; nint overloads point to a UTF-8 null-terminated string.</param>
/// <param name="color">Drawing color.</param>
public delegate void DrawStringDelegateSafe(Pos2 position, string? text, HexColor color);
    
    
/// <summary>
/// Draw a world transform using the implementation's chosen axis length.
/// </summary>
/// <remarks>
/// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
/// </remarks>
/// <param name="transform"><see cref="World"/> transform for the local geometry.</param>
public delegate void DrawTransformDelegateSafe(Transform transform);