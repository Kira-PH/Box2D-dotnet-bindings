using System.Runtime.InteropServices;

namespace Box2D;
public partial class MouseJoint
{
#if NET5_0_OR_GREATER
    private static unsafe void b2MouseJoint_SetTarget(JointId jointId, Vec2 target) => b2MouseJoint_SetTargetFunction.Pointer(jointId, target);

    private static unsafe class b2MouseJoint_SetTargetFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2, void>)NativeInterop.GetExport("b2MouseJoint_SetTarget");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MouseJoint_SetTarget", ExactSpelling = true)]
    private static extern void b2MouseJoint_SetTarget(JointId jointId, Vec2 target);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2MouseJoint_GetTarget(JointId jointId) => b2MouseJoint_GetTargetFunction.Pointer(jointId);

    private static unsafe class b2MouseJoint_GetTargetFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, Vec2>)NativeInterop.GetExport("b2MouseJoint_GetTarget");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MouseJoint_GetTarget", ExactSpelling = true)]
    private static extern Vec2 b2MouseJoint_GetTarget(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MouseJoint_SetSpringHertz(JointId jointId, float hertz) => b2MouseJoint_SetSpringHertzFunction.Pointer(jointId, hertz);

    private static unsafe class b2MouseJoint_SetSpringHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MouseJoint_SetSpringHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MouseJoint_SetSpringHertz", ExactSpelling = true)]
    private static extern void b2MouseJoint_SetSpringHertz(JointId jointId, float hertz);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MouseJoint_GetSpringHertz(JointId jointId) => b2MouseJoint_GetSpringHertzFunction.Pointer(jointId);

    private static unsafe class b2MouseJoint_GetSpringHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MouseJoint_GetSpringHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MouseJoint_GetSpringHertz", ExactSpelling = true)]
    private static extern float b2MouseJoint_GetSpringHertz(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MouseJoint_SetSpringDampingRatio(JointId jointId, float ratio) => b2MouseJoint_SetSpringDampingRatioFunction.Pointer(jointId, ratio);

    private static unsafe class b2MouseJoint_SetSpringDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MouseJoint_SetSpringDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MouseJoint_SetSpringDampingRatio", ExactSpelling = true)]
    private static extern void b2MouseJoint_SetSpringDampingRatio(JointId jointId, float ratio);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MouseJoint_GetSpringDampingRatio(JointId jointId) => b2MouseJoint_GetSpringDampingRatioFunction.Pointer(jointId);

    private static unsafe class b2MouseJoint_GetSpringDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MouseJoint_GetSpringDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MouseJoint_GetSpringDampingRatio", ExactSpelling = true)]
    private static extern float b2MouseJoint_GetSpringDampingRatio(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2MouseJoint_SetMaxForce(JointId jointId, float maxForce) => b2MouseJoint_SetMaxForceFunction.Pointer(jointId, maxForce);

    private static unsafe class b2MouseJoint_SetMaxForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2MouseJoint_SetMaxForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MouseJoint_SetMaxForce", ExactSpelling = true)]
    private static extern void b2MouseJoint_SetMaxForce(JointId jointId, float maxForce);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2MouseJoint_GetMaxForce(JointId jointId) => b2MouseJoint_GetMaxForceFunction.Pointer(jointId);

    private static unsafe class b2MouseJoint_GetMaxForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2MouseJoint_GetMaxForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2MouseJoint_GetMaxForce", ExactSpelling = true)]
    private static extern float b2MouseJoint_GetMaxForce(JointId jointId);
#endif
}
