using Box2D.Comparers;
using JetBrains.Annotations;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.InteropServices;
#if NET9_0_OR_GREATER
using System.Threading;
#endif

namespace Box2D;

/// <summary>
/// A Box2D <see cref="World"/>, the container for all bodies, shapes, and constraints.
/// </summary>
[PublicAPI]
public sealed partial class World
{
    internal readonly WorldId id;

    /// <summary>
    /// Default comparer for <see cref="World"/> instances.
    /// </summary>
    /// <remarks>
    /// <para>This is used for hashing and equality checks.</para>
    /// </remarks>
    public static IComparer<World> DefaultComparer { get; } = WorldComparer.Instance;

    /// <summary>
    /// Default equality comparer for <see cref="World"/> instances.
    /// </summary>
    /// <remarks>
    /// <para>This is used for hashing and equality checks.</para>
    /// </remarks>
    public static IEqualityComparer<World> DefaultEqualityComparer { get; } = WorldComparer.Instance;

    /// <summary>
    /// Checks if this <see cref="World"/> and another <see cref="World"/> refer to the same <see cref="World"/>
    /// </summary>
    public bool Equals(World other) => id.Equals(other.id);

    /// <summary>
    /// Checks if this <see cref="World"/> and another <see cref="World"/> refer to the same <see cref="World"/>
    /// </summary>
    public override bool Equals(object? obj) => obj is World other && Equals(other);

    /// <summary>
    /// Returns the hash code for this <see cref="World"/>
    /// </summary>
    public override int GetHashCode() => HashCode.Combine(id.index1, id.generation);

    internal readonly ConcurrentHashSet<Body> bodies = new();

    private static bool initialized;
    private readonly WorldDef definition;
    private readonly WorldDefInternal nativeDefinition;
    private float lastTimeStep = 1f / 60;
    private FrictionMixingCallback? frictionMixingRoot;
    private RestitutionMixingCallback? restitutionMixingRoot;

    private bool parallelEvents;

    /// <summary>
    /// Create a world for rigid body simulation.
    /// </summary>
    /// <remarks>
    /// <para>A world contains bodies, shapes, and constraints.</para>
    /// <para>You may create up to 128 worlds.</para>
    /// <para>Each world is completely independent and may be simulated in parallel.</para>
    /// </remarks>
    /// <param name="def">The world definition</param>
    /// <returns>The world</returns>
    public static World CreateWorld(WorldDef def)
    {
        return new(def);
    }

    /// <summary>
    /// Create a world for rigid body simulation.
    /// </summary>
    /// <remarks>
    /// <para>A world contains bodies, shapes, and constraints.</para>
    /// <para>You may create up to B2_MAX_WORLDS worlds.</para>
    /// <para>Each world is completely independent and may be simulated in parallel.</para>
    /// </remarks>
    /// <param name="def">The world definition</param>
    /// <returns>the world id.</returns>
    public World(WorldDef def)
    {
        if (!initialized)
        {
            initialized = true;
            SetAssertFunction(Assert);
        }

        definition = def;
        nativeDefinition = def.Native;
        id = b2CreateWorld(nativeDefinition);
        worlds.TryAdd(id, this);

        if (bodyMoveTaskCallbackPointer == 0)
        {
            bodyMoveTaskCallback = BodyMoveTaskCallback;
            bodyMoveTaskCallbackPointer = Marshal.GetFunctionPointerForDelegate(bodyMoveTaskCallback);
        }
        if (sensorBeginTouchTaskCallbackPointer == 0)
        {
            sensorBeginTouchTaskCallback = SensorBeginTouchTaskCallback;
            sensorBeginTouchTaskCallbackPointer = Marshal.GetFunctionPointerForDelegate(sensorBeginTouchTaskCallback);
        }
        if (sensorEndTouchTaskCallbackPointer == 0)
        {
            sensorEndTouchTaskCallback = SensorEndTouchTaskCallback;
            sensorEndTouchTaskCallbackPointer = Marshal.GetFunctionPointerForDelegate(sensorEndTouchTaskCallback);
        }
        if (contactBeginTouchTaskCallbackPointer == 0)
        {
            contactBeginTouchTaskCallback = ContactBeginTouchTaskCallback;
            contactBeginTouchTaskCallbackPointer = Marshal.GetFunctionPointerForDelegate(contactBeginTouchTaskCallback);
        }
        if (contactEndTouchTaskCallbackPointer == 0)
        {
            contactEndTouchTaskCallback = ContactEndTouchTaskCallback;
            contactEndTouchTaskCallbackPointer = Marshal.GetFunctionPointerForDelegate(contactEndTouchTaskCallback);
        }
        if (contactHitTaskCallbackPointer == 0)
        {
            contactHitTaskCallback = ContactHitTaskCallback;
            contactHitTaskCallbackPointer = Marshal.GetFunctionPointerForDelegate(contactHitTaskCallback);
        }

        parallelEvents = def.EnableParallelEvents;
    }

    /// <summary>
    /// <see cref="Destroy"/> this world
    /// </summary>
    public void Destroy()
    {
        if (!Valid) return;

        foreach (var body in bodies)
            body.Destroy();
        bodies.Clear();

        // dealloc user data
        nint userDataPtr = b2World_GetUserData(id);
        if (userDataPtr != 0)
            FreeHandle(ref userDataPtr);
        b2World_SetUserData(id, 0);

        b2DestroyWorld(id);

        worlds.TryRemove(id, out _);
    }

    /// <summary>
    /// <see cref="World"/> id validation.
    /// </summary>
    /// <remarks>
    /// <para>Provides validation for up to 64K allocations.</para>
    /// </remarks>
    public bool Valid => b2World_IsValid(id) != 0;

    /// <summary>
    /// A lock object for this world.
    /// </summary>
    /// <remarks>
    /// <para>This is used to synchronize access to the world from multiple threads.</para>
    /// <para>If you wish to mutate the world, you should use your own synchronization object, or use a `lock` statement with this lock object, e.g.<br/>
    /// Thread 1:
    /// <code>
    /// world.Step();
    /// </code>
    /// Thread 2:
    /// <code>
    /// lock (world.WorldLock)
    /// {
    ///     // update world, e.g. add bodies, remove bodies, etc.
    /// }
    /// </code>
    /// <i>Note: It is your responsibility to ensure that the object is unlocked within the time required for another <see cref="Step"/>.<br/>
    /// Event handlers run within a world lock. Do not lock the world lock in a world event handler. This will cause a deadlock.</i></para>
    /// </remarks>
#if NET9_0_OR_GREATER
    public Lock WorldLock = new();
#else
    public object WorldLock = new();
#endif

    private readonly TaskCallback bodyMoveTaskCallback = null!; // root the task callback to avoid GC
    private readonly nint bodyMoveTaskCallbackPointer;
    private readonly TaskCallback sensorBeginTouchTaskCallback = null!;
    private readonly nint sensorBeginTouchTaskCallbackPointer;
    private readonly TaskCallback sensorEndTouchTaskCallback = null!;
    private readonly nint sensorEndTouchTaskCallbackPointer;
    private readonly TaskCallback contactBeginTouchTaskCallback = null!;
    private readonly nint contactBeginTouchTaskCallbackPointer;
    private readonly TaskCallback contactEndTouchTaskCallback = null!;
    private readonly nint contactEndTouchTaskCallbackPointer;
    private readonly TaskCallback contactHitTaskCallback = null!;
    private readonly nint contactHitTaskCallbackPointer;

    /// <summary>
    /// Simulate this world for one time step.
    /// </summary>
    /// <remarks>
    /// <para>This performs collision detection, integration, and constraint solution.</para>
    /// </remarks>
    /// <param name="timeStep">The amount of time to simulate, this should be a fixed number. Usually 1/60.</param>
    /// <param name="subStepCount">The number of sub-steps, increasing the sub-step count can increase accuracy. Usually 4.</param>
    public unsafe void Step(float timeStep = 0.016666667f, int subStepCount = 4)
    {
        if (!Valid)
            throw new InvalidOperationException("World is not valid");

        Span<nint> tasks = stackalloc nint[6];

        lock (WorldLock)
        {
            b2World_Step(id, timeStep, subStepCount);
            if (timeStep > 0) lastTimeStep = timeStep;
            if (BodyMove is not null)
            {
                var events = BodyEvents;
                if (parallelEvents)
                {
                    int minRange = Math.Max(events.moveCount / Parallelism.MaxWorkerCount, 1);
                    tasks[0] = Parallelism.DefaultEnqueue(bodyMoveTaskCallbackPointer, events.moveCount, minRange, (nint)events.moveEvents, 0);
                }
                else
                    foreach (BodyMoveEvent e in events.MoveEvents)
                        if (e.Body.Valid)
                            BodyMove(in e);
            }
        }
        if (SensorBeginTouch is not null || SensorEndTouch is not null)
        {
            SensorEvents sensorEvents = SensorEvents;
            if (SensorBeginTouch is not null)
                if (parallelEvents)
                {
                    int minRange = Math.Max(sensorEvents.beginCount / Parallelism.MaxWorkerCount, 1);
                    tasks[1] = Parallelism.DefaultEnqueue(sensorBeginTouchTaskCallbackPointer, sensorEvents.beginCount, minRange, (nint)sensorEvents.beginEvents, 0);
                }
                else
                    foreach (SensorBeginTouchEvent e in sensorEvents.BeginEvents)
                        if (e.SensorShape.Valid && e.VisitorShape.Valid)
                        {
                            SensorBeginTouch.Invoke(in e);
                        }
            if (SensorEndTouch is not null)
                if (parallelEvents)
                {
                    int minRange = Math.Max(sensorEvents.endCount / Parallelism.MaxWorkerCount, 1);
                    tasks[2] = Parallelism.DefaultEnqueue(sensorEndTouchTaskCallbackPointer, sensorEvents.endCount, minRange, (nint)sensorEvents.endEvents, 0);
                }
                else
                    foreach (SensorEndTouchEvent e in sensorEvents.EndEvents)
                        if (e.SensorShape.Valid && e.VisitorShape.Valid)
                            SensorEndTouch.Invoke(in e);
        }

        if (ContactBeginTouch is not null || ContactEndTouch is not null || ContactHit is not null)
        {
            ContactEvents contactEvents = b2World_GetContactEvents(id);
            if (ContactBeginTouch is not null)
                if (parallelEvents)
                {
                    int minRange = Math.Max(contactEvents.beginCount / Parallelism.MaxWorkerCount, 1);
                    tasks[3] = Parallelism.DefaultEnqueue(contactBeginTouchTaskCallbackPointer, contactEvents.beginCount, minRange, (nint)contactEvents.beginEvents, 0);
                }
                else
                    foreach (ContactBeginTouchEvent e in contactEvents.BeginEvents)
                    {
                        if (e.ShapeA.Valid && e.ShapeB.Valid) ContactBeginTouch.Invoke(in e);
                    }
            if (ContactEndTouch is not null)
                if (parallelEvents)
                {
                    int minRange = Math.Max(contactEvents.endCount / Parallelism.MaxWorkerCount, 1);
                    tasks[4] = Parallelism.DefaultEnqueue(contactEndTouchTaskCallbackPointer, contactEvents.endCount, minRange, (nint)contactEvents.endEvents, 0);
                }
                else
                    foreach (ContactEndTouchEvent e in contactEvents.EndEvents)
                        if (e.ShapeA.Valid && e.ShapeB.Valid)
                            ContactEndTouch.Invoke(in e);
            if (ContactHit is not null)
                if (parallelEvents)
                {
                    int minRange = Math.Max(contactEvents.hitCount / Parallelism.MaxWorkerCount, 1);
                    tasks[5] = Parallelism.DefaultEnqueue(contactHitTaskCallbackPointer, contactEvents.hitCount, minRange, (nint)contactEvents.hitEvents, 0);
                }
                else
                    foreach (ContactHitEvent e in contactEvents.HitEvents)
                        if (e.ShapeA.Valid && e.ShapeB.Valid)
                            ContactHit.Invoke(in e);
        }
        
        foreach (nint t in tasks)
            if (t != 0)
                Parallelism.DefaultFinish(t, 0);
    }

    /// <summary>
    /// Call this to draw shapes and other debug draw data
    /// </summary>
    /// <param name="draw">The debug draw implementation</param>
    public void Draw(DebugDraw draw)
    {
        var native = draw.BuildNative(lastTimeStep);
        b2World_Draw(id, ref native);
        draw.DrawLegacyImpulses(this);
        GC.KeepAlive(draw);
    }

    /// <summary>
    /// Get this world's body events for the current time step.
    /// </summary>
    /// <remarks>
    /// <para>The event data is transient.</para>
    /// <para>Do not store a reference to this data.</para>
    /// </remarks>
    public BodyEvents BodyEvents => Valid ? b2World_GetBodyEvents(id) : throw new InvalidOperationException("World is not valid");

    /// <summary>
    /// Get sensor events for the current time step.
    /// </summary>
    /// <remarks>
    /// <para>The event data is transient.</para>
    /// <para>Do not store a reference to this data.</para>
    /// </remarks>
    public SensorEvents SensorEvents => Valid ? b2World_GetSensorEvents(id) : throw new InvalidOperationException("World is not valid");

    /// <summary>
    /// Get contact events for the current time step.
    /// </summary>
    /// <remarks>
    /// <para>The event data is transient.</para>
    /// <para>Do not store a reference to this data.</para>
    /// </remarks>
    public ContactEvents ContactEvents => Valid ? b2World_GetContactEvents(id) : throw new InvalidOperationException("World is not valid");

    /// <summary>
    /// Is body sleeping enabled?
    /// </summary>
    /// <remarks>
    /// <para>Enable/disable sleep. If your application does not need sleeping, you can gain some performance by disabling sleep completely at the world level.</para>
    /// <para>See: <see cref="WorldDef"/></para>
    /// </remarks>
    public bool SleepingEnabled
    {
        get => Valid ? b2World_IsSleepingEnabled(id) != 0 : throw new InvalidOperationException("World is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("World is not valid");
            b2World_EnableSleeping(id, value ? (byte)1 : (byte)0);
        }
    }

    /// <summary>
    /// Is continuous collision enabled?
    /// </summary>
    /// <remarks>
    /// <para>Enable/disable continuous collision between dynamic and static bodies. Generally you should keep continuous collision enabled to prevent fast moving objects from going through static objects. The performance gain from disabling continuous collision is minor.</para>
    /// <para>See: <see cref="WorldDef"/></para>
    /// </remarks>
    public bool ContinuousEnabled
    {
        get => Valid ? b2World_IsContinuousEnabled(id) != 0 : throw new InvalidOperationException("World is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("World is not valid");
            b2World_EnableContinuous(id, value ? (byte)1 : (byte)0);
        }
    }

    /// <summary>
    /// The restitution speed threshold.
    /// </summary>
    /// <remarks>
    /// <para>Usually in meters per second.</para>
    /// <para>Adjust the restitution threshold. It is recommended not to make this value very small because it will prevent bodies from sleeping.</para>
    /// <para>See: <see cref="WorldDef"/></para>
    /// </remarks>
    public float RestitutionThreshold
    {
        get => Valid ? b2World_GetRestitutionThreshold(id) : throw new InvalidOperationException("World is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("World is not valid");
            b2World_SetRestitutionThreshold(id, value);
        }
    }

    /// <summary>
    /// The hit event speed threshold.
    /// </summary>
    /// <remarks>
    /// <para>Usually in meters per second.</para>
    /// <para>Adjust the hit event threshold. This controls the collision speed needed to generate a <see cref="ContactHitEvent"/>.</para>
    /// <para>See: <see cref="WorldDef.HitEventThreshold"/></para>
    /// </remarks>
    public float HitEventThreshold
    {
        get => Valid ? b2World_GetHitEventThreshold(id) : throw new InvalidOperationException("World is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("World is not valid");
            b2World_SetHitEventThreshold(id, value);
        }
    }

    internal static ConcurrentDictionary<WorldId, World> worlds = new(WorldId.DefaultEqualityComparer);

    internal static World GetWorld(WorldId world)
    {
        if (b2World_IsValid(world) == 0) throw new InvalidOperationException("World is not valid");
        if (!worlds.TryGetValue(world, out var w))
            throw new InvalidOperationException("World not found");
        return w;
    }

    private static unsafe bool CustomFilterThunk<TContext>(Shape shapeA, Shape shapeB, nint context) where TContext : class
    {
        var contextBuffer = (nint*)context;
        TContext contextObj = (TContext)GCHandle.FromIntPtr(contextBuffer[0]).Target!;
        var callback = (CustomFilterCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(shapeA, shapeB, contextObj);
    }

    private static unsafe bool CustomFilterRefThunk<TContext>(Shape shapeA, Shape shapeB, nint context) where TContext : unmanaged
    {
        var contextBuffer = (nint*)context;
        ref TContext contextObj = ref *(TContext*)contextBuffer[0];
        var callback = (CustomFilterRefCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(shapeA, shapeB, ref contextObj);
    }

    /// <summary>
    /// Register the custom filter callback.
    /// </summary>
    /// <remarks>
    /// <para>This is optional.</para>
    /// </remarks>
    /// <param name="callback">The custom filter callback function</param>
    /// <param name="context">The context to be passed to the callback</param>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    [Obsolete("Use SetCustomFilter and set ShapeDef.EnableCustomFiltering before creating participating shapes. Box2D 3.2 no longer filters every shape globally.", true)]
    public void SetCustomFilterCallback<TContext>(CustomFilterCallback<TContext> callback, TContext context) where TContext : class
    {
        throw new NotSupportedException("Use SetCustomFilter and set ShapeDef.EnableCustomFiltering before creating participating shapes. Box2D 3.2 no longer filters every shape globally.");
    }

    /// <summary>
    /// Register the custom filter callback.
    /// </summary>
    /// <remarks>
    /// <para>This is optional.</para>
    /// <para>The custom filter callback function The context to be passed to the callback</para>
    /// <para>Use <see cref="SetCustomFilter(CustomFilterCallback)"/> and set <see cref="ShapeDef.EnableCustomFiltering"/> before creating participating shapes. Box2D 3.2 no longer filters every shape globally.</para>
    /// </remarks>
    /// <param name="callback">The custom filter callback function</param>
    /// <param name="context">The context to be passed to the callback</param>
    /// <exception cref="NotSupportedException">The original native operation is unavailable.</exception>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    [Obsolete("Use SetCustomFilter and set ShapeDef.EnableCustomFiltering before creating participating shapes. Box2D 3.2 no longer filters every shape globally.", true)]
    public void SetCustomFilterCallback<TContext>(CustomFilterRefCallback<TContext> callback, ref TContext context) where TContext : unmanaged
    {
        throw new NotSupportedException("Use SetCustomFilter and set ShapeDef.EnableCustomFiltering before creating participating shapes. Box2D 3.2 no longer filters every shape globally.");
    }

    /// <summary>
    /// Register the custom filter callback.
    /// </summary>
    /// <remarks>
    /// <para>This is optional.</para>
    /// </remarks>
    /// <param name="callback">The custom filter callback function</param>
    /// <param name="context">The context to be passed to the callback</param>
    [Obsolete("Use SetCustomFilter and set ShapeDef.EnableCustomFiltering before creating participating shapes. Box2D 3.2 no longer filters every shape globally.", true)]
    public void SetCustomFilterCallback(CustomFilterNintCallback callback, nint context)
    {
        throw new NotSupportedException("Use SetCustomFilter and set ShapeDef.EnableCustomFiltering before creating participating shapes. Box2D 3.2 no longer filters every shape globally.");
    }

    private static bool CustomFilterThunk(Shape shapeA, Shape shapeB, nint context)
    {
        var callback = (CustomFilterCallback)GCHandle.FromIntPtr(context).Target!;
        return callback(shapeA, shapeB);
    }

    /// <summary>
    /// Register the custom filter callback.
    /// </summary>
    /// <remarks>
    /// <para>This is optional.</para>
    /// </remarks>
    /// <param name="nintCallback">The custom filter callback function</param>
    [Obsolete("Use SetCustomFilter and set ShapeDef.EnableCustomFiltering before creating participating shapes. Box2D 3.2 no longer filters every shape globally.", true)]
    public void SetCustomFilterCallback(CustomFilterCallback nintCallback)
    {
        throw new NotSupportedException("Use SetCustomFilter and set ShapeDef.EnableCustomFiltering before creating participating shapes. Box2D 3.2 no longer filters every shape globally.");
    }

    private static unsafe bool PreSolveCallbackThunk<TContext>(Shape shapeA, Shape shapeB, nint manifold, nint context) where TContext : class
    {
        var contextBuffer = (nint*)context;
        TContext contextObj = (TContext)GCHandle.FromIntPtr(contextBuffer[0]).Target!;
        var callback = (PreSolveCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(shapeA, shapeB, *(Manifold*)manifold, contextObj);
    }

    private static unsafe bool PreSolveCallbackRefThunk<TContext>(Shape shapeA, Shape shapeB, nint manifold, nint context) where TContext : unmanaged
    {
        var contextBuffer = (nint*)context;
        ref TContext contextObj = ref *(TContext*)contextBuffer[0];
        var callback = (PreSolveRefCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(shapeA, shapeB, *(Manifold*)manifold, ref contextObj);
    }

    /// <summary>
    /// Register the pre-solve callback.
    /// </summary>
    /// <remarks>
    /// <para>This is optional.</para>
    /// </remarks>
    /// <param name="callback">The pre-solve callback function</param>
    /// <param name="context">The context</param>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    [Obsolete("Use SetPreSolveCallbacks. Box2D 3.2 separates writable pre-solve manifolds from continuous-collision filtering.", true)]
    public void SetPreSolveCallback<TContext>(PreSolveCallback<TContext> callback, TContext context) where TContext : class
    {
        throw new NotSupportedException("Use SetPreSolveCallbacks. Box2D 3.2 separates writable pre-solve manifolds from continuous-collision filtering.");
    }

    /// <summary>
    /// Register the pre-solve callback.
    /// </summary>
    /// <remarks>
    /// <para>This is optional.</para>
    /// <para>The pre-solve callback function The context</para>
    /// <para>Use <see cref="SetPreSolveCallbacks(PreSolveManifoldCallback, PreContinuousCollisionCallback)"/>. Box2D 3.2 separates writable pre-solve manifolds from continuous-collision filtering.</para>
    /// </remarks>
    /// <param name="callback">The pre-solve callback function</param>
    /// <param name="context">The context</param>
    /// <exception cref="NotSupportedException">The original native operation is unavailable.</exception>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    [Obsolete("Use SetPreSolveCallbacks. Box2D 3.2 separates writable pre-solve manifolds from continuous-collision filtering.", true)]
    public void SetPreSolveCallback<TContext>(PreSolveRefCallback<TContext> callback, ref TContext context) where TContext : unmanaged
    {
        throw new NotSupportedException("Use SetPreSolveCallbacks. Box2D 3.2 separates writable pre-solve manifolds from continuous-collision filtering.");
    }

    private static unsafe bool PreSolveCallbackThunk(Shape shapeA, Shape shapeB, nint manifold, nint context)
    {
        var callback = (PreSolveCallback)GCHandle.FromIntPtr(context).Target!;
        return callback(shapeA, shapeB, *(Manifold*)manifold);
    }

    /// <summary>
    /// Register the pre-solve callback.
    /// </summary>
    /// <remarks>
    /// <para>This is optional.</para>
    /// </remarks>
    /// <param name="callback">The pre-solve callback function</param>
    [Obsolete("Use SetPreSolveCallbacks. Box2D 3.2 separates writable pre-solve manifolds from continuous-collision filtering.", true)]
    public void SetPreSolveCallback(PreSolveCallback callback)
    {
        throw new NotSupportedException("Use SetPreSolveCallbacks. Box2D 3.2 separates writable pre-solve manifolds from continuous-collision filtering.");
    }

    /// <summary>
    /// Register the pre-solve callback.
    /// </summary>
    /// <remarks>
    /// <para>This is optional.</para>
    /// </remarks>
    /// <param name="callback">The pre-solve callback function</param>
    /// <param name="context">The context</param>
    [Obsolete("Use SetPreSolveCallbacks. Box2D 3.2 separates writable pre-solve manifolds from continuous-collision filtering.", true)]
    public void SetPreSolveCallback(PreSolveNintCallback callback, nint context)
    {
        throw new NotSupportedException("Use SetPreSolveCallbacks. Box2D 3.2 separates writable pre-solve manifolds from continuous-collision filtering.");
    }

    /// <summary>
    /// Get the gravity vector
    /// </summary>
    /// <remarks>
    /// <para>Set the gravity vector for the entire world. Box2D has no concept of an up direction and this is left as a decision for the application. Usually in m/s^2.</para>
    /// <para>See: <see cref="WorldDef"/></para>
    /// </remarks>
    public Vec2 Gravity
    {
        get => Valid ? b2World_GetGravity(id) : throw new InvalidOperationException("World is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("World is not valid");
            b2World_SetGravity(id, value);
        }
    }

    /// <summary>
    /// Apply a radial explosion
    /// </summary>
    /// <remarks>
    /// <para>Explosions are modeled as a force, not as a collision event</para>
    /// </remarks>
    /// <param name="explosionDef">The explosion definition</param>
    public void Explode(in ExplosionDef explosionDef) => b2World_Explode(id, explosionDef);

    /// <summary>
    /// Adjust contact tuning parameters
    /// </summary>
    /// <remarks>
    /// <para>Note: Advanced feature</para>
    /// </remarks>
    /// <param name="hertz">The contact stiffness (cycles per second)</param>
    /// <param name="dampingRatio">The contact bounciness with 1 being critical damping (non-dimensional)</param>
    /// <param name="pushSpeed">The maximum contact constraint push out speed (meters per second)</param>
    public void SetContactTuning(float hertz, float dampingRatio, float pushSpeed) =>
        b2World_SetContactTuning(id, hertz, dampingRatio, pushSpeed);

    /// <summary>
    /// Get the maximum linear speed.
    /// </summary>
    /// <remarks>
    /// <para>Usually in m/s.</para>
    /// <para>Use <see cref="MaxLinearSpeed"/> instead.</para>
    /// </remarks>
    [Obsolete("Use MaxLinearSpeed instead.", false)]
    public float MaximumLinearSpeed
    {
        get => Valid ? b2World_GetMaxLinearSpeed(id) : throw new InvalidOperationException("World is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("World is not valid");
            b2World_SetMaxLinearSpeed(id, value);
        }
    }

    /// <summary>
    /// Is constraint warm starting enabled?
    /// </summary>
    /// <remarks>
    /// <para>Enable/disable constraint warm starting. Advanced feature for testing. Disabling warm starting greatly reduces stability and provides no performance gain.</para>
    /// </remarks>
    public bool WarmStartingEnabled
    {
        get => Valid ? b2World_IsWarmStartingEnabled(id) != 0 : throw new InvalidOperationException("World is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("World is not valid");
            b2World_EnableWarmStarting(id, value ? (byte)1 : (byte)0);
        }
    }

    /// <summary>
    /// Get the number of awake bodies.
    /// </summary>
    public int AwakeBodyCount => Valid ? b2World_GetAwakeBodyCount(id) : throw new InvalidOperationException("World is not valid");

    /// <summary>
    /// Get this world's current performance profile.
    /// </summary>
    public Profile Profile => Valid ? b2World_GetProfile(id) : throw new InvalidOperationException("World is not valid");

    /// <summary>
    /// Get simulation counts, allocation usage, broad-phase heights, and constraint-graph color counts for this
    /// world.
    /// </summary>
    /// <remarks>
    /// <para>The returned value is a snapshot; spans exposed by it must not outlive that counters value.</para>
    /// </remarks>
    public Counters Counters => ReadCounters(id);

    /// <summary>
    /// Application-defined managed data associated with this world.
    /// </summary>
    /// <remarks>
    /// <para>The binding stores a managed handle in native user data. Assign null to clear it. Do not replace that native pointer outside the binding or treat it as an ordinary unmanaged context.</para>
    /// </remarks>
    public object? UserData
    {
        get => Valid ? GetObjectAtPointer(b2World_GetUserData, id) : throw new InvalidOperationException("World is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("World is not valid");
            SetObjectAtPointer(b2World_GetUserData, b2World_SetUserData, id, value);
        }
    }

    /// <summary>
    /// Register a legacy friction mixing callback.
    /// </summary>
    /// <remarks>
    /// <para>The adapter passes only the low signed 32 bits of each native 64-bit material identifier. Prefer the corresponding mixing callback registration for the full identifiers.</para>
    /// <para>The callback is retained by the world, must be thread-safe, and must not modify the world or application state.</para>
    /// </remarks>
    /// <param name="callback">Legacy callback returning the mixed coefficient.</param>
    [Obsolete("Use SetFrictionMixingCallback with 64-bit material identifiers.", false)]
    public void SetFrictionCallback(FrictionCallback callback) => SetFrictionMixingCallback((a, ia, b, ib) => callback(a, unchecked((int)ia), b, unchecked((int)ib)));

    /// <summary>
    /// Set the friction callback.
    /// </summary>
    /// <remarks>
    /// <para>Passing NULL resets to default.</para>
    /// </remarks>
    /// <param name="callback">Callback invoked for each query result.</param>
    public void SetFrictionMixingCallback(FrictionMixingCallback callback)
    {
        frictionMixingRoot = callback;
        b2World_SetFrictionCallback(id, callback);
    }

    /// <summary>
    /// Register a legacy restitution mixing callback.
    /// </summary>
    /// <remarks>
    /// <para>The adapter passes only the low signed 32 bits of each native 64-bit material identifier. Prefer the corresponding mixing callback registration for the full identifiers.</para>
    /// <para>The callback is retained by the world, must be thread-safe, and must not modify the world or application state.</para>
    /// </remarks>
    /// <param name="callback">Legacy callback returning the mixed coefficient.</param>
    [Obsolete("Use SetRestitutionMixingCallback with 64-bit material identifiers.", false)]
    public void SetRestitutionCallback(RestitutionCallback callback) => SetRestitutionMixingCallback((a, ia, b, ib) => callback(a, unchecked((int)ia), b, unchecked((int)ib)));

    /// <summary>
    /// Set the restitution callback.
    /// </summary>
    /// <remarks>
    /// <para>Passing NULL resets to default.</para>
    /// </remarks>
    /// <param name="callback">Callback invoked for each query result.</param>
    public void SetRestitutionMixingCallback(RestitutionMixingCallback callback)
    {
        restitutionMixingRoot = callback;
        b2World_SetRestitutionCallback(id, callback);
    }

    /// <summary>
    /// Dump memory stats to box2d_memory.txt
    /// </summary>
    public void DumpMemoryStats() => b2World_DumpMemoryStats(id);

    /// <summary>
    /// Create a rigid body given a definition.
    /// </summary>
    /// <remarks>
    /// <para>No reference to the definition is retained.</para>
    /// <example><code>Body body = CreateBody(new BodyDef());</code></example>
    /// <para>Warning: This function is locked during callbacks.</para>
    /// </remarks>
    /// <param name="def">The body definition</param>
    /// <returns>The body</returns>
    public Body CreateBody(BodyDef def)
    {
        Body body = b2CreateBody(id, def._internal);
        if (!body.Valid)
            return default;
        bodies.Add(body);
        return body;
    }

    /// <summary>
    /// Create a distance joint between the two bodies in the definition.
    /// </summary>
    /// <remarks>
    /// <para>The definition is copied by Box2D during creation. Configure the bodies and local joint frames before calling this method.</para>
    /// </remarks>
    /// <param name="def">Joint definition initialized with the appropriate Box2D defaults.</param>
    /// <returns>The created joint.</returns>
    public DistanceJoint CreateJoint(DistanceJointDef def) => new(b2CreateDistanceJoint(id, def._internal));

    /// <summary>
    /// Create a motor joint controlling relative velocity and/or transform.
    /// </summary>
    /// <remarks>
    /// <para>Zero velocity can model top-down friction.</para>
    /// <para>The definition is copied by Box2D during creation. Configure the bodies and local joint frames before calling this method.</para>
    /// </remarks>
    /// <param name="def">Joint definition initialized with the appropriate Box2D defaults.</param>
    /// <returns>The created joint.</returns>
    public MotorJoint CreateJoint(MotorJointDef def) => new(b2CreateMotorJoint(id, def.Native));

    /// <summary>
    /// Creates a mouse joint The mouse joint definition The mouse joint
    /// </summary>
    /// <remarks>
    /// <para>Mouse joints were removed. Use <see cref="CreateJoint(MotorJointDef)"/>(<see cref="MotorJointDef.Create"/>()) with linear spring settings.</para>
    /// </remarks>
    /// <param name="def">The mouse joint definition</param>
    [Obsolete("Mouse joints were removed. Use CreateJoint(MotorJointDef.Create()) with linear spring settings.", true)]
    public MouseJoint CreateJoint(MouseJointDef def) => new(b2CreateMouseJoint(id, def._internal));

    /// <summary>
    /// Create a filter joint that disables collision between two bodies and keeps them in the same simulation
    /// island.
    /// </summary>
    /// <remarks>
    /// <para>The definition is copied by Box2D during creation. Configure the bodies and local joint frames before calling this method.</para>
    /// </remarks>
    /// <param name="def">Joint definition initialized with the appropriate Box2D defaults.</param>
    /// <returns>The created joint.</returns>
    public Joint CreateJoint(FilterJointDef def) => new(b2CreateFilterJoint(id, def._internal));

    /// <summary>
    /// Create a prismatic joint between the two bodies in the definition.
    /// </summary>
    /// <remarks>
    /// <para>The definition is copied by Box2D during creation. Configure the bodies and local joint frames before calling this method.</para>
    /// </remarks>
    /// <param name="def">Joint definition initialized with the appropriate Box2D defaults.</param>
    /// <returns>The created joint.</returns>
    public PrismaticJoint CreateJoint(PrismaticJointDef def) => new(b2CreatePrismaticJoint(id, def.Native));

    /// <summary>
    /// Create a revolute joint between the two bodies in the definition.
    /// </summary>
    /// <remarks>
    /// <para>The definition is copied by Box2D during creation. Configure the bodies and local joint frames before calling this method.</para>
    /// </remarks>
    /// <param name="def">Joint definition initialized with the appropriate Box2D defaults.</param>
    /// <returns>The created joint.</returns>
    public RevoluteJoint CreateJoint(RevoluteJointDef def) => new(b2CreateRevoluteJoint(id, def.Native));

    /// <summary>
    /// Create a weld joint between the two bodies in the definition.
    /// </summary>
    /// <remarks>
    /// <para>The definition is copied by Box2D during creation. Configure the bodies and local joint frames before calling this method.</para>
    /// </remarks>
    /// <param name="def">Joint definition initialized with the appropriate Box2D defaults.</param>
    /// <returns>The created joint.</returns>
    public WeldJoint CreateJoint(WeldJointDef def) => new(b2CreateWeldJoint(id, def.Native));

    /// <summary>
    /// Create a wheel joint between the two bodies in the definition.
    /// </summary>
    /// <remarks>
    /// <para>The definition is copied by Box2D during creation. Configure the bodies and local joint frames before calling this method.</para>
    /// </remarks>
    /// <param name="def">Joint definition initialized with the appropriate Box2D defaults.</param>
    /// <returns>The created joint.</returns>
    public WheelJoint CreateJoint(WheelJointDef def) => new(b2CreateWheelJoint(id, def.Native));

    /// <summary>
    /// Returns a string representation of this world
    /// </summary>
    public override string ToString() => $"World: {id.index1}:{id.generation}";

    /// <summary>
    /// Gets the bodies in this world
    /// </summary>
    public IEnumerable<Body> Bodies => Valid ? bodies.Items : throw new InvalidOperationException("World is not valid");
    /// <summary>
    /// Get the number of iterations used by the restitution solver.
    /// </summary>
    /// <remarks>
    /// <para>See: B2_MAX_RESTITUTION_ITERATIONS</para>
    /// </remarks>
    public int RestitutionIterations { get => b2World_GetRestitutionIterations(id); set => b2World_SetRestitutionIterations(id, value); }
    /// <summary>
    /// Whether the restitution solver propagates restitution through the full contact graph.
    /// </summary>
    /// <remarks>
    /// <para>This experimental option is expensive.</para>
    /// </remarks>
    public bool RestitutionPropagationEnabled { get => b2World_IsRestitutionPropagationEnabled(id) != 0; set => b2World_EnableRestitutionPropagation(id, value ? (byte)1 : (byte)0); }
    /// <summary>
    /// Get the contact point recycling distance.
    /// </summary>
    /// <remarks>
    /// <para>Usually in meters.</para>
    /// <para>Setting this to zero disables contact point recycling.</para>
    /// </remarks>
    public float ContactRecycleDistance { get => b2World_GetContactRecycleDistance(id); set => b2World_SetContactRecycleDistance(id, value); }
    /// <summary>
    /// Get the worker count.
    /// </summary>
    /// <remarks>
    /// <para>Must be in the range [1, B2_MAX_WORKERS]</para>
    /// </remarks>
    public int WorkerCount { get => b2World_GetWorkerCount(id); set => b2World_SetWorkerCount(id, value); }
    /// <summary>
    /// Get this world's bounds based on the union of all shape bounds.
    /// </summary>
    public AABB Bounds => b2World_GetBounds(id);
    /// <summary>
    /// Peak storage capacities observed by this world.
    /// </summary>
    /// <remarks>
    /// <para>Use these counts to initialize <see cref="WorldDef.Capacity"/> for a similar simulation and reduce runtime allocations and copies. They are capacity hints, not hard simulation limits.</para>
    /// </remarks>
    public Capacity MaxCapacity => b2World_GetMaxCapacity(id);
    /// <summary>
    /// Compute a hash of the simulation state.
    /// </summary>
    /// <remarks>
    /// <para>Use this to detect desyncs, for example in rollback resimulation.</para>
    /// </remarks>
    public ulong StateHash => b2World_GetStateHash(id);
    private PreContinuousCallback? continuousRoot;
    /// <summary>
    /// Register independent discrete pre-solve and continuous-collision callbacks.
    /// </summary>
    /// <remarks>
    /// <para>Callbacks must be thread-safe, may run on worker threads, and must not modify the world. They run only for awake dynamic bodies with pre-solve events enabled, and are not called for sensors.</para>
    /// <para>The managed binding retains the delegates while registered. A manifold reference or pointer must not escape its callback. The continuous callback defaults to null.</para>
    /// </remarks>
    /// <param name="preSolve">Optional discrete pre-solve callback, or null to unregister it. The manifold pointer is valid only during the callback; its impulses are not reliable. Set the point count to zero to disable collision.</param>
    /// <param name="preContinuous">Optional continuous-collision callback. Return false to reject the time-of-impact event. Only point and normal are supplied because a manifold may not exist or may be stale.</param>
    /// <param name="context">Application-owned native context passed to both callbacks; defaults to zero.</param>
    public void SetPreSolveCallbacks(PreSolveCallback32? preSolve, PreContinuousCallback? preContinuous = null, nint context = 0)
    {
        preSolveRoot = preSolve; continuousRoot = preContinuous;
        b2World_SetPreSolveCallback(id, preSolve, preContinuous, context);
    }
    /// <summary>
    /// Create a joint that drives a dynamic character mover using independent x- and y-velocity commands
    /// without controlling rotation.
    /// </summary>
    /// <remarks>
    /// <para>The definition is copied by Box2D during creation. Configure the bodies and local joint frames before calling this method.</para>
    /// </remarks>
    /// <param name="definition">Joint definition initialized with the appropriate Box2D defaults.</param>
    /// <returns>The created joint.</returns>
    public MoverJoint CreateJoint(MoverJointDef definition) => new(b2CreateMoverJoint(id, definition._internal));
    /// <summary>
    /// Create a spring-like pogo joint that controls support along a contact normal.
    /// </summary>
    /// <remarks>
    /// <para>The definition is copied by Box2D during creation. Configure the bodies and local joint frames before calling this method.</para>
    /// </remarks>
    /// <param name="definition">Joint definition initialized with the appropriate Box2D defaults.</param>
    /// <returns>The created joint.</returns>
    public PogoJoint CreateJoint(PogoJointDef definition) => new(b2CreatePogoJoint(id, definition._internal));
    private CustomFilterNintCallback? customFilterRoot;
    /// <summary>
    /// Register an optional custom filter for candidate contacts between opted-in shapes.
    /// </summary>
    /// <remarks>
    /// <para>Only pairs where at least one shape enabled custom filtering invoke this callback. Enable <see cref="ShapeDef.EnableCustomFiltering"/> before creating the shapes.</para>
    /// <para>The callback must be thread-safe and must not modify the world or application state. It may run for awake dynamic bodies and sensors.</para>
    /// <para>The managed binding retains the callback while registered.</para>
    /// </remarks>
    /// <param name="callback">Filter invoked when a candidate contact pair is considered. Return false to disable collision.</param>
    public void SetCustomFilter(CustomFilterCallback callback)
    {
        customFilterRoot = (a, b, _) => callback(a, b);
        b2World_SetCustomFilterCallback(id, customFilterRoot, 0);
    }
    /// <summary>
    /// Register an optional custom filter for candidate contacts between opted-in shapes.
    /// </summary>
    /// <remarks>
    /// <para>Only pairs where at least one shape enabled custom filtering invoke this callback. Enable <see cref="ShapeDef.EnableCustomFiltering"/> before creating the shapes.</para>
    /// <para>The callback must be thread-safe and must not modify the world or application state. It may run for awake dynamic bodies and sensors.</para>
    /// <para>The managed binding retains the callback while registered.</para>
    /// <para>The managed context is retained by the registered callback.</para>
    /// </remarks>
    /// <param name="callback">Filter invoked when a candidate contact pair is considered. Return false to disable collision.</param>
    /// <param name="context">Application context supplied on every callback invocation.</param>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public void SetCustomFilter<TContext>(CustomFilterCallback<TContext> callback, TContext context) where TContext : class
    {
        customFilterRoot = (a, b, _) => callback(a, b, context);
        b2World_SetCustomFilterCallback(id, customFilterRoot, 0);
    }
    /// <summary>
    /// Register an optional custom filter for candidate contacts between opted-in shapes.
    /// </summary>
    /// <remarks>
    /// <para>Only pairs where at least one shape enabled custom filtering invoke this callback. Enable <see cref="ShapeDef.EnableCustomFiltering"/> before creating the shapes.</para>
    /// <para>The callback must be thread-safe and must not modify the world or application state. It may run for awake dynamic bodies and sensors.</para>
    /// <para>The managed binding retains the callback while registered.</para>
    /// <para>The native context is application-owned and must remain valid until the callback is replaced or the world is destroyed.</para>
    /// </remarks>
    /// <param name="callback">Filter invoked when a candidate contact pair is considered. Return false to disable collision.</param>
    /// <param name="context">Application context supplied on every callback invocation.</param>
    public void SetCustomFilter(CustomFilterNintCallback callback, nint context)
    {
        customFilterRoot = callback;
        b2World_SetCustomFilterCallback(id, callback, context);
    }
    /// <summary>
    /// Register independent discrete pre-solve and continuous-collision callbacks.
    /// </summary>
    /// <remarks>
    /// <para>Callbacks must be thread-safe, may run on worker threads, and must not modify the world. They run only for awake dynamic bodies with pre-solve events enabled, and are not called for sensors.</para>
    /// <para>The managed binding retains the delegates while registered. A manifold reference or pointer must not escape its callback. The continuous callback defaults to null.</para>
    /// </remarks>
    /// <param name="preSolve">Discrete-contact callback invoked after a manifold update and before constraint solving. Set <see cref="Manifold.PointCount"/> to zero to disable the contact. Supplied impulses are not reliable.</param>
    /// <param name="preContinuous">Optional continuous-collision callback. Return false to reject the time-of-impact event. Only point and normal are supplied because a manifold may not exist or may be stale.</param>
    public unsafe void SetPreSolveCallbacks(PreSolveManifoldCallback preSolve, PreContinuousCollisionCallback? preContinuous = null)
    {
        preSolveRoot = (a, b, manifold, _) =>
        {
            preSolve(a, b, ref *(Manifold*)manifold);
        };
        continuousRoot = preContinuous == null ? null : (a, b, point, normal, _) => preContinuous(a, b, point, normal);
        b2World_SetPreSolveCallback(id, preSolveRoot, continuousRoot, 0);
    }
    /// <summary>
    /// The maximum linear speed.
    /// </summary>
    /// <remarks>
    /// <para>Usually in m/s.</para>
    /// </remarks>
    public float MaxLinearSpeed
    {
        get => Valid ? b2World_GetMaxLinearSpeed(id) : throw new InvalidOperationException("World is not valid");
        set
        {
            if (!Valid)
                throw new InvalidOperationException("World is not valid");
            b2World_SetMaxLinearSpeed(id, value);
        }
    }
    /// <summary>
    /// Get this world's joint events for the current time step.
    /// </summary>
    /// <remarks>
    /// <para>The event data is transient.</para>
    /// <para>Do not store a reference to this data.</para>
    /// </remarks>
    public JointEvents JointEvents => b2World_GetJointEvents(id);
}
