using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Performance profile for the most recent world step, with all timings in milliseconds.
/// </summary>
[StructLayout(LayoutKind.Explicit)]
public readonly ref struct Profile
{
    /// <summary>
    /// Total time for the entire physics step <see cref="World.Step"/>.
    /// </summary>
    [FieldOffset(0)]
    public readonly float Step;

    /// <summary>
    /// Time spent finding and buffering overlapping pairs in the broad-phase.
    /// </summary>
    [FieldOffset(4)]
    public readonly float Pairs;

    /// <summary>
    /// Time spent performing narrow-phase collision detection for all contact pairs.
    /// </summary>
    [FieldOffset(8)]
    public readonly float Collide;

    /// <summary>
    /// Total time solving all velocity and position constraints.
    /// </summary>
    [FieldOffset(12)]
    public readonly float Solve;

    /// <summary>
    /// Time spent preparing the constraint solver, in milliseconds for the most recent world step.
    /// </summary>
    [FieldOffset(16)]
    public readonly float SolverSetup;
    /// <summary>Removed island merging phase.</summary>
    [Obsolete("This timing phase was removed. Use SolverSetup to measure the new solver phases.", true)]
    [FieldOffset(16)]
    public readonly float MergeIslands;

    /// <summary>
    /// Time spent solving constraints, in milliseconds for the most recent world step.
    /// </summary>
    [FieldOffset(20)]
    public readonly float Constraints;
    /// <summary>Removed stage preparation phase.</summary>
    [Obsolete("This timing phase was removed. Use Constraints to measure the new solver phases.", true)]
    [FieldOffset(20)]
    public readonly float PrepareStages;

    /// <summary>
    /// Time solving joint and contact constraints.
    /// </summary>
    [Obsolete("This timing is no longer available. Use Constraints.", true)]
    [FieldOffset(24)]
    public readonly float SolveConstraints;

    /// <summary>
    /// Time setting up constraint solver data (effective masses, biases).
    /// </summary>
    [FieldOffset(24)]
    public readonly float PrepareConstraints;

    /// <summary>
    /// Time integrating velocities for dynamic bodies.
    /// </summary>
    [FieldOffset(28)]
    public readonly float IntegrateVelocities;

    /// <summary>
    /// Time applying cached impulses to warm start the constraint solver.
    /// </summary>
    [FieldOffset(32)]
    public readonly float WarmStart;

    /// <summary>
    /// Time computing and applying impulses for velocity constraints.
    /// </summary>
    [FieldOffset(36)]
    public readonly float SolveImpulses;

    /// <summary>
    /// Time integrating body positions based on velocities.
    /// </summary>
    [FieldOffset(40)]
    public readonly float IntegratePositions;

    /// <summary>
    /// Time relaxing position constraints (position correction).
    /// </summary>
    [FieldOffset(44)]
    public readonly float RelaxImpulses;

    /// <summary>
    /// Time spent solving restitution, in milliseconds for the most recent world step.
    /// </summary>
    [FieldOffset(48)]
    public readonly float Restitution;
    /// <summary>Legacy name for restitution timing.</summary>
    [Obsolete("Use Restitution instead.", false)]
    [FieldOffset(48)]
    public readonly float ApplyRestitution;

    /// <summary>
    /// Time storing computed impulses for the next warm start.
    /// </summary>
    [FieldOffset(52)]
    public readonly float StoreImpulses;

    /// <summary>
    /// Time splitting simulation islands after solving.
    /// </summary>
    [FieldOffset(56)]
    public readonly float SplitIslands;

    /// <summary>
    /// Time updating body transform matrices for rendering.
    /// </summary>
    [FieldOffset(60)]
    public readonly float Transforms;

    /// <summary>
    /// Time spent processing sensor hit events, in milliseconds for the most recent world step.
    /// </summary>
    [FieldOffset(64)]
    public readonly float SensorHits;
    /// <summary>
    /// Time spent generating joint threshold events, in milliseconds for the most recent world step.
    /// </summary>
    [FieldOffset(68)]
    public readonly float JointEvents;
    /// <summary>Time collecting contact hit events.</summary>
    [FieldOffset(72)]
    public readonly float HitEvents;

    /// <summary>
    /// Time refitting the broad-phase spatial acceleration structures.
    /// </summary>
    [FieldOffset(76)]
    public readonly float Refit;

    /// <summary>
    /// Time spent handling continuous collision (bullet) queries.
    /// </summary>
    [FieldOffset(80)]
    public readonly float Bullets;

    /// <summary>
    /// Time spent putting bodies to sleep or waking them.
    /// </summary>
    [FieldOffset(84)]
    public readonly float SleepIslands;

    /// <summary>
    /// Time spent processing sensor-only fixtures (no collision resolution).
    /// </summary>
    [FieldOffset(88)]
    public readonly float Sensors;
}
