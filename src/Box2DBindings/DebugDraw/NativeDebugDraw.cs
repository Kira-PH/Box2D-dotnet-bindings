using Box2D.Delegates.Unsafe;
using System.Runtime.InteropServices;

namespace Box2D;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate void DrawPolygon32(Transform transform, Vec2* points, int count, HexColor color, nint context);
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate void DrawSolidCircle32(Transform transform, Vec2 center, float radius, HexColor color, nint context);
/// <summary>
/// Draw an axis-aligned world bounding box.
/// </summary>
/// <remarks>
/// <para>Native vertex/string pointers and spans are valid only during the callback and must not be retained.</para>
/// </remarks>
/// <param name="bounds">World-space axis-aligned bounding box.</param>
/// <param name="color">Drawing color.</param>
/// <param name="context">Application drawing context.</param>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void DrawBoundsCallback(AABB bounds, HexColor color, nint context);

[StructLayout(LayoutKind.Sequential)]
internal struct NativeDebugDraw
{
    internal DrawPolygon32 DrawPolygon;
    internal DrawSolidPolygonDelegate DrawSolidPolygon;
    internal DrawCircleDelegate DrawCircle;
    internal DrawSolidCircle32 DrawSolidCircle;
    internal DrawSolidCapsuleDelegate DrawSolidCapsule;
    internal DrawSegmentDelegate DrawLine;
    internal DrawTransformDelegate DrawTransform;
    internal DrawPointDelegate DrawPoint;
    internal DrawStringDelegate DrawString;
    internal DrawBoundsCallback DrawBounds;
    internal AABB DrawingBounds;
    internal float ForceScale, JointScale;
    internal byte DrawContacts, DrawAnchorA, DrawShapes, DrawChainNormals, DrawJoints, DrawJointExtras, DrawShapeBounds, DrawMass, DrawBodyNames, DrawGraphColors, DrawContactFeatures, DrawContactNormals, DrawContactForces, DrawFrictionForces, DrawIslands;
    internal nint Context;

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultDebugDraw", ExactSpelling = true)]
    private static extern NativeDebugDraw b2DefaultDebugDraw();
    /// <summary>
    /// Use this to initialize your drawing interface.
    /// </summary>
    /// <remarks>
    /// <para>This allows you to implement a subset of the drawing functions.</para>
    /// </remarks>
    public NativeDebugDraw() { NativeCompatibility.Ensure(); this = b2DefaultDebugDraw(); }
}

public abstract partial class DebugDraw
{
    private NativeDebugDraw native = new();
    private bool nativeInitialized;
    /// <summary>
    /// Scale applied when drawing contact forces.
    /// </summary>
    /// <remarks>
    /// <para>Defaults to one. Normal and friction force visualization are enabled independently. This uses native force drawing, not the legacy impulse-arrow scaling.</para>
    /// </remarks>
    public float ForceScale { get; set; } = 1;
    /// <summary>
    /// Global scale for native joint drawing.
    /// </summary>
    /// <remarks>
    /// <para>Defaults to one and is copied into the native draw configuration when <see cref="World.Draw(DebugDraw)"/> is called.</para>
    /// </remarks>
    public float JointScale { get; set; } = 1;
    /// <summary>
    /// Option to draw contact normal forces
    /// </summary>
    /// <remarks>
    /// <para>These settings are copied into the native debug-draw configuration when <see cref="World.Draw(DebugDraw)"/> is called.</para>
    /// </remarks>
    public bool DrawContactForces { get; set; }
    /// <summary>
    /// Option to draw contact friction forces
    /// </summary>
    /// <remarks>
    /// <para>These settings are copied into the native debug-draw configuration when <see cref="World.Draw(DebugDraw)"/> is called.</para>
    /// </remarks>
    public bool DrawFrictionForces { get; set; }
    /// <summary>
    /// Draw anchor A for contact points (instead of anchorB)
    /// </summary>
    /// <remarks>
    /// <para>These settings are copied into the native debug-draw configuration when <see cref="World.Draw(DebugDraw)"/> is called.</para>
    /// </remarks>
    public bool DrawAnchorA { get; set; }
    /// <summary>
    /// Option to draw chain shape normals
    /// </summary>
    /// <remarks>
    /// <para>These settings are copied into the native debug-draw configuration when <see cref="World.Draw(DebugDraw)"/> is called.</para>
    /// </remarks>
    public bool DrawChainNormals { get; set; }
    /// <summary>
    /// Optional callback for drawing world-space axis-aligned bounds.
    /// </summary>
    /// <remarks>
    /// <para>If unset, the compatibility adapter draws the four edges using the segment callback.</para>
    /// </remarks>
    public DrawBoundsCallback? DrawBoundsFunction { get; set; }

    internal unsafe NativeDebugDraw BuildNative(float timeStep)
    {
        ref var legacy = ref Internal; // Initializes abstract implementations' callbacks.
        if (!nativeInitialized)
        {
            native.DrawPolygon = AdaptPolygon;
            native.DrawSolidCircle = AdaptSolidCircle;
            native.DrawBounds = AdaptBounds;
            nativeInitialized = true;
        }
        if (legacy.DrawSolidPolygon != null) native.DrawSolidPolygon = legacy.DrawSolidPolygon;
        if (legacy.DrawCircle != null) native.DrawCircle = legacy.DrawCircle;
        if (legacy.DrawSolidCapsule != null) native.DrawSolidCapsule = legacy.DrawSolidCapsule;
        if (legacy.DrawSegment != null) native.DrawLine = legacy.DrawSegment;
        if (legacy.DrawTransform != null) native.DrawTransform = legacy.DrawTransform;
        if (legacy.DrawPoint != null) native.DrawPoint = legacy.DrawPoint;
        if (legacy.DrawString != null) native.DrawString = legacy.DrawString;
        native.Context = legacy.context;
        native.DrawingBounds = legacy.UseDrawingBounds != 0 ? legacy.DrawingBounds : new AABB(new Vec2(-float.MaxValue), new Vec2(float.MaxValue));
        native.ForceScale = ForceScale;
        native.JointScale = JointScale;
        native.DrawContacts = legacy.DrawContacts;
        native.DrawAnchorA = DrawAnchorA ? (byte)1 : (byte)0;
        native.DrawShapes = legacy.DrawShapes;
        native.DrawChainNormals = DrawChainNormals ? (byte)1 : (byte)0;
        native.DrawJoints = legacy.DrawJoints;
        native.DrawJointExtras = legacy.DrawJointExtras;
        native.DrawShapeBounds = legacy.DrawBounds;
        native.DrawMass = legacy.DrawMass;
        native.DrawBodyNames = legacy.DrawBodyNames;
        native.DrawGraphColors = legacy.DrawGraphColors;
        native.DrawContactFeatures = legacy.DrawContactFeatures;
        native.DrawContactNormals = legacy.DrawContactNormals;
        native.DrawContactForces = DrawContactForces ? (byte)1 : (byte)0;
        native.DrawFrictionForces = DrawFrictionForces ? (byte)1 : (byte)0;
        native.DrawIslands = legacy.DrawIslands;
        return native;
    }

    private unsafe void AdaptPolygon(Transform transform, Vec2* points, int count, HexColor color, nint context)
    {
        if (@internal.DrawPolygon == null) return;
        Pos2* world = stackalloc Pos2[count];
        for (int i = 0; i < count; i++) world[i] = TransformPoint(transform, points[i]);
        @internal.DrawPolygon(world, count, color, context);
    }

    private void AdaptSolidCircle(Transform transform, Vec2 center, float radius, HexColor color, nint context)
    {
        transform.Position = TransformPoint(transform, center);
        @internal.DrawSolidCircle?.Invoke(transform, radius, color, context);
    }

    private void AdaptBounds(AABB bounds, HexColor color, nint context)
    {
        if (DrawBoundsFunction != null) { DrawBoundsFunction(bounds, color, context); return; }
        var segment = @internal.DrawSegment;
        if (segment == null) return;
        Vec2 a = bounds.LowerBound, b = new(bounds.UpperBound.X, bounds.LowerBound.Y), c = bounds.UpperBound, d = new(bounds.LowerBound.X, bounds.UpperBound.Y);
        segment(a, b, color, context); segment(b, c, color, context); segment(c, d, color, context); segment(d, a, color, context);
    }
}
