using System.Runtime.InteropServices;

namespace Box2D;

// ABI: Box2D v3.2.0, single precision.
[StructLayout(LayoutKind.Sequential)]
struct PrismaticJointDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe PrismaticJointDefInternal b2DefaultPrismaticJointDef() => b2DefaultPrismaticJointDefFunction.Pointer();

    private static class b2DefaultPrismaticJointDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<PrismaticJointDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<PrismaticJointDefInternal>)NativeInterop.GetExport("b2DefaultPrismaticJointDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultPrismaticJointDef", ExactSpelling = true)]
    private static extern PrismaticJointDefInternal b2DefaultPrismaticJointDef();
#endif

    internal JointDef Base;
    internal byte EnableSpring;
    internal float Hertz;
    internal float DampingRatio;
    internal float TargetTranslation;
    internal byte EnableLimit;
    internal float LowerTranslation;
    internal float UpperTranslation;
    internal byte EnableMotor;
    internal float MaxMotorForce;
    internal float MotorSpeed;
    internal int InternalValue;

    public PrismaticJointDefInternal() { this = b2DefaultPrismaticJointDef(); }
}
