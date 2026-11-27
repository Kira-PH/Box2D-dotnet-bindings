using System.Runtime.InteropServices;

namespace Box2D;

// ABI: Box2D v3.2.0, single precision.
[StructLayout(LayoutKind.Sequential)]
struct BodyDefInternal
{
#if NET5_0_OR_GREATER
    private static unsafe BodyDefInternal b2DefaultBodyDef() => b2DefaultBodyDefFunction.Pointer();

    private static class b2DefaultBodyDefFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<BodyDefInternal> Pointer =
            (delegate* unmanaged[Cdecl]<BodyDefInternal>)NativeInterop.GetExport("b2DefaultBodyDef");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultBodyDef", ExactSpelling = true)]
    private static extern BodyDefInternal b2DefaultBodyDef();
#endif

    internal BodyType Type;
    internal Pos2 Position;
    internal Rotation Rotation;
    internal Vec2 LinearVelocity;
    internal float AngularVelocity;
    internal float LinearDamping;
    internal float AngularDamping;
    internal float GravityScale;
    internal float SleepThreshold;
    internal float SafetyFactor;
    internal nint Name;
    internal nint UserData;
    internal MotionLocks MotionLocks;
    internal byte EnableSleep;
    internal byte IsAwake;
    internal byte IsBullet;
    internal byte IsEnabled;
    internal byte AllowFastRotation;
    internal byte EnableContactRecycling;
    internal int InternalValue;

    public BodyDefInternal() { NativeCompatibility.Ensure(); this = b2DefaultBodyDef(); }
}
