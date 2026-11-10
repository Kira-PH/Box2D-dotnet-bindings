using System.Runtime.InteropServices;

namespace Box2D;

//! \internal
[StructLayout(LayoutKind.Explicit)]
struct WorldDefInternal
{
    // Delegate fields require conversion even through an unmanaged calli stub.
    // Keep runtime marshalling here; a function pointer would not eliminate it.
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultWorldDef", ExactSpelling = true)]
    private static extern WorldDefInternal b2DefaultWorldDef();

    [FieldOffset(0)]
    internal Vec2 Gravity;

    [FieldOffset(8)]
    internal float RestitutionThreshold;

    [FieldOffset(12)]
    internal float HitEventThreshold;

    [FieldOffset(16)]
    internal float ContactHertz;

    [FieldOffset(20)]
    internal float ContactDampingRatio;

    [FieldOffset(24)]
    internal float MaxContactPushSpeed;
    
    [FieldOffset(28)]
    internal float MaximumLinearSpeed;

    [FieldOffset(32)]
    internal FrictionCallback FrictionCallback;

    [FieldOffset(40)]
    internal RestitutionCallback RestitutionCallback;

    [FieldOffset(48)]
    internal byte EnableSleep;

    [FieldOffset(49)]
    internal byte EnableContinuous;

    [FieldOffset(52)]
    internal int WorkerCount;

    [FieldOffset(56)]
    internal EnqueueTaskCallback EnqueueTask;

    [FieldOffset(64)]
    internal FinishTaskCallback FinishTask;

    [FieldOffset(72)]
    internal nint UserTaskContext;

    [FieldOffset(80)]
    internal nint UserData;

    [FieldOffset(88)]
    private readonly int internalValue;
    
    private static unsafe WorldDefInternal Default => b2DefaultWorldDef();
    
    public WorldDefInternal()
    {
        this = Default;
    }
}
