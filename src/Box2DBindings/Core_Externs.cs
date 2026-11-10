using System.Runtime.InteropServices;

namespace Box2D;

partial class Core
{
    /// <summary>
    /// Get the current version of Box2D
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe Box2DVersion GetVersion() => b2GetVersionFunction.Pointer();

    private static unsafe class b2GetVersionFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Box2DVersion> Pointer =
            (delegate* unmanaged[Cdecl]<Box2DVersion>)NativeInterop.GetExport("b2GetVersion");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2GetVersion", ExactSpelling = true)]
    public static extern Box2DVersion GetVersion();
#endif

    /// <summary>
    /// Get the absolute number of system ticks. The value is platform specific.
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe ulong GetTicks() => b2GetTicksFunction.Pointer();

    private static unsafe class b2GetTicksFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ulong> Pointer =
            (delegate* unmanaged[Cdecl]<ulong>)NativeInterop.GetExport("b2GetTicks");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2GetTicks", ExactSpelling = true)]
    public static extern ulong GetTicks();
#endif

    /// <summary>
    /// Get the milliseconds passed from an initial tick value.
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe float GetMilliseconds(ulong ticks) => b2GetMillisecondsFunction.Pointer(ticks);

    private static unsafe class b2GetMillisecondsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ulong, float> Pointer =
            (delegate* unmanaged[Cdecl]<ulong, float>)NativeInterop.GetExport("b2GetMilliseconds");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2GetMilliseconds", ExactSpelling = true)]
    public static extern float GetMilliseconds(ulong ticks);
#endif

    /// <summary>
    /// Get the milliseconds passed from an initial tick value. Resets the passed in
    /// value to the current tick value.
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe float GetMillisecondsAndReset(ref ulong ticks) => b2GetMillisecondsAndResetFunction.Pointer(ref ticks);

    private static unsafe class b2GetMillisecondsAndResetFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ref ulong, float> Pointer =
            (delegate* unmanaged[Cdecl]<ref ulong, float>)NativeInterop.GetExport("b2GetMillisecondsAndReset");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2GetMillisecondsAndReset", ExactSpelling = true)]
    public static extern float GetMillisecondsAndReset(ref ulong ticks);
#endif

    /// <summary>
    /// Yield to be used in a busy loop.
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe void Yield() => b2YieldFunction.Pointer();

    private static unsafe class b2YieldFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<void> Pointer =
            (delegate* unmanaged[Cdecl]<void>)NativeInterop.GetExport("b2Yield");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Yield", ExactSpelling = true)]
    public static extern void Yield();
#endif

    /// <summary>
    /// Simple djb2 hash function for determinism testing
    /// </summary>
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Hash", ExactSpelling = true)]
    public static extern uint Hash(uint hash, byte[] data, int count);

    /// <summary>
    /// Compute the distance between two line segments, clamping at the end points if needed.
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe SegmentDistanceResult SegmentDistance(in Vec2 p1, in Vec2 q1, in Vec2 p2, in Vec2 q2) => b2SegmentDistanceFunction.Pointer(p1, q1, p2, q2);

    private static unsafe class b2SegmentDistanceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in Vec2, in Vec2, in Vec2, in Vec2, SegmentDistanceResult> Pointer =
            (delegate* unmanaged[Cdecl]<in Vec2, in Vec2, in Vec2, in Vec2, SegmentDistanceResult>)NativeInterop.GetExport("b2SegmentDistance");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2SegmentDistance", ExactSpelling = true)]
    public static extern SegmentDistanceResult SegmentDistance(in Vec2 p1, in Vec2 q1, in Vec2 p2, in Vec2 q2);
#endif

#if NET5_0_OR_GREATER
    private static unsafe DistanceOutput b2ShapeDistance(in DistanceInput input, ref SimplexCache cache, Simplex* simplexes, int simplexCapacity) => b2ShapeDistanceFunction.Pointer(input, ref cache, simplexes, simplexCapacity);

    private static unsafe class b2ShapeDistanceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in DistanceInput, ref SimplexCache, Simplex*, int, DistanceOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in DistanceInput, ref SimplexCache, Simplex*, int, DistanceOutput>)NativeInterop.GetExport("b2ShapeDistance");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ShapeDistance", ExactSpelling = true)]
    private static extern unsafe DistanceOutput b2ShapeDistance(in DistanceInput input, ref SimplexCache cache, Simplex* simplexes, int simplexCapacity);
#endif

    /// <summary>
    /// Perform a linear shape cast of shape B moving and shape A fixed. Determines the hit point, normal, and translation fraction.
    /// </summary>
    /// <remarks>
    /// Initially touching shapes are treated as a miss.
    /// </remarks>
#if NET5_0_OR_GREATER
    public static unsafe CastOutput ShapeCast(in ShapeCastPairInput input) => b2ShapeCastFunction.Pointer(input);

    private static unsafe class b2ShapeCastFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in ShapeCastPairInput, CastOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in ShapeCastPairInput, CastOutput>)NativeInterop.GetExport("b2ShapeCast");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2ShapeCast", ExactSpelling = true)]
    public static extern CastOutput ShapeCast(in ShapeCastPairInput input);
#endif

#if NET5_0_OR_GREATER
    private static unsafe ShapeProxy b2MakeProxy(Vec2* points, int count, float radius) => b2MakeProxyFunction.Pointer(points, count, radius);

    private static unsafe class b2MakeProxyFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Vec2*, int, float, ShapeProxy> Pointer =
            (delegate* unmanaged[Cdecl]<Vec2*, int, float, ShapeProxy>)NativeInterop.GetExport("b2MakeProxy");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MakeProxy", ExactSpelling = true)]
    private static extern unsafe ShapeProxy b2MakeProxy(Vec2* points, int count, float radius);
#endif

    /// <summary>
    /// Compute the upper bound on time before two shapes penetrate. Time is represented as
    /// a fraction between [0,tMax]. This uses a swept separating axis and may miss some intermediate,
    /// non-tunneling collisions. If you change the time interval, you should call this function
    /// again.
    /// </summary>
#if NET5_0_OR_GREATER
    public static unsafe TOIOutput TimeOfImpact(in TOIInput input) => b2TimeOfImpactFunction.Pointer(input);

    private static unsafe class b2TimeOfImpactFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<in TOIInput, TOIOutput> Pointer =
            (delegate* unmanaged[Cdecl]<in TOIInput, TOIOutput>)NativeInterop.GetExport("b2TimeOfImpact");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2TimeOfImpact", ExactSpelling = true)]
    public static extern TOIOutput TimeOfImpact(in TOIInput input);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2SetLengthUnitsPerMeter(float lengthUnitsPerMeter) => b2SetLengthUnitsPerMeterFunction.Pointer(lengthUnitsPerMeter);

    private static unsafe class b2SetLengthUnitsPerMeterFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<float, void> Pointer =
            (delegate* unmanaged[Cdecl]<float, void>)NativeInterop.GetExport("b2SetLengthUnitsPerMeter");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2SetLengthUnitsPerMeter", ExactSpelling = true)]
    private static extern void b2SetLengthUnitsPerMeter(float lengthUnitsPerMeter);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2GetLengthUnitsPerMeter() => b2GetLengthUnitsPerMeterFunction.Pointer();

    private static unsafe class b2GetLengthUnitsPerMeterFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<float> Pointer =
            (delegate* unmanaged[Cdecl]<float>)NativeInterop.GetExport("b2GetLengthUnitsPerMeter");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2GetLengthUnitsPerMeter", ExactSpelling = true)]
    private static extern float b2GetLengthUnitsPerMeter();
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2SetAssertFcn(nint assertFcn) => b2SetAssertFcnFunction.Pointer(assertFcn);

    private static unsafe class b2SetAssertFcnFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<nint, void> Pointer =
            (delegate* unmanaged[Cdecl]<nint, void>)NativeInterop.GetExport("b2SetAssertFcn");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2SetAssertFcn", ExactSpelling = true)]
    private static extern void b2SetAssertFcn(nint assertFcn);
#endif
}
