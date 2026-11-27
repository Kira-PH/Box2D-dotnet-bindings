using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Wait for an application task wrapping a Box2D job to finish.
/// </summary>
/// <remarks>
/// <para>Box2D calls this for a nonzero handle returned by an enqueue callback. The task and its context must remain valid until this callback has finished.</para>
/// </remarks>
/// <param name="userTask">Task handle returned by the enqueue callback, which must finish before returning.</param>
/// <param name="userContext">Application-owned context passed through to the task scheduler.</param>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void FinishTaskCallback(nint userTask, nint userContext);