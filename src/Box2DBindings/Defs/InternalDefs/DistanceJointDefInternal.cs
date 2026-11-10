using System.Runtime.InteropServices;

namespace Box2D;

//! \internal
[StructLayout(LayoutKind.Sequential)]
struct DistanceJointDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe DistanceJointDefInternal b2DefaultDistanceJointDef() => b2DefaultDistanceJointDefFunction.Pointer();

    private static unsafe class b2DefaultDistanceJointDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<DistanceJointDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<DistanceJointDefInternal>)NativeInterop.GetExport("b2DefaultDistanceJointDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultDistanceJointDef", ExactSpelling = true)]
    private static extern DistanceJointDefInternal b2DefaultDistanceJointDef();
#endif
    
    internal Body BodyA;

    internal Body BodyB;

    internal Vec2 LocalAnchorA;

    internal Vec2 LocalAnchorB;

    internal float Length;

    internal byte EnableSpring;

    internal float Hertz;

    internal float DampingRatio;

    internal byte EnableLimit;

    internal float MinLength;

    internal float MaxLength;

    internal byte EnableMotor;

    internal float MaxMotorForce;

    internal float MotorSpeed;

    internal byte CollideConnected;
    
    internal nint UserData;

    internal readonly int internalValue;
    
    private static unsafe DistanceJointDefInternal Default => b2DefaultDistanceJointDef();

    public DistanceJointDefInternal()
    {
        this = Default;
    }
}