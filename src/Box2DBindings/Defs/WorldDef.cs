using JetBrains.Annotations;
using System;

namespace Box2D;

/// <summary>
/// World definition used to create a simulation world.
/// </summary>
[PublicAPI]
public sealed class WorldDef
{
    //! \internal
    internal WorldDefInternal _internal = new();
    private FrictionCallback legacyFriction = null!;
    private RestitutionCallback legacyRestitution = null!;
    private EnqueueTaskCallback legacyEnqueue = null!;

    internal WorldDefInternal Native
    {
        get
        {
            var value = _internal;
            if (legacyFriction != null)
            {
                var callback = legacyFriction;
                value.FrictionCallback = (a, ia, b, ib) => callback(a, unchecked((int)ia), b, unchecked((int)ib));
            }
            if (legacyRestitution != null)
            {
                var callback = legacyRestitution;
                value.RestitutionCallback = (a, ia, b, ib) => callback(a, unchecked((int)ia), b, unchecked((int)ib));
            }
            value.WorkerCount = value.WorkerCount > 0 ? value.WorkerCount : Parallelism.MaxWorkerCount;
            if (legacyEnqueue != null)
            {
                var legacyScheduler = new LegacyTaskScheduler(legacyEnqueue, _internal.FinishTask);
                value.EnqueueTask = legacyScheduler.Enqueue;
                value.FinishTask = legacyScheduler.Finish;
            }
            else if ((value.EnqueueTask == null) != (value.FinishTask == null))
                throw new ArgumentException("EnqueueNativeTask and FinishTask must be supplied together.");
            return value;
        }
    }

    /// <summary>
    /// Function to spawn tasks
    /// </summary>
    /// <remarks>
    /// <para>Supply this together with <see cref="FinishTask"/>; supplying only one causes world creation to throw <see cref="ArgumentException"/>. Callbacks are rooted for the world lifetime. Execute each supplied native job exactly once. Return zero when it completed synchronously; otherwise return a task handle for <see cref="FinishTask"/>.</para>
    /// </remarks>
    public ref EnqueueTaskCallback32 EnqueueNativeTask => ref _internal.EnqueueTask;
    /// <summary>
    /// Number of workers for multithreading.
    /// </summary>
    /// <remarks>
    /// <para>Box2D performs best when using performance cores and accessing a single L3 cache (uniform memory).</para>
    /// <para>Efficiency cores and SMT provide little benefit and may even harm performance.</para>
    /// <para>This is clamped to the range [1, B2_MAX_WORKERS].</para>
    /// <para>If task callbacks are provided then Box2D will use the user provided task system.</para>
    /// <para>If no task callbacks are installed then Box2D will run single-threaded with a worker count of 1, or use the internal scheduler with a worker count greater than 1.</para>
    /// <para>Zero selects <see cref="Parallelism.MaxWorkerCount"/> in the managed binding. Native worker counts are clamped to [1, B2_MAX_WORKERS]. Use performance cores sharing an L3 cache when possible; efficiency cores and SMT can reduce performance. With no custom task callbacks, one worker runs synchronously and larger counts use Box2D's scheduler.</para>
    /// </remarks>
    public ref int NativeWorkerCount => ref _internal.WorkerCount;
    /// <summary>
    /// Optional mixing callback for friction.
    /// </summary>
    /// <remarks>
    /// <para>The default uses sqrt(frictionA * frictionB).</para>
    /// <para>The managed binding retains the callback while the world is alive. Material identifiers preserve all 64 bits. Callbacks must be thread-safe and must not modify Box2D or application state.</para>
    /// </remarks>
    public ref FrictionMixingCallback FrictionMixing => ref _internal.FrictionCallback;
    /// <summary>
    /// Optional mixing callback for restitution.
    /// </summary>
    /// <remarks>
    /// <para>The default uses max(restitutionA, restitutionB).</para>
    /// <para>The managed binding retains the callback while the world is alive. Material identifiers preserve all 64 bits. Callbacks must be thread-safe and must not modify Box2D or application state.</para>
    /// </remarks>
    public ref RestitutionMixingCallback RestitutionMixing => ref _internal.RestitutionCallback;
    /// <summary>
    /// Number of iterations of the restitution solver.
    /// </summary>
    /// <remarks>
    /// <para>More iterations can lead to less box spinning.</para>
    /// <para>See: B2_MAX_RESTITUTION_ITERATIONS</para>
    /// <para>The restitution solver iteration count is bounded by B2_MAX_RESTITUTION_ITERATIONS.</para>
    /// </remarks>
    public ref int RestitutionIterations => ref _internal.RestitutionIterations;
    /// <summary>
    /// Enable full contact propagation in the restitution solver.
    /// </summary>
    /// <remarks>
    /// <para>This experimental option is expensive.</para>
    /// </remarks>
    public bool EnableRestitutionPropagation { get => _internal.EnableRestitutionPropagation != 0; set => _internal.EnableRestitutionPropagation = value ? (byte)1 : (byte)0; }
    /// <summary>
    /// Initial capacity hints used to reserve native world storage.
    /// </summary>
    /// <remarks>
    /// <para>Capacities do not impose maximum body, shape, or contact counts. Use <see cref="World.MaxCapacity"/> from a representative simulation to reduce runtime allocations.</para>
    /// </remarks>
    public ref Capacity Capacity => ref _internal.Capacity;
    /// <summary>
    /// This parameter controls how fast overlap is resolved and usually has units of meters per second.
    /// </summary>
    /// <remarks>
    /// <para>This only puts a cap on the resolution speed.</para>
    /// <para>The resolution speed is increased by increasing the hertz and/or decreasing the damping ratio.</para>
    /// <para>Usually measured in meters per second. This caps overlap recovery speed; contact hertz and damping determine the actual recovery speed.</para>
    /// </remarks>
    public ref float ContactSpeed => ref _internal.ContactSpeed;


    /// <summary>
    /// Creates a world definition with the default values.
    /// </summary>
    public WorldDef()
    { }

    /// <summary>
    /// Creates a world definition with the default values.
    /// </summary>
    public static WorldDef Default => new();

    /// <summary>
    /// Gravity vector.
    /// </summary>
    /// <remarks>
    /// <para>Box2D has no up-vector defined.</para>
    /// </remarks>
    public ref Vec2 Gravity => ref _internal.Gravity;

    /// <summary>
    /// Restitution speed threshold, usually in m/s.
    /// </summary>
    /// <remarks>
    /// <para>Collisions above this speed have restitution applied (will bounce).</para>
    /// </remarks>
    public ref float RestitutionThreshold => ref _internal.RestitutionThreshold;

    /// <summary>
    /// Threshold speed for hit events.
    /// </summary>
    /// <remarks>
    /// <para>Usually meters per second.</para>
    /// </remarks>
    public ref float HitEventThreshold => ref _internal.HitEventThreshold;

    /// <summary>
    /// Contact stiffness.
    /// </summary>
    /// <remarks>
    /// <para>Cycles per second.</para>
    /// <para>Increasing this increases the speed of overlap recovery, but can introduce jitter.</para>
    /// </remarks>
    public ref float ContactHertz => ref _internal.ContactHertz;

    /// <summary>
    /// Contact bounciness.
    /// </summary>
    /// <remarks>
    /// <para>Non-dimensional.</para>
    /// <para>You can speed up overlap recovery by decreasing this with the trade-off that overlap resolution becomes more energetic.</para>
    /// </remarks>
    public ref float ContactDampingRatio => ref _internal.ContactDampingRatio;

    /// <summary>
    /// This parameter controls how fast overlap is resolved and usually has units of meters per second.
    /// </summary>
    /// <remarks>
    /// <para>This only puts a cap on the resolution speed.</para>
    /// <para>The resolution speed is increased by increasing the hertz and/or decreasing the damping ratio.</para>
    /// <para>Use <see cref="ContactSpeed"/> instead.</para>
    /// </remarks>
    [Obsolete("Use ContactSpeed instead.", false)]
    public ref float MaxContactPushSpeed => ref _internal.ContactSpeed;

    /// <summary>
    /// Maximum linear speed.
    /// </summary>
    /// <remarks>
    /// <para>Usually meters per second.</para>
    /// </remarks>
    public ref float MaximumLinearSpeed => ref _internal.MaximumLinearSpeed;

    /// <summary>
    /// Optional mixing callback for friction.
    /// </summary>
    /// <remarks>
    /// <para>The default uses sqrt(frictionA * frictionB).</para>
    /// <para>Use <see cref="FrictionMixing"/> with 64-bit material identifiers.</para>
    /// </remarks>
    [Obsolete("Use FrictionMixing with 64-bit material identifiers.", false)]
    public ref FrictionCallback FrictionCallback => ref legacyFriction;

    /// <summary>
    /// Optional mixing callback for restitution.
    /// </summary>
    /// <remarks>
    /// <para>The default uses max(restitutionA, restitutionB).</para>
    /// <para>Use <see cref="RestitutionMixing"/> with 64-bit material identifiers.</para>
    /// </remarks>
    [Obsolete("Use RestitutionMixing with 64-bit material identifiers.", false)]
    public ref RestitutionCallback RestitutionCallback => ref legacyRestitution;

    /// <summary>
    /// Can bodies go to sleep to improve performance
    /// </summary>
    public bool EnableSleep
    {
        get => _internal.EnableSleep != 0;
        set => _internal.EnableSleep = value ? (byte)1 : (byte)0;
    }

    /// <summary>
    /// Enable continuous collision
    /// </summary>
    public bool EnableContinuous
    {
        get => _internal.EnableContinuous != 0;
        set => _internal.EnableContinuous = value ? (byte)1 : (byte)0;
    }

    /// <summary>
    /// <see cref="Default"/> worker-count limit shared by managed worlds and event scheduling.
    /// </summary>
    /// <remarks>
    /// <para>This property forwards to <see cref="Parallelism.MaxWorkerCount"/> and can be changed only while no worlds exist. Use <see cref="NativeWorkerCount"/> for an individual world. A zero <see cref="NativeWorkerCount"/> resolves to this default.</para>
    /// <para>Native worker counts are clamped to [1, B2_MAX_WORKERS]. Without application task callbacks, Box2D uses a synchronous path for one worker or its internal scheduler for larger counts. Performance cores sharing an L3 cache are preferred; efficiency cores and SMT may reduce performance.</para>
    /// </remarks>
    public int WorkerCount
    {
        get => Parallelism.MaxWorkerCount;
        set => Parallelism.MaxWorkerCount = value;
    }

    /// <summary>
    /// Function to spawn tasks
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="EnqueueNativeTask"/> and <see cref="TaskCallback32"/>. Legacy callbacks receive each 3.2 job as a single-item range.</para>
    /// </remarks>
    [Obsolete("Use EnqueueNativeTask and TaskCallback32. Legacy callbacks receive each 3.2 job as a single-item range.", false)]
    public ref EnqueueTaskCallback EnqueueTask => ref legacyEnqueue;

    /// <summary>
    /// Callback function to finish a task
    /// </summary>
    public ref FinishTaskCallback FinishTask => ref _internal.FinishTask;

    /// <summary>
    /// Application-defined managed data associated with this world.
    /// </summary>
    /// <remarks>
    /// <para>The binding stores a managed handle in native user data. Assign null to clear it. Do not replace that native pointer outside the binding or treat it as an ordinary unmanaged context.</para>
    /// </remarks>
    public object? UserData
    {
        get => GetObjectAtPointer(_internal.UserData);
        set => SetObjectAtPointer(ref _internal.UserData, value);
    }

    /// <summary>
    /// User context that is provided to <see cref="EnqueueNativeTask"/> and <see cref="FinishTask"/>
    /// </summary>
    public object? UserTaskContext
    {
        get => GetObjectAtPointer(_internal.UserTaskContext);
        set => SetObjectAtPointer(ref _internal.UserTaskContext, value);
    }

    /// <summary>
    /// Enable parallel processing of <see cref="World"/> events - e.g.
    /// </summary>
    /// <remarks>
    /// <para>BodyMoveEvents, <see cref="ContactEvents"/>, <see cref="SensorEvents"/></para>
    /// <para>This is not a standard Box2D feature.</para>
    /// </remarks>
    public bool EnableParallelEvents;

    /// <summary>
    /// Construct a new world definition with the supplied values
    /// </summary>
    /// <param name="gravity">The gravity vector</param>
    /// <param name="restitutionThreshold">Restitution speed threshold</param>
    /// <param name="hitEventThreshold">Hit event threshold</param>
    /// <param name="contactHertz">Contact stiffness</param>
    /// <param name="contactDampingRatio">Contact bounciness</param>
    /// <param name="maxContactPushSpeed">Overlap resolution speed</param>
    /// <param name="maximumLinearSpeed">Maximum linear speed</param>
    /// <param name="enableSleep">Enable sleep</param>
    /// <param name="enableContinuous">Enable continuous collision</param>
    /// <param name="userData">User data</param>
    /// <param name="frictionCallback">Friction callback</param>
    /// <param name="restitutionCallback">Restitution callback</param>
    /// <param name="enqueueTask">Enqueue task callback</param>
    /// <param name="finishTask">Finish task callback</param>
    /// <param name="userTaskContext">User task context</param>
    /// <param name="enableParallelEvents">Enable parallel processing of <see cref="World"/> events</param>
    /// <remarks>
    /// Parallel processing of <see cref="World"/> events is not a standard Box2D feature.
    /// </remarks>
    public WorldDef(
        Vec2 gravity,
        float? restitutionThreshold = null,
        float? hitEventThreshold = null,
        float? contactHertz = null,
        float? contactDampingRatio = null,
        float? maxContactPushSpeed = null,
        float? maximumLinearSpeed = null,
        bool? enableSleep = null,
        bool? enableContinuous = null,
        object? userData = null,
        FrictionCallback? frictionCallback = null,
        RestitutionCallback? restitutionCallback = null,
        EnqueueTaskCallback? enqueueTask = null,
        FinishTaskCallback? finishTask = null,
        object? userTaskContext = null,
        bool? enableParallelEvents = null)
    {
        Gravity = gravity;
        RestitutionThreshold = restitutionThreshold ?? RestitutionThreshold;
        HitEventThreshold = hitEventThreshold ?? HitEventThreshold;
        ContactHertz = contactHertz ?? ContactHertz;
        ContactDampingRatio = contactDampingRatio ?? ContactDampingRatio;
        MaxContactPushSpeed = maxContactPushSpeed ?? MaxContactPushSpeed;
        MaximumLinearSpeed = maximumLinearSpeed ?? MaximumLinearSpeed;
        EnableSleep = enableSleep ?? EnableSleep;
        EnableContinuous = enableContinuous ?? EnableContinuous;
        UserData = userData;
        FrictionCallback = frictionCallback ?? FrictionCallback;
        RestitutionCallback = restitutionCallback ?? RestitutionCallback;
        legacyEnqueue = enqueueTask!;
        FinishTask = finishTask ?? FinishTask;
        UserTaskContext = userTaskContext;

        EnableParallelEvents = enableParallelEvents ?? EnableParallelEvents;
    }
}
