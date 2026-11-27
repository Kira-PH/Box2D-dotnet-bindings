using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Legacy range-based scheduler adapter for native Box2D jobs.
/// </summary>
/// <remarks>
/// <para>In the 3.2 compatibility adapter, each indivisible native job is presented with itemCount = 1 and minRange = 1. The callback address is a native function address, not a managed delegate reference. Supply <see cref="WorldDef.FinishTask"/> for asynchronous handles.</para>
/// </remarks>
/// <param name="task">Address of the native <see cref="TaskCallback32"/> function to execute exactly once.</param>
/// <param name="itemCount">Number of legacy range items; the 3.2 adapter supplies one.</param>
/// <param name="minRange">Minimum legacy range size; the 3.2 adapter supplies one.</param>
/// <param name="taskContext">Opaque task context to pass unchanged to the native task.</param>
/// <param name="userContext">Application-owned context passed through to the task scheduler.</param>
/// <returns>Zero if the work completed synchronously; otherwise a handle that <see cref="WorldDef.FinishTask"/> will wait on.</returns>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate nint EnqueueTaskCallback(nint task, int itemCount, int minRange, nint taskContext, nint userContext);
