using System.Runtime.InteropServices;

namespace Box2D;

//! \internal
[StructLayout(LayoutKind.Sequential)]
struct FilterJointDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe FilterJointDefInternal b2DefaultNullJointDef() => b2DefaultNullJointDefFunction.Pointer();

    private static unsafe class b2DefaultNullJointDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<FilterJointDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<FilterJointDefInternal>)NativeInterop.GetExport("b2DefaultNullJointDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultNullJointDef", ExactSpelling = true)]
    private static extern FilterJointDefInternal b2DefaultNullJointDef();
#endif
    
    internal Body BodyA;
    
    internal Body BodyB;

    internal nint UserData;

    // ReSharper disable once PrivateFieldCanBeConvertedToLocalVariable
    private readonly int internalValue;

    private static unsafe FilterJointDefInternal Default => b2DefaultNullJointDef();
    
    public FilterJointDefInternal()
    {
        this = Default;
    }
}