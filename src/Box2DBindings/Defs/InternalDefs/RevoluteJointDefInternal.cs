using System.Runtime.InteropServices;

namespace Box2D;

//! \internal
[StructLayout(LayoutKind.Sequential)]
struct RevoluteJointDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe RevoluteJointDefInternal b2DefaultRevoluteJointDef() => b2DefaultRevoluteJointDefFunction.Pointer();

    private static unsafe class b2DefaultRevoluteJointDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<RevoluteJointDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<RevoluteJointDefInternal>)NativeInterop.GetExport("b2DefaultRevoluteJointDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultRevoluteJointDef", ExactSpelling = true)]
    private static extern RevoluteJointDefInternal b2DefaultRevoluteJointDef();
#endif

    internal Body BodyA;
    
    internal Body BodyB;

    internal Vec2 LocalAnchorA;

    internal Vec2 LocalAnchorB;

    internal float ReferenceAngle;
    
    internal float TargetAngle;

    internal byte EnableSpring;

    internal float Hertz;

    internal float DampingRatio;

    internal byte EnableLimit;

    internal float LowerAngle;

    internal float UpperAngle;

    internal byte EnableMotor;

    internal float MaxMotorTorque;

    internal float MotorSpeed;

    internal float DrawSize;

    internal byte CollideConnected;

    internal nint UserData;

    // ReSharper disable once PrivateFieldCanBeConvertedToLocalVariable
    private readonly int internalValue;
    
    private static unsafe RevoluteJointDefInternal Default => b2DefaultRevoluteJointDef();
    
    public RevoluteJointDefInternal()
    {
        this = Default;
    }
}