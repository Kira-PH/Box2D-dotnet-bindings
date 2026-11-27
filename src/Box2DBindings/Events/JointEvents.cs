using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>An awake joint exceeded a force or torque threshold.</summary>
[StructLayout(LayoutKind.Sequential)]
public readonly struct JointEvent
{
    internal readonly JointId JointId;
    private readonly nint userData;
    /// <summary>
    /// The awake joint whose force or torque exceeded its configured event threshold.
    /// </summary>
    /// <remarks>
    /// <para>The observed force and torque are not included in an event. Destroying the joint invalidates its identifier.</para>
    /// </remarks>
    public Joint Joint => Joint.GetJoint(JointId);
    /// <summary>
    /// Application-defined managed data associated with this joint.
    /// </summary>
    /// <remarks>
    /// <para>The binding stores a managed handle in native user data. Assign null to clear it. Do not replace that native pointer outside the binding or treat it as an ordinary unmanaged context.</para>
    /// </remarks>
    public object? UserData => GetObjectAtPointer(userData);
}

/// <summary>Transient joint events from the most recent time step.</summary>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct JointEvents
{
    private readonly JointEvent* events;
    private readonly int count;
    /// <summary>
    /// <see cref="Joint"/> threshold events buffered during the most recent completed world step.
    /// </summary>
    /// <remarks>
    /// <para>The native span is transient. Do not retain it across another step, joint destruction, or world mutation. <see cref="JointEvents.Events"/> report awake joints exceeding force and/or torque thresholds; measured forces and torques are omitted for efficiency.</para>
    /// </remarks>
    public ReadOnlySpan<JointEvent> Events => new(events, count);
}
