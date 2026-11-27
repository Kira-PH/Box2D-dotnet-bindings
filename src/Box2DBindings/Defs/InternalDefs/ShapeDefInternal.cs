using System.Runtime.InteropServices;

namespace Box2D;

// ABI: Box2D v3.2.0, single precision.
[StructLayout(LayoutKind.Sequential)]
struct ShapeDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe ShapeDefInternal b2DefaultShapeDef() => b2DefaultShapeDefFunction.Pointer();

    private static class b2DefaultShapeDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ShapeDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<ShapeDefInternal>)NativeInterop.GetExport("b2DefaultShapeDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultShapeDef", ExactSpelling = true)]
    private static extern ShapeDefInternal b2DefaultShapeDef();
#endif

    internal nint UserData;
    internal SurfaceMaterial Material;
    internal float Density;
    internal Filter Filter;
    internal byte EnableCustomFiltering;
    internal byte IsSensor;
    internal byte EnableSensorEvents;
    internal byte EnableContactEvents;
    internal byte EnableHitEvents;
    internal byte EnablePreSolveEvents;
    internal byte InvokeContactCreation;
    internal byte UpdateBodyMass;
    internal int InternalValue;

    public ShapeDefInternal() { this = b2DefaultShapeDef(); }
}
