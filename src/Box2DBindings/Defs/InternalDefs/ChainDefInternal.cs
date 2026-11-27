using System.Runtime.InteropServices;

namespace Box2D;

// ABI: Box2D v3.2.0, single precision.
[StructLayout(LayoutKind.Sequential)]
struct ChainDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe ChainDefInternal b2DefaultChainDef() => b2DefaultChainDefFunction.Pointer();

    private static class b2DefaultChainDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<ChainDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<ChainDefInternal>)NativeInterop.GetExport("b2DefaultChainDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultChainDef", ExactSpelling = true)]
    private static extern ChainDefInternal b2DefaultChainDef();
#endif

    internal nint UserData;
    internal Vec2* Points;
    internal int Count;
    internal Vec2 Ghost1;
    internal Vec2 Ghost2;
    internal SurfaceMaterial* Materials;
    internal int MaterialCount;
    internal Filter Filter;
    internal byte IsLoop;
    internal byte EnableSensorEvents;
    internal int InternalValue;

    public ChainDefInternal() { this = b2DefaultChainDef(); }
}
