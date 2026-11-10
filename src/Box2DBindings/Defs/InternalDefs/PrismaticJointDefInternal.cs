using System.Runtime.InteropServices;

namespace Box2D;

//! \internal
[StructLayout(LayoutKind.Sequential)]
struct PrismaticJointDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe PrismaticJointDefInternal b2DefaultPrismaticJointDef() => b2DefaultPrismaticJointDefFunction.Pointer();

    private static unsafe class b2DefaultPrismaticJointDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<PrismaticJointDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<PrismaticJointDefInternal>)NativeInterop.GetExport("b2DefaultPrismaticJointDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultPrismaticJointDef", ExactSpelling = true)]
    private static extern PrismaticJointDefInternal b2DefaultPrismaticJointDef();
#endif
    
    internal Body BodyA;

    internal Body BodyB;

    internal Vec2 LocalAnchorA;

    internal Vec2 LocalAnchorB;

    internal Vec2 LocalAxisA;

    internal float ReferenceAngle;
    
    internal float TargetTranslation;

    internal byte EnableSpring;

    internal float Hertz;

    internal float DampingRatio;

    internal byte EnableLimit;

    internal float LowerTranslation;

    internal float UpperTranslation;

    internal byte EnableMotor;

    internal float MaxMotorForce;

    internal float MotorSpeed;

    internal byte CollideConnected;

    internal nint UserData;

    // ReSharper disable once PrivateFieldCanBeConvertedToLocalVariable
    private readonly int internalValue;
    
    private static unsafe PrismaticJointDefInternal Default => b2DefaultPrismaticJointDef();
    
    public PrismaticJointDefInternal()
    {
        this = Default;
    }
}