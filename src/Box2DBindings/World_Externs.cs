using System.Runtime.InteropServices;

namespace Box2D;

partial class World
{

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreateWorld", ExactSpelling = true)]
    private static extern WorldId b2CreateWorld(in WorldDefInternal def);

#if NET5_0_OR_GREATER
    private static unsafe byte b2World_IsValid(WorldId worldId) => b2World_IsValidFunction.Pointer(worldId);

    private static unsafe class b2World_IsValidFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, byte>)NativeInterop.GetExport("b2World_IsValid");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_IsValid", ExactSpelling = true)]
    private static extern byte b2World_IsValid(WorldId worldId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2World_Step(WorldId worldId, float timeStep, int subStepCount) => b2World_StepFunction.Pointer(worldId, timeStep, subStepCount);

    private static unsafe class b2World_StepFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, float, int, void> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, float, int, void>)NativeInterop.GetExport("b2World_Step");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_Step", ExactSpelling = true)]
    private static extern void b2World_Step(WorldId worldId, float timeStep, int subStepCount);
#endif

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_Draw", ExactSpelling = true)]
    private static extern void b2World_Draw(WorldId worldId, ref DebugDrawInternal draw);

#if NET5_0_OR_GREATER
    private static unsafe BodyEvents b2World_GetBodyEvents(WorldId worldId) => b2World_GetBodyEventsFunction.Pointer(worldId);

    private static unsafe class b2World_GetBodyEventsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, BodyEvents> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, BodyEvents>)NativeInterop.GetExport("b2World_GetBodyEvents");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_GetBodyEvents", ExactSpelling = true)]
    private static extern BodyEvents b2World_GetBodyEvents(WorldId worldId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe SensorEvents b2World_GetSensorEvents(WorldId worldId) => b2World_GetSensorEventsFunction.Pointer(worldId);

    private static unsafe class b2World_GetSensorEventsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, SensorEvents> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, SensorEvents>)NativeInterop.GetExport("b2World_GetSensorEvents");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_GetSensorEvents", ExactSpelling = true)]
    private static extern SensorEvents b2World_GetSensorEvents(WorldId worldId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe ContactEvents b2World_GetContactEvents(WorldId worldId) => b2World_GetContactEventsFunction.Pointer(worldId);

    private static unsafe class b2World_GetContactEventsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, ContactEvents> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, ContactEvents>)NativeInterop.GetExport("b2World_GetContactEvents");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_GetContactEvents", ExactSpelling = true)]
    private static extern ContactEvents b2World_GetContactEvents(WorldId worldId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2World_EnableSleeping(WorldId worldId, byte flag) => b2World_EnableSleepingFunction.Pointer(worldId, flag);

    private static unsafe class b2World_EnableSleepingFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, byte, void>)NativeInterop.GetExport("b2World_EnableSleeping");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_EnableSleeping", ExactSpelling = true)]
    private static extern void b2World_EnableSleeping(WorldId worldId, byte flag);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2World_IsSleepingEnabled(WorldId worldId) => b2World_IsSleepingEnabledFunction.Pointer(worldId);

    private static unsafe class b2World_IsSleepingEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, byte>)NativeInterop.GetExport("b2World_IsSleepingEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_IsSleepingEnabled", ExactSpelling = true)]
    private static extern byte b2World_IsSleepingEnabled(WorldId worldId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2World_EnableContinuous(WorldId worldId, byte flag) => b2World_EnableContinuousFunction.Pointer(worldId, flag);

    private static unsafe class b2World_EnableContinuousFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, byte, void>)NativeInterop.GetExport("b2World_EnableContinuous");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_EnableContinuous", ExactSpelling = true)]
    private static extern void b2World_EnableContinuous(WorldId worldId, byte flag);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2World_IsContinuousEnabled(WorldId worldId) => b2World_IsContinuousEnabledFunction.Pointer(worldId);

    private static unsafe class b2World_IsContinuousEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, byte>)NativeInterop.GetExport("b2World_IsContinuousEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_IsContinuousEnabled", ExactSpelling = true)]
    private static extern byte b2World_IsContinuousEnabled(WorldId worldId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2World_SetRestitutionThreshold(WorldId worldId, float value) => b2World_SetRestitutionThresholdFunction.Pointer(worldId, value);

    private static unsafe class b2World_SetRestitutionThresholdFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, float, void>)NativeInterop.GetExport("b2World_SetRestitutionThreshold");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_SetRestitutionThreshold", ExactSpelling = true)]
    private static extern void b2World_SetRestitutionThreshold(WorldId worldId, float value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2World_GetRestitutionThreshold(WorldId worldId) => b2World_GetRestitutionThresholdFunction.Pointer(worldId);

    private static unsafe class b2World_GetRestitutionThresholdFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, float> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, float>)NativeInterop.GetExport("b2World_GetRestitutionThreshold");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_GetRestitutionThreshold", ExactSpelling = true)]
    private static extern float b2World_GetRestitutionThreshold(WorldId worldId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2World_SetHitEventThreshold(WorldId worldId, float value) => b2World_SetHitEventThresholdFunction.Pointer(worldId, value);

    private static unsafe class b2World_SetHitEventThresholdFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, float, void>)NativeInterop.GetExport("b2World_SetHitEventThreshold");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_SetHitEventThreshold", ExactSpelling = true)]
    private static extern void b2World_SetHitEventThreshold(WorldId worldId, float value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2World_GetHitEventThreshold(WorldId worldId) => b2World_GetHitEventThresholdFunction.Pointer(worldId);

    private static unsafe class b2World_GetHitEventThresholdFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, float> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, float>)NativeInterop.GetExport("b2World_GetHitEventThreshold");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_GetHitEventThreshold", ExactSpelling = true)]
    private static extern float b2World_GetHitEventThreshold(WorldId worldId);
#endif

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_SetCustomFilterCallback", ExactSpelling = true)]
    private static extern void b2World_SetCustomFilterCallback(WorldId worldId, CustomFilterNintCallback fcn, nint context);

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_SetPreSolveCallback", ExactSpelling = true)]
    private static extern void b2World_SetPreSolveCallback(WorldId worldId, PreSolveNintCallback fcn, nint context);

#if NET5_0_OR_GREATER
    private static unsafe void b2World_SetGravity(WorldId worldId, Vec2 gravity) => b2World_SetGravityFunction.Pointer(worldId, gravity);

    private static unsafe class b2World_SetGravityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, Vec2, void> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, Vec2, void>)NativeInterop.GetExport("b2World_SetGravity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_SetGravity", ExactSpelling = true)]
    private static extern void b2World_SetGravity(WorldId worldId, Vec2 gravity);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2World_GetGravity(WorldId worldId) => b2World_GetGravityFunction.Pointer(worldId);

    private static unsafe class b2World_GetGravityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, Vec2>)NativeInterop.GetExport("b2World_GetGravity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_GetGravity", ExactSpelling = true)]
    private static extern Vec2 b2World_GetGravity(WorldId worldId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2World_Explode(WorldId worldId, in ExplosionDef explosionDef) => b2World_ExplodeFunction.Pointer(worldId, explosionDef);

    private static unsafe class b2World_ExplodeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, in ExplosionDef, void> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, in ExplosionDef, void>)NativeInterop.GetExport("b2World_Explode");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_Explode", ExactSpelling = true)]
    private static extern void b2World_Explode(WorldId worldId, in ExplosionDef explosionDef);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2World_SetContactTuning(WorldId worldId, float hertz, float dampingRatio, float pushSpeed) => b2World_SetContactTuningFunction.Pointer(worldId, hertz, dampingRatio, pushSpeed);

    private static unsafe class b2World_SetContactTuningFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, float, float, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, float, float, float, void>)NativeInterop.GetExport("b2World_SetContactTuning");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_SetContactTuning", ExactSpelling = true)]
    private static extern void b2World_SetContactTuning(WorldId worldId, float hertz, float dampingRatio, float pushSpeed);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2World_SetJointTuning(WorldId worldId, float hertz, float dampingRatio) => b2World_SetJointTuningFunction.Pointer(worldId, hertz, dampingRatio);

    private static unsafe class b2World_SetJointTuningFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, float, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, float, float, void>)NativeInterop.GetExport("b2World_SetJointTuning");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_SetJointTuning", ExactSpelling = true)]
    private static extern void b2World_SetJointTuning(WorldId worldId, float hertz, float dampingRatio);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2World_SetMaximumLinearSpeed(WorldId worldId, float maximumLinearSpeed) => b2World_SetMaximumLinearSpeedFunction.Pointer(worldId, maximumLinearSpeed);

    private static unsafe class b2World_SetMaximumLinearSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, float, void>)NativeInterop.GetExport("b2World_SetMaximumLinearSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_SetMaximumLinearSpeed", ExactSpelling = true)]
    private static extern void b2World_SetMaximumLinearSpeed(WorldId worldId, float maximumLinearSpeed);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2World_GetMaximumLinearSpeed(WorldId worldId) => b2World_GetMaximumLinearSpeedFunction.Pointer(worldId);

    private static unsafe class b2World_GetMaximumLinearSpeedFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, float> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, float>)NativeInterop.GetExport("b2World_GetMaximumLinearSpeed");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_GetMaximumLinearSpeed", ExactSpelling = true)]
    private static extern float b2World_GetMaximumLinearSpeed(WorldId worldId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2World_EnableWarmStarting(WorldId worldId, byte flag) => b2World_EnableWarmStartingFunction.Pointer(worldId, flag);

    private static unsafe class b2World_EnableWarmStartingFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, byte, void>)NativeInterop.GetExport("b2World_EnableWarmStarting");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_EnableWarmStarting", ExactSpelling = true)]
    private static extern void b2World_EnableWarmStarting(WorldId worldId, byte flag);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2World_IsWarmStartingEnabled(WorldId worldId) => b2World_IsWarmStartingEnabledFunction.Pointer(worldId);

    private static unsafe class b2World_IsWarmStartingEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, byte> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, byte>)NativeInterop.GetExport("b2World_IsWarmStartingEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_IsWarmStartingEnabled", ExactSpelling = true)]
    private static extern byte b2World_IsWarmStartingEnabled(WorldId worldId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2World_GetAwakeBodyCount(WorldId worldId) => b2World_GetAwakeBodyCountFunction.Pointer(worldId);

    private static unsafe class b2World_GetAwakeBodyCountFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, int> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, int>)NativeInterop.GetExport("b2World_GetAwakeBodyCount");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_GetAwakeBodyCount", ExactSpelling = true)]
    private static extern int b2World_GetAwakeBodyCount(WorldId worldId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Profile b2World_GetProfile(WorldId worldId) => b2World_GetProfileFunction.Pointer(worldId);

    private static unsafe class b2World_GetProfileFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, Profile> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, Profile>)NativeInterop.GetExport("b2World_GetProfile");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_GetProfile", ExactSpelling = true)]
    private static extern Profile b2World_GetProfile(WorldId worldId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Counters b2World_GetCounters(WorldId worldId) => b2World_GetCountersFunction.Pointer(worldId);

    private static unsafe class b2World_GetCountersFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, Counters> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, Counters>)NativeInterop.GetExport("b2World_GetCounters");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_GetCounters", ExactSpelling = true)]
    private static extern Counters b2World_GetCounters(WorldId worldId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2World_SetUserData(WorldId worldId, nint userData) => b2World_SetUserDataFunction.Pointer(worldId, userData);

    private static unsafe class b2World_SetUserDataFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, nint, void> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, nint, void>)NativeInterop.GetExport("b2World_SetUserData");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_SetUserData", ExactSpelling = true)]
    private static extern void b2World_SetUserData(WorldId worldId, nint userData);
#endif

#if NET5_0_OR_GREATER
    private static unsafe nint b2World_GetUserData(WorldId worldId) => b2World_GetUserDataFunction.Pointer(worldId);

    private static unsafe class b2World_GetUserDataFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, nint> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, nint>)NativeInterop.GetExport("b2World_GetUserData");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_GetUserData", ExactSpelling = true)]
    private static extern nint b2World_GetUserData(WorldId worldId);
#endif

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_SetFrictionCallback", ExactSpelling = true)]
    private static extern void b2World_SetFrictionCallback(WorldId worldId, FrictionCallback callback);

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_SetRestitutionCallback", ExactSpelling = true)]
    private static extern void b2World_SetRestitutionCallback(WorldId worldId, RestitutionCallback callback);

#if NET5_0_OR_GREATER
    private static unsafe void b2World_DumpMemoryStats(WorldId worldId) => b2World_DumpMemoryStatsFunction.Pointer(worldId);

    private static unsafe class b2World_DumpMemoryStatsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, void> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, void>)NativeInterop.GetExport("b2World_DumpMemoryStats");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_DumpMemoryStats", ExactSpelling = true)]
    private static extern void b2World_DumpMemoryStats(WorldId worldId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Body b2CreateBody(WorldId worldId, in BodyDefInternal def) => b2CreateBodyFunction.Pointer(worldId, def);

    private static unsafe class b2CreateBodyFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, in BodyDefInternal, Body> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, in BodyDefInternal, Body>)NativeInterop.GetExport("b2CreateBody");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreateBody", ExactSpelling = true)]
    private static extern Body b2CreateBody(WorldId worldId, in BodyDefInternal def);
#endif

#if NET5_0_OR_GREATER
    private static unsafe JointId b2CreateDistanceJoint(WorldId worldId, in DistanceJointDefInternal def) => b2CreateDistanceJointFunction.Pointer(worldId, def);

    private static unsafe class b2CreateDistanceJointFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, in DistanceJointDefInternal, JointId> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, in DistanceJointDefInternal, JointId>)NativeInterop.GetExport("b2CreateDistanceJoint");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreateDistanceJoint", ExactSpelling = true)]
    private static extern JointId b2CreateDistanceJoint(WorldId worldId, in DistanceJointDefInternal def);
#endif

#if NET5_0_OR_GREATER
    private static unsafe JointId b2CreateMotorJoint(WorldId worldId, in MotorJointDefInternal def) => b2CreateMotorJointFunction.Pointer(worldId, def);

    private static unsafe class b2CreateMotorJointFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, in MotorJointDefInternal, JointId> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, in MotorJointDefInternal, JointId>)NativeInterop.GetExport("b2CreateMotorJoint");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreateMotorJoint", ExactSpelling = true)]
    private static extern JointId b2CreateMotorJoint(WorldId worldId, in MotorJointDefInternal def);
#endif

#if NET5_0_OR_GREATER
    private static unsafe JointId b2CreateMouseJoint(WorldId worldId, in MouseJointDefInternal def) => b2CreateMouseJointFunction.Pointer(worldId, def);

    private static unsafe class b2CreateMouseJointFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, in MouseJointDefInternal, JointId> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, in MouseJointDefInternal, JointId>)NativeInterop.GetExport("b2CreateMouseJoint");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreateMouseJoint", ExactSpelling = true)]
    private static extern JointId b2CreateMouseJoint(WorldId worldId, in MouseJointDefInternal def);
#endif

#if NET5_0_OR_GREATER
    private static unsafe JointId b2CreateFilterJoint(WorldId worldId, in FilterJointDefInternal def) => b2CreateFilterJointFunction.Pointer(worldId, def);

    private static unsafe class b2CreateFilterJointFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, in FilterJointDefInternal, JointId> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, in FilterJointDefInternal, JointId>)NativeInterop.GetExport("b2CreateFilterJoint");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreateFilterJoint", ExactSpelling = true)]
    private static extern JointId b2CreateFilterJoint(WorldId worldId, in FilterJointDefInternal def);
#endif

#if NET5_0_OR_GREATER
    private static unsafe JointId b2CreatePrismaticJoint(WorldId worldId, in PrismaticJointDefInternal def) => b2CreatePrismaticJointFunction.Pointer(worldId, def);

    private static unsafe class b2CreatePrismaticJointFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, in PrismaticJointDefInternal, JointId> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, in PrismaticJointDefInternal, JointId>)NativeInterop.GetExport("b2CreatePrismaticJoint");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreatePrismaticJoint", ExactSpelling = true)]
    private static extern JointId b2CreatePrismaticJoint(WorldId worldId, in PrismaticJointDefInternal def);
#endif

#if NET5_0_OR_GREATER
    private static unsafe JointId b2CreateRevoluteJoint(WorldId worldId, in RevoluteJointDefInternal def) => b2CreateRevoluteJointFunction.Pointer(worldId, def);

    private static unsafe class b2CreateRevoluteJointFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, in RevoluteJointDefInternal, JointId> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, in RevoluteJointDefInternal, JointId>)NativeInterop.GetExport("b2CreateRevoluteJoint");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreateRevoluteJoint", ExactSpelling = true)]
    private static extern JointId b2CreateRevoluteJoint(WorldId worldId, in RevoluteJointDefInternal def);
#endif

#if NET5_0_OR_GREATER
    private static unsafe JointId b2CreateWeldJoint(WorldId worldId, in WeldJointDefInternal def) => b2CreateWeldJointFunction.Pointer(worldId, def);

    private static unsafe class b2CreateWeldJointFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, in WeldJointDefInternal, JointId> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, in WeldJointDefInternal, JointId>)NativeInterop.GetExport("b2CreateWeldJoint");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreateWeldJoint", ExactSpelling = true)]
    private static extern JointId b2CreateWeldJoint(WorldId worldId, in WeldJointDefInternal def);
#endif

#if NET5_0_OR_GREATER
    private static unsafe JointId b2CreateWheelJoint(WorldId worldId, in WheelJointDefInternal def) => b2CreateWheelJointFunction.Pointer(worldId, def);

    private static unsafe class b2CreateWheelJointFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, in WheelJointDefInternal, JointId> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, in WheelJointDefInternal, JointId>)NativeInterop.GetExport("b2CreateWheelJoint");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreateWheelJoint", ExactSpelling = true)]
    private static extern JointId b2CreateWheelJoint(WorldId worldId, in WheelJointDefInternal def);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2DestroyWorld(WorldId worldId) => b2DestroyWorldFunction.Pointer(worldId);

    private static unsafe class b2DestroyWorldFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<WorldId, void> Pointer =
            (delegate* unmanaged[Cdecl]<WorldId, void>)NativeInterop.GetExport("b2DestroyWorld");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DestroyWorld", ExactSpelling = true)]
    private static extern void b2DestroyWorld(WorldId worldId);
#endif

}
