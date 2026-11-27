using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;

namespace Box2D;

// A 3.2 job is one indivisible item in the 3.1 range-based scheduling contract.
internal sealed class LegacyTaskScheduler
{
    private readonly EnqueueTaskCallback enqueue;
    private readonly FinishTaskCallback? finish;
    private static readonly ConcurrentDictionary<nint, TaskCallback32> tasks = new();
    private static readonly TaskCallback bridge = Run;
    private static readonly nint bridgePointer = Marshal.GetFunctionPointerForDelegate(bridge);

    private sealed class Job
    {
        internal readonly TaskCallback32 Task;
        internal readonly nint Context;
        internal nint UserTask;
        internal Job(TaskCallback32 task, nint context) { Task = task; Context = context; }
    }

    internal LegacyTaskScheduler(EnqueueTaskCallback enqueue, FinishTaskCallback? finish)
    { this.enqueue = enqueue; this.finish = finish; }

    private static void Run(int start, int end, uint workerIndex, nint context)
    {
        if (start <= 0 && end > 0)
        {
            var job = (Job)GCHandle.FromIntPtr(context).Target!;
            job.Task(job.Context);
        }
    }

    internal nint Enqueue(nint task, nint taskContext, nint userContext)
    {
        var action = tasks.GetOrAdd(task, static pointer => Marshal.GetDelegateForFunctionPointer<TaskCallback32>(pointer));
        var job = new Job(action, taskContext);
        var handle = GCHandle.Alloc(job);
        try
        {
            job.UserTask = enqueue(bridgePointer, 1, 1, GCHandle.ToIntPtr(handle), userContext);
            if (job.UserTask == 0) { handle.Free(); return 0; }
            if (finish == null) throw new InvalidOperationException("Asynchronous legacy tasks require FinishTask.");
            return GCHandle.ToIntPtr(handle);
        }
        catch { if (handle.IsAllocated) handle.Free(); throw; }
    }

    internal void Finish(nint task, nint userContext)
    {
        if (task == 0) return;
        var handle = GCHandle.FromIntPtr(task);
        var job = (Job)handle.Target!;
        try { finish!(job.UserTask, userContext); }
        finally { handle.Free(); }
    }
}
