using System.Runtime.InteropServices;

namespace Box2D;

// ABI: Box2D v3.2.0, single precision.
[StructLayout(LayoutKind.Sequential)]
struct WorldDefInternal
{
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultWorldDef", ExactSpelling = true)]
    private static extern WorldDefInternal b2DefaultWorldDef();

    internal Vec2 Gravity;
    internal float RestitutionThreshold;
    internal int RestitutionIterations;
    internal byte EnableRestitutionPropagation;
    internal float HitEventThreshold;
    internal float ContactHertz;
    internal float ContactDampingRatio;
    internal float ContactSpeed;
    internal float MaximumLinearSpeed;
    internal FrictionMixingCallback FrictionCallback;
    internal RestitutionMixingCallback RestitutionCallback;
    internal byte EnableSleep;
    internal byte EnableContinuous;
    internal int WorkerCount;
    internal EnqueueTaskCallback32 EnqueueTask;
    internal FinishTaskCallback FinishTask;
    internal nint UserTaskContext;
    internal nint UserData;
    internal Capacity Capacity;
    internal int InternalValue;

    public WorldDefInternal() { NativeCompatibility.Ensure(); this = b2DefaultWorldDef(); }
}
