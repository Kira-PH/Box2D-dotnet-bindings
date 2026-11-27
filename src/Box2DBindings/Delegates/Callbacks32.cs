using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Execute one indivisible Box2D task on a worker thread.
/// </summary>
/// <remarks>
/// <para>Execute exactly once per enqueue and pass back the same taskContext pointer. The task context must remain valid until execution completes.</para>
/// </remarks>
/// <param name="taskContext">Opaque task context to pass unchanged to the native task.</param>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void TaskCallback32(nint taskContext);
/// <summary>
/// Schedule one native Box2D task on the application task system.
/// </summary>
/// <remarks>
/// <para>Execute the task exactly once with its original task context. Supply a matching <see cref="WorldDef.FinishTask"/> callback.</para>
/// </remarks>
/// <param name="task">Address of the native <see cref="TaskCallback32"/> function to execute exactly once.</param>
/// <param name="taskContext">Opaque task context to pass unchanged to the native task.</param>
/// <param name="userContext">Application-owned context passed through to the task scheduler.</param>
/// <returns>Zero if the task completed synchronously inside this callback; otherwise an application-owned task handle to be passed to <see cref="WorldDef.FinishTask"/>.</returns>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate nint EnqueueTaskCallback32(nint task, nint taskContext, nint userContext);
/// <summary>
/// Mix the two shapes' friction coefficients using full 64-bit material identifiers.
/// </summary>
/// <remarks>
/// <para>This callback must be thread-safe and must not modify the world or application state.</para>
/// <para>The default mixing rule is sqrt(frictionA * frictionB).</para>
/// </remarks>
/// <param name="frictionA">Non-dimensional friction coefficient of shape A.</param>
/// <param name="userMaterialA">All 64 bits of shape A's material identifier.</param>
/// <param name="frictionB">Non-dimensional friction coefficient of shape B.</param>
/// <param name="userMaterialB">All 64 bits of shape B's material identifier.</param>
/// <returns>The mixed, non-dimensional friction coefficient.</returns>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate float FrictionMixingCallback(float frictionA, ulong userMaterialA, float frictionB, ulong userMaterialB);
/// <summary>
/// Mix the two shapes' restitution coefficients using full 64-bit material identifiers.
/// </summary>
/// <remarks>
/// <para>This callback must be thread-safe and must not modify the world or application state.</para>
/// <para>The default mixing rule is max(restitutionA, restitutionB).</para>
/// </remarks>
/// <param name="restitutionA">Restitution coefficient of shape A.</param>
/// <param name="userMaterialA">All 64 bits of shape A's material identifier.</param>
/// <param name="restitutionB">Restitution coefficient of shape B.</param>
/// <param name="userMaterialB">All 64 bits of shape B's material identifier.</param>
/// <returns>The mixed, non-dimensional restitution coefficient.</returns>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate float RestitutionMixingCallback(float restitutionA, ulong userMaterialA, float restitutionB, ulong userMaterialB);

/// <summary>
/// Inspect or modify a discrete contact manifold after it is updated and before constraint solving.
/// </summary>
/// <remarks>
/// <para>Set <see cref="Manifold.PointCount"/> to zero to disable the contact. Supplied impulses are not reliable at this stage.</para>
/// <para>Called only for awake dynamic bodies with pre-solve events enabled; never for sensors. Must be thread-safe and must not modify the world. The manifold reference/pointer is valid only during the call.</para>
/// </remarks>
/// <param name="shapeA">First shape in the candidate contact.</param>
/// <param name="shapeB">Second shape in the candidate contact.</param>
/// <param name="manifold">Contact manifold valid only for this callback.</param>
/// <param name="context">Application context passed through from the registering/querying call.</param>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void PreSolveCallback32(Shape shapeA, Shape shapeB, nint manifold, nint context);
/// <summary>
/// Accept or reject a time-of-impact event during continuous collision detection.
/// </summary>
/// <remarks>
/// <para>Called only for awake dynamic bodies whose shapes enabled pre-solve events; not called for sensors. Must be thread-safe and must not modify the world.</para>
/// <para>Only the world point and normal are available; a manifold might not exist yet or may be stale.</para>
/// </remarks>
/// <param name="shapeA">First shape in the candidate contact.</param>
/// <param name="shapeB">Second shape in the candidate contact.</param>
/// <param name="point">World-space point of initial intersection.</param>
/// <param name="normal">World-space normal from shape A toward shape B, or the hit surface normal for a cast.</param>
/// <param name="context">Application context passed through from the registering/querying call.</param>
/// <returns>False to reject the time-of-impact event; true to continue processing it.</returns>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[return: MarshalAs(UnmanagedType.I1)]
public delegate bool PreContinuousCallback(Shape shapeA, Shape shapeB, Pos2 point, Vec2 normal, nint context);

/// <summary>
/// Inspect or modify a discrete contact manifold after it is updated and before constraint solving.
/// </summary>
/// <remarks>
/// <para>Set <see cref="Manifold.PointCount"/> to zero to disable the contact. Supplied impulses are not reliable at this stage.</para>
/// <para>Called only for awake dynamic bodies with pre-solve events enabled; never for sensors. Must be thread-safe and must not modify the world. The manifold reference/pointer is valid only during the call.</para>
/// </remarks>
/// <param name="shapeA">First shape in the candidate contact.</param>
/// <param name="shapeB">Second shape in the candidate contact.</param>
/// <param name="manifold">Contact manifold valid only for this callback.</param>
public delegate void PreSolveManifoldCallback(Shape shapeA, Shape shapeB, ref Manifold manifold);
/// <summary>
/// Accept or reject a time-of-impact event during continuous collision detection.
/// </summary>
/// <remarks>
/// <para>Called only for awake dynamic bodies whose shapes enabled pre-solve events; not called for sensors. Must be thread-safe and must not modify the world.</para>
/// <para>Only the world point and normal are available; a manifold might not exist yet or may be stale.</para>
/// </remarks>
/// <param name="shapeA">First shape in the candidate contact.</param>
/// <param name="shapeB">Second shape in the candidate contact.</param>
/// <param name="point">World-space point of initial intersection.</param>
/// <param name="normal">World-space normal from shape A toward shape B, or the hit surface normal for a cast.</param>
/// <returns>False to reject the time-of-impact event; true to continue processing it.</returns>
public delegate bool PreContinuousCollisionCallback(Shape shapeA, Shape shapeB, Pos2 point, Vec2 normal);
