using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Legacy Boolean pre-solve callback retained for source migration.
/// </summary>
/// <remarks>
/// <para>Box2D 3.2 uses separate discrete and continuous callbacks, so the original Boolean contract is unavailable. Use <see cref="World.SetPreSolveCallbacks(PreSolveManifoldCallback, PreContinuousCollisionCallback)"/> with <see cref="PreSolveManifoldCallback"/> and <see cref="PreContinuousCollisionCallback"/>. For discrete contacts, set <see cref="Manifold.PointCount"/> to zero to reject collision.</para>
/// </remarks>
/// <param name="shapeA">First shape in the candidate contact.</param>
/// <param name="shapeB">Second shape in the candidate contact.</param>
/// <param name="manifold">Contact manifold valid only for this callback.</param>
/// <param name="context">Application context passed through from the registering/querying call.</param>
/// <returns>The former acceptance flag; the obsolete registration APIs are unavailable in Box2D 3.2.</returns>
/// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)] [return:MarshalAs(UnmanagedType.I1)]
public delegate bool PreSolveCallback<in TContext>(Shape shapeA, Shape shapeB, Manifold manifold, TContext context) where TContext : class;

/// <summary>
/// Legacy Boolean pre-solve callback retained for source migration.
/// </summary>
/// <remarks>
/// <para>Box2D 3.2 uses separate discrete and continuous callbacks, so the original Boolean contract is unavailable. Use <see cref="World.SetPreSolveCallbacks(PreSolveManifoldCallback, PreContinuousCollisionCallback)"/> with <see cref="PreSolveManifoldCallback"/> and <see cref="PreContinuousCollisionCallback"/>. For discrete contacts, set <see cref="Manifold.PointCount"/> to zero to reject collision.</para>
/// </remarks>
/// <param name="shapeA">First shape in the candidate contact.</param>
/// <param name="shapeB">Second shape in the candidate contact.</param>
/// <param name="manifold">Contact manifold valid only for this callback.</param>
/// <param name="context">Application context passed through from the registering/querying call.</param>
/// <returns>The former acceptance flag; the obsolete registration APIs are unavailable in Box2D 3.2.</returns>
/// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)] [return:MarshalAs(UnmanagedType.I1)]
public delegate bool PreSolveRefCallback<TContext>(Shape shapeA, Shape shapeB, Manifold manifold, ref TContext context) where TContext : unmanaged;

/// <summary>
/// Legacy Boolean pre-solve callback retained for source migration.
/// </summary>
/// <remarks>
/// <para>Box2D 3.2 uses separate discrete and continuous callbacks, so the original Boolean contract is unavailable. Use <see cref="World.SetPreSolveCallbacks(PreSolveManifoldCallback, PreContinuousCollisionCallback)"/> with <see cref="PreSolveManifoldCallback"/> and <see cref="PreContinuousCollisionCallback"/>. For discrete contacts, set <see cref="Manifold.PointCount"/> to zero to reject collision.</para>
/// </remarks>
/// <param name="shapeA">First shape in the candidate contact.</param>
/// <param name="shapeB">Second shape in the candidate contact.</param>
/// <param name="manifold">Contact manifold valid only for this callback.</param>
/// <param name="context">Application context passed through from the registering/querying call.</param>
/// <returns>The former acceptance flag; the obsolete registration APIs are unavailable in Box2D 3.2.</returns>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)] [return:MarshalAs(UnmanagedType.I1)]
public delegate bool PreSolveNintCallback(Shape shapeA, Shape shapeB, nint manifold, nint context);

/// <summary>
/// Legacy Boolean pre-solve callback retained for source migration.
/// </summary>
/// <remarks>
/// <para>Box2D 3.2 uses separate discrete and continuous callbacks, so the original Boolean contract is unavailable. Use <see cref="World.SetPreSolveCallbacks(PreSolveManifoldCallback, PreContinuousCollisionCallback)"/> with <see cref="PreSolveManifoldCallback"/> and <see cref="PreContinuousCollisionCallback"/>. For discrete contacts, set <see cref="Manifold.PointCount"/> to zero to reject collision.</para>
/// </remarks>
/// <param name="shapeA">First shape in the candidate contact.</param>
/// <param name="shapeB">Second shape in the candidate contact.</param>
/// <param name="manifold">Contact manifold valid only for this callback.</param>
/// <returns>The former acceptance flag; the obsolete registration APIs are unavailable in Box2D 3.2.</returns>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)] [return:MarshalAs(UnmanagedType.I1)]
public delegate bool PreSolveCallback(Shape shapeA, Shape shapeB, Manifold manifold);