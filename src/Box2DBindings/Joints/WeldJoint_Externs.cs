using System.Runtime.InteropServices;

namespace Box2D;
public partial class WeldJoint
{
#if NET5_0_OR_GREATER
    private static unsafe void b2WeldJoint_SetLinearHertz(JointId jointId, float hertz) => b2WeldJoint_SetLinearHertzFunction.Pointer(jointId, hertz);

    private static unsafe class b2WeldJoint_SetLinearHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2WeldJoint_SetLinearHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WeldJoint_SetLinearHertz", ExactSpelling = true)]
    private static extern void b2WeldJoint_SetLinearHertz(JointId jointId, float hertz);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2WeldJoint_GetLinearHertz(JointId jointId) => b2WeldJoint_GetLinearHertzFunction.Pointer(jointId);

    private static unsafe class b2WeldJoint_GetLinearHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2WeldJoint_GetLinearHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WeldJoint_GetLinearHertz", ExactSpelling = true)]
    private static extern float b2WeldJoint_GetLinearHertz(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2WeldJoint_SetLinearDampingRatio(JointId jointId, float dampingRatio) => b2WeldJoint_SetLinearDampingRatioFunction.Pointer(jointId, dampingRatio);

    private static unsafe class b2WeldJoint_SetLinearDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2WeldJoint_SetLinearDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WeldJoint_SetLinearDampingRatio", ExactSpelling = true)]
    private static extern void b2WeldJoint_SetLinearDampingRatio(JointId jointId, float dampingRatio);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2WeldJoint_GetLinearDampingRatio(JointId jointId) => b2WeldJoint_GetLinearDampingRatioFunction.Pointer(jointId);

    private static unsafe class b2WeldJoint_GetLinearDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2WeldJoint_GetLinearDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WeldJoint_GetLinearDampingRatio", ExactSpelling = true)]
    private static extern float b2WeldJoint_GetLinearDampingRatio(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2WeldJoint_SetAngularHertz(JointId jointId, float hertz) => b2WeldJoint_SetAngularHertzFunction.Pointer(jointId, hertz);

    private static unsafe class b2WeldJoint_SetAngularHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2WeldJoint_SetAngularHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WeldJoint_SetAngularHertz", ExactSpelling = true)]
    private static extern void b2WeldJoint_SetAngularHertz(JointId jointId, float hertz);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2WeldJoint_GetAngularHertz(JointId jointId) => b2WeldJoint_GetAngularHertzFunction.Pointer(jointId);

    private static unsafe class b2WeldJoint_GetAngularHertzFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2WeldJoint_GetAngularHertz");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WeldJoint_GetAngularHertz", ExactSpelling = true)]
    private static extern float b2WeldJoint_GetAngularHertz(JointId jointId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2WeldJoint_SetAngularDampingRatio(JointId jointId, float dampingRatio) => b2WeldJoint_SetAngularDampingRatioFunction.Pointer(jointId, dampingRatio);

    private static unsafe class b2WeldJoint_SetAngularDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float, void>)NativeInterop.GetExport("b2WeldJoint_SetAngularDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WeldJoint_SetAngularDampingRatio", ExactSpelling = true)]
    private static extern void b2WeldJoint_SetAngularDampingRatio(JointId jointId, float dampingRatio);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2WeldJoint_GetAngularDampingRatio(JointId jointId) => b2WeldJoint_GetAngularDampingRatioFunction.Pointer(jointId);

    private static unsafe class b2WeldJoint_GetAngularDampingRatioFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<JointId, float> Pointer =
            (delegate* unmanaged[Cdecl]<JointId, float>)NativeInterop.GetExport("b2WeldJoint_GetAngularDampingRatio");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2WeldJoint_GetAngularDampingRatio", ExactSpelling = true)]
    private static extern float b2WeldJoint_GetAngularDampingRatio(JointId jointId);
#endif
}
