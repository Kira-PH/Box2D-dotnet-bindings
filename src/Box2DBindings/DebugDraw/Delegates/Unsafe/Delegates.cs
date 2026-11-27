using System.Runtime.InteropServices;

namespace Box2D.Delegates.Unsafe;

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
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void DrawCircleDelegate(Pos2 center, float radius, HexColor color, nint context);
    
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
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void DrawPointDelegate(Pos2 p, float size, HexColor color, nint context);

/// <summary>
/// Draw a closed, counter-clockwise polygon in world coordinates.
/// </summary>
/// <remarks>
/// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
/// </remarks>
/// <param name="vertices">Counter-clockwise vertices; world-space for <see cref="DebugDrawUnsafeBase.DrawPolygon"/>, local-space for <see cref="DebugDrawUnsafeBase.DrawSolidPolygon"/>.</param>
/// <param name="vertexCount">Number of vertices in the supplied buffer.</param>
/// <param name="color">Drawing color.</param>
/// <param name="context">Application drawing context.</param>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void DrawPolygonDelegate(Pos2* vertices, int vertexCount, HexColor color, nint context);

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
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void DrawSegmentDelegate(Pos2 p1, Pos2 p2, HexColor color, nint context);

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
/// <param name="context">Application drawing context.</param>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void DrawSolidCapsuleDelegate(Pos2 p1, Pos2 p2, float radius, HexColor color, nint context);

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
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void DrawSolidCircleDelegate(Transform transform, float radius, HexColor color, nint context);

/// <summary>
/// Draw a solid polygon using the supplied world transform and local vertices.
/// </summary>
/// <remarks>
/// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
/// </remarks>
/// <param name="transform"><see cref="World"/> transform for the local geometry.</param>
/// <param name="vertices">Counter-clockwise vertices; world-space for <see cref="DebugDrawUnsafeBase.DrawPolygon"/>, local-space for <see cref="DebugDrawUnsafeBase.DrawSolidPolygon"/>.</param>
/// <param name="vertexCount">Number of vertices in the supplied buffer.</param>
/// <param name="radius">Shape radius, usually in meters.</param>
/// <param name="color">Drawing color.</param>
/// <param name="context">Application drawing context.</param>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void DrawSolidPolygonDelegate(Transform transform, Vec2* vertices, int vertexCount, float radius, HexColor color, nint context);
 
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
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void DrawStringDelegate(Pos2 p, nint s, HexColor color, nint context);

/// <summary>
/// Draw a world transform using the implementation's chosen axis length.
/// </summary>
/// <remarks>
/// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
/// </remarks>
/// <param name="transform"><see cref="World"/> transform for the local geometry.</param>
/// <param name="context">Application drawing context.</param>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void DrawTransformDelegate(Transform transform, nint context);