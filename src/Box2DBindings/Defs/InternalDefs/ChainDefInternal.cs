using System.Runtime.InteropServices;

namespace Box2D;

//! \internal
[StructLayout(LayoutKind.Sequential)]
unsafe struct ChainDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe ChainDefInternal b2DefaultChainDef() => b2DefaultChainDefFunction.Pointer();

    private static unsafe class b2DefaultChainDefFunction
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

    internal SurfaceMaterial* Materials;
	
    internal int MaterialCount;
    
    internal Filter Filter; // 20 bytes

    internal byte IsLoop;

    internal byte EnableSensorEvents;
    
    // ReSharper disable once PrivateFieldCanBeConvertedToLocalVariable
    private readonly int internalValue;
    
    private static ChainDefInternal Default => b2DefaultChainDef();
    
    public ChainDefInternal()
    {
        this = Default;
    }
}