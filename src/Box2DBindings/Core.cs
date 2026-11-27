global using static Box2D.Core;
using JetBrains.Annotations;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[assembly:InternalsVisibleTo("UnitTests")]

namespace Box2D;

/// <summary>
/// <see cref="Core"/> Box2D functions that don't fit into other categories.
/// </summary>
[PublicAPI]
public static partial class Core
{
    internal const string libraryName = "box2d";

    /// <summary>
    /// Multiply and subtract two vectors.
    /// </summary>
    public static Vec2 MultiplySubtract(this Vec2 a, float s, Vec2 b)
    {
        return new(a.X - s * b.X, a.Y - s * b.Y);
    }
    
    /// <summary>
    /// Transform a point by a transform.
    /// </summary>
    /// <remarks>
    /// <para>The transform rotates the point about the origin.</para>
    /// </remarks>
    public static Vec2 TransformPoint(Transform t, in Vec2 p)
    {
        float x = ( t.Rotation.Cos * p.X - t.Rotation.Sin * p.Y ) + t.Position.X;
        float y = ( t.Rotation.Sin * p.X + t.Rotation.Cos * p.Y ) + t.Position.Y;

        return new(x, y);
    }

    /// <summary>
    /// Compute the closest points between two finite line segments, clamping at their endpoints.
    /// </summary>
    /// <param name="segmentA">Endpoints of segment A in a common coordinate frame.</param>
    /// <param name="segmentB">Endpoints of segment B in the same frame.</param>
    /// <returns>The closest points, their segment fractions, and their squared distance.</returns>
    public static SegmentDistanceResult SegmentDistance(in Segment segmentA, in Segment segmentB) =>
        SegmentDistance(segmentA.Point1, segmentA.Point2, segmentB.Point1, segmentB.Point2);
    
    /// <summary>
    /// Compute the closest points and separation of two shapes using GJK.
    /// </summary>
    /// <remarks>
    /// <para>The cache is input/output. Set its <see cref="SimplexCache.Count"/> to zero before the first call; reuse it only for the same shape pair.</para>
    /// <para>The simplexes span is an optional diagnostic output buffer filled by native code despite its read-only managed type. Pass <see cref="ReadOnlySpan{Simplex}.Empty"/> to disable diagnostic output.</para>
    /// <para>This compatibility overload accepts two world transforms and converts the output points and normal to world coordinates. Prefer <see cref="ComputeShapeDistance(in ShapeDistanceInput, ref SimplexCache, ReadOnlySpan{Simplex})"/> with an explicit relative transform.</para>
    /// </remarks>
    /// <param name="input">Shape proxies, transforms, and whether proxy radii should be included in the distance.</param>
    /// <param name="cache">Warm-start cache initialized to zero on the first call.</param>
    /// <param name="simplexes">Optional diagnostic output storage; the span length is the native simplex capacity.</param>
    /// <returns>Closest points, separating normal, nonnegative distance, iteration count, and number of diagnostic simplexes written.</returns>
    [Obsolete("Use ComputeShapeDistance with ShapeDistanceInput and a relative transform; its points are in frame A.", false)]
    public static DistanceOutput ShapeDistance(in DistanceInput input, ref SimplexCache cache, ReadOnlySpan<Simplex> simplexes)
    {
        ShapeDistanceInput local = new() { ProxyA = input.ProxyA, ProxyB = input.ProxyB, Transform = RelativeTransform(input.TransformA, input.TransformB), UseRadii = input.UseRadii };
        var output = ComputeShapeDistance(local, ref cache, simplexes);
        return new DistanceOutput(output, input.TransformA);
    }

    /// <summary>
    /// Compute the closest points and separation of two shapes using GJK.
    /// </summary>
    /// <remarks>
    /// <para>The cache is input/output. Set its <see cref="SimplexCache.Count"/> to zero before the first call; reuse it only for the same shape pair.</para>
    /// <para>The simplexes span is an optional diagnostic output buffer filled by native code despite its read-only managed type. Pass <see cref="ReadOnlySpan{Simplex}.Empty"/> to disable diagnostic output.</para>
    /// <para><see cref="ShapeDistanceInput.Transform"/> is the pose of B in frame A. Returned points and normal are expressed in frame A; transform them by A's world pose when world coordinates are needed.</para>
    /// </remarks>
    /// <param name="input">Shape proxies, transforms, and whether proxy radii should be included in the distance.</param>
    /// <param name="cache">Warm-start cache initialized to zero on the first call.</param>
    /// <param name="simplexes">Optional diagnostic output storage; the span length is the native simplex capacity.</param>
    /// <returns>Closest points, separating normal, nonnegative distance, iteration count, and number of diagnostic simplexes written.</returns>
    public static unsafe DistanceOutput ComputeShapeDistance(in ShapeDistanceInput input, ref SimplexCache cache, ReadOnlySpan<Simplex> simplexes)
    {
        fixed (Simplex* ptr = simplexes) return b2ComputeShapeDistance(input, ref cache, ptr, simplexes.Length);
    }

    /// <summary>
    /// Compute the closest points between two finite line segments, clamping at their endpoints.
    /// </summary>
    /// <param name="p1">First endpoint of segment 1.</param>
    /// <param name="q1">Second endpoint of segment 1.</param>
    /// <param name="p2">First endpoint of segment 2.</param>
    /// <param name="q2">Second endpoint of segment 2.</param>
    /// <returns>The closest points, their segment fractions, and their squared distance.</returns>
    public static SegmentDistanceResult ComputeSegmentDistance(Vec2 p1, Vec2 q1, Vec2 p2, Vec2 q2) => b2ComputeSegmentDistance(p1, q1, p2, q2);

    /// <summary>
    /// Compute the closest points between two finite line segments, clamping at their endpoints.
    /// </summary>
    /// <param name="p1">First endpoint of segment 1.</param>
    /// <param name="q1">Second endpoint of segment 1.</param>
    /// <param name="p2">First endpoint of segment 2.</param>
    /// <param name="q2">Second endpoint of segment 2.</param>
    /// <returns>The closest points, their segment fractions, and their squared distance.</returns>
    [Obsolete("Use ComputeSegmentDistance instead.", false)]
    public static SegmentDistanceResult SegmentDistance(in Vec2 p1, in Vec2 q1, in Vec2 p2, in Vec2 q2) => ComputeSegmentDistance(p1, q1, p2, q2);

    /// <summary>
    /// Linearly cast moving shape B against fixed shape A to find the hit point, normal, and translation
    /// fraction.
    /// </summary>
    /// <remarks>
    /// <para>Initially touching shapes return a zero fraction.</para>
    /// <para>The query runs entirely in frame A: <see cref="RelativeShapeCastInput.Transform"/> is B's pose in A, <see cref="RelativeShapeCastInput.TranslationB"/> is in A, and the returned point and normal are in A.</para>
    /// </remarks>
    /// <param name="input">Shape proxies, relative pose or world transforms, translation, maximum fraction, and encroachment option.</param>
    /// <returns>Hit state, point, normal, translation fraction, and iteration count.</returns>
    public static CastOutput CastShape(in RelativeShapeCastInput input) => b2CastShape(input);

    /// <summary>
    /// Linearly cast moving shape B against fixed shape A to find the hit point, normal, and translation
    /// fraction.
    /// </summary>
    /// <remarks>
    /// <para>Initially touching shapes return a zero fraction.</para>
    /// <para>This compatibility overload accepts two world transforms and converts the hit point and normal back to world coordinates. Prefer <see cref="CastShape(in RelativeShapeCastInput)"/> with <see cref="RelativeShapeCastInput"/>.</para>
    /// </remarks>
    /// <param name="input">Shape proxies, relative pose or world transforms, translation, maximum fraction, and encroachment option.</param>
    /// <returns>Hit state, point, normal, translation fraction, and iteration count.</returns>
    [Obsolete("Use CastShape with RelativeShapeCastInput; its result is in frame A.", false)]
    public static CastOutput ShapeCast(in ShapeCastPairInput input)
    {
        RelativeShapeCastInput local = new() { ProxyA = input.ProxyA, ProxyB = input.ProxyB, Transform = RelativeTransform(input.TransformA, input.TransformB), TranslationB = InverseRotate(input.TransformA.Rotation, input.TranslationB), MaxFraction = input.MaxFraction, CanEncroach = input.CanEncroach };
        return new CastOutput(CastShape(local), input.TransformA);
    }

    /// <summary>
    /// Make a proxy for use in GJK and related functions.
    /// </summary>
    public static unsafe ShapeProxy MakeProxy(ReadOnlySpan<Vec2> vertices, float radius)
    {
        fixed (Vec2* p = vertices)
            return b2MakeProxy(p, vertices.Length, radius);
    }
    
    /// <summary>
    /// Make a proxy for use in GJK and related functions.
    /// </summary>
    public static ShapeProxy MakeProxy(Vec2[] vertices, float radius)
        => MakeProxy(vertices.AsSpan(), radius);
    
    /// <summary>
    /// Make a proxy for use in GJK and related functions.
    /// </summary>
    public static unsafe ShapeProxy MakeProxy(Vec2 vertex)
    {
        Vec2* vertices = &vertex;
        return b2MakeProxy(vertices, 1, 0.0f);
    }

    /// <summary>
    /// Make a proxy for use in GJK and related functions.
    /// </summary>
    public static ShapeProxy MakeProxy(Shape shape, float radius)
        => MakeProxy(shape.LocalVertices, radius);
    
    /// <summary>
    /// Make a proxy for use in GJK and related functions.
    /// </summary>
    public static unsafe ShapeProxy MakeProxy(Segment segment)
    {
        Vec2* vertices = &segment.Point1;
        return b2MakeProxy(vertices, 2, 0.0f);
    }
    
    /// <summary>
    /// Make a proxy for use in GJK and related functions.
    /// </summary>
    public static unsafe ShapeProxy MakeProxy(Circle circle)
    {
        Vec2* vertices = &circle.Center;
        return b2MakeProxy(vertices, 1, circle.Radius);
    }
    
    /// <summary>
    /// Make a proxy for use in GJK and related functions.
    /// </summary>
    public static ShapeProxy MakeProxy(Polygon polygon, float radius)
    {
        var readOnlySpan = polygon.Vertices;
        return MakeProxy(readOnlySpan, radius);
    }
    
    /// <summary>
    /// Make a proxy for use in GJK and related functions.
    /// </summary>
    public static unsafe ShapeProxy MakeProxy(Capsule capsule, float radius)
    {
        return b2MakeProxy(&capsule.Center1,2, radius);
    }
    
    /// <summary>
    /// Make a proxy for use in GJK and related functions.
    /// </summary>
    public static unsafe ShapeProxy MakeProxy(ChainSegment segment, float radius)
    {
        return b2MakeProxy(&segment.Segment.Point1, 2, radius);
    }

    /// <summary>
    /// Get the current length units per meter.
    /// </summary>
    /// <remarks>
    /// <para>Box2D bases all length units on meters, but you may need different units for your game. You can set this value to use different units. This should be done at application startup and only modified once. Default value is 1. For example, if your game uses pixels for units you can use pixels for all length values sent to Box2D. There should be no extra cost. However, Box2D has some internal tolerances and thresholds that have been tuned for meters. By calling this function, Box2D is able to adjust those tolerances and thresholds to improve accuracy. A good rule of thumb is to pass the height of your player character to this function. So if your player character is 32 pixels high, then pass 32 to this function. Then you may confidently use pixels for all the length values sent to Box2D. All length values returned from Box2D will also be pixels because Box2D does not do any scaling internally. However, you are now on the hook for coming up with good values for gravity, density, and forces.</para>
    /// <para>Warning: This must be modified before any calls to Box2D</para>
    /// </remarks>
    public static float LengthUnitsPerMeter
    {
        get => b2GetLengthUnitsPerMeter();
        set => b2SetLengthUnitsPerMeter(value);
    }

    /// <summary>
    /// Assert function.
    /// </summary>
    /// <remarks>
    /// <para>This is called when an assertion fails.</para>
    /// </remarks>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int AssertFunction(string condition, string fileName, int lineNumber);
    
    internal static object? GetObjectAtPointer(nint ptr)
    {
        if (ptr == 0) return null;
        GCHandle handle = GCHandle.FromIntPtr(ptr);
        if (!handle.IsAllocated) return null;
        object? userData = handle.Target;
        return userData;
    }

    internal static void SetObjectAtPointer(ref nint ptr, object? value)
    {
        FreeHandle(ref ptr);
        if (value == null) return;
        GCHandle newHandle = GCHandle.Alloc(value);
        ptr = GCHandle.ToIntPtr(newHandle);
    }

    internal static void FreeHandle(ref nint ptr)
    {
        if (ptr != 0)
        {
            var hnd = GCHandle.FromIntPtr(ptr);
            if (hnd.IsAllocated)
                hnd.Free();
            ptr = 0;
        }
    }

    
    internal static object? GetObjectAtPointer<T>(Func<T, nint> getFunc, T param) where T : unmanaged
    {
        return GetObjectAtPointer(getFunc(param));
    }

    internal static void SetObjectAtPointer<T>(Func<T, nint> getFunc, Action<T, nint> setFunc, T param, object? value) where T : unmanaged
    {
        // dealloc previous user data
        nint userDataPtr = getFunc(param);
        GCHandle handle;
        if (userDataPtr != 0)
        {
            handle = GCHandle.FromIntPtr(userDataPtr);
            if (handle.IsAllocated) handle.Free();
        }
        if (value == null)
        {
            setFunc(param, 0);
            return;
        }
        handle = GCHandle.Alloc(value);
        userDataPtr = GCHandle.ToIntPtr(handle);
        setFunc(param, userDataPtr);
    }

    
    private static GCHandle assertFunctionHandle;
        
    /// <summary>
    /// Override the default assert function
    /// </summary>
    /// <param name="assertFcn">Pointer to the assert function</param>
    public static void SetAssertFunction(AssertFunction assertFcn)
    {
        if (assertFunctionHandle is { IsAllocated: true }) // free
        {
            assertFunctionHandle.Free();
            assertFunctionHandle = default;
        }
            
        assertFunctionHandle = GCHandle.Alloc(assertFcn);
        var ptr = Marshal.GetFunctionPointerForDelegate(assertFcn);
        b2SetAssertCallback(ptr);
    }
    
    internal static int Assert(string condition, string fileName, int lineNumber)
    {
        Console.Error.WriteLine($"Box2D Assertion failed: {condition} in {fileName} at line {lineNumber}");
        return 0;
    }
    private static LogCallback? logRoot;
    /// <summary>
    /// Override the default log function
    /// </summary>
    /// <param name="callback">Callback invoked for each query result.</param>
    public static void SetLogCallback(LogCallback callback) { logRoot = callback; b2SetLogCallback(callback); }
}

 