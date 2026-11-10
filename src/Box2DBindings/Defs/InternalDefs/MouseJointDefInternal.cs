using System.Runtime.InteropServices;

namespace Box2D;

//! \internal
[StructLayout(LayoutKind.Sequential)]
struct MouseJointDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe MouseJointDefInternal b2DefaultMouseJointDef() => b2DefaultMouseJointDefFunction.Pointer();

    private static unsafe class b2DefaultMouseJointDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<MouseJointDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<MouseJointDefInternal>)NativeInterop.GetExport("b2DefaultMouseJointDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultMouseJointDef", ExactSpelling = true)]
    private static extern MouseJointDefInternal b2DefaultMouseJointDef();
#endif
    
    internal Body BodyA;
    
    internal Body BodyB;

    internal Vec2 Target;

    internal float Hertz;

    internal float DampingRatio;

    internal float MaxForce;

    internal byte CollideConnected;

    internal nint UserData;

    // ReSharper disable once PrivateFieldCanBeConvertedToLocalVariable
    private readonly int internalValue;
    
    private static unsafe MouseJointDefInternal Default => b2DefaultMouseJointDef();
    
    public MouseJointDefInternal()
    {
        this = Default;
    }
}