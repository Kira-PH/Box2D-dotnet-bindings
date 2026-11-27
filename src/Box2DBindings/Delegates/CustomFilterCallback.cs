using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Accept or reject a candidate contact between opted-in shapes.
/// </summary>
/// <remarks>
/// <para>Called only when at least one shape enabled custom filtering, possibly for awake dynamic bodies and sensors. Must be thread-safe and must not modify the world or application state.</para>
/// </remarks>
/// <param name="shapeA">First shape in the candidate contact.</param>
/// <param name="shapeB">Second shape in the candidate contact.</param>
/// <param name="context">Application context passed through from the registering/querying call.</param>
/// <returns>False to disable collision for the candidate pair; true to allow normal collision processing.</returns>
/// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)] [return:MarshalAs(UnmanagedType.I1)]
public delegate bool CustomFilterCallback<in TContext>(Shape shapeA, Shape shapeB, TContext context) where TContext : class;

/// <summary>
/// Accept or reject a candidate contact between opted-in shapes.
/// </summary>
/// <remarks>
/// <para>Called only when at least one shape enabled custom filtering, possibly for awake dynamic bodies and sensors. Must be thread-safe and must not modify the world or application state.</para>
/// </remarks>
/// <param name="shapeA">First shape in the candidate contact.</param>
/// <param name="shapeB">Second shape in the candidate contact.</param>
/// <param name="context">Application context passed through from the registering/querying call.</param>
/// <returns>False to disable collision for the candidate pair; true to allow normal collision processing.</returns>
/// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)] [return:MarshalAs(UnmanagedType.I1)]
public delegate bool CustomFilterRefCallback<TContext>(Shape shapeA, Shape shapeB, ref TContext context) where TContext : unmanaged;

/// <summary>
/// Accept or reject a candidate contact between opted-in shapes.
/// </summary>
/// <remarks>
/// <para>Called only when at least one shape enabled custom filtering, possibly for awake dynamic bodies and sensors. Must be thread-safe and must not modify the world or application state.</para>
/// </remarks>
/// <param name="shapeA">First shape in the candidate contact.</param>
/// <param name="shapeB">Second shape in the candidate contact.</param>
/// <returns>False to disable collision for the candidate pair; true to allow normal collision processing.</returns>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)] [return:MarshalAs(UnmanagedType.I1)]
public delegate bool CustomFilterCallback(Shape shapeA, Shape shapeB);

/// <summary>
/// Accept or reject a candidate contact between opted-in shapes.
/// </summary>
/// <remarks>
/// <para>Called only when at least one shape enabled custom filtering, possibly for awake dynamic bodies and sensors. Must be thread-safe and must not modify the world or application state.</para>
/// </remarks>
/// <param name="shapeA">First shape in the candidate contact.</param>
/// <param name="shapeB">Second shape in the candidate contact.</param>
/// <param name="context">Application context passed through from the registering/querying call.</param>
/// <returns>False to disable collision for the candidate pair; true to allow normal collision processing.</returns>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)] [return:MarshalAs(UnmanagedType.I1)]
public delegate bool CustomFilterNintCallback(Shape shapeA, Shape shapeB, nint context);
