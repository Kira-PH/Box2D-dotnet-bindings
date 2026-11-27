using System.Runtime.InteropServices;

namespace Box2D;

partial struct Body
{
#if NET5_0_OR_GREATER
    private static unsafe void b2DestroyBody(Body bodyId) => b2DestroyBodyFunction.Pointer(bodyId);

    private static class b2DestroyBodyFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, void>)NativeInterop.GetExport("b2DestroyBody");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DestroyBody", ExactSpelling = true)]
    private static extern void b2DestroyBody(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Body_IsValid(Body bodyId) => b2Body_IsValidFunction.Pointer(bodyId);

    private static class b2Body_IsValidFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Body, byte>)NativeInterop.GetExport("b2Body_IsValid");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_IsValid", ExactSpelling = true)]
    private static extern byte b2Body_IsValid(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe BodyType b2Body_GetType(Body bodyId) => b2Body_GetTypeFunction.Pointer(bodyId);

    private static class b2Body_GetTypeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, BodyType> Pointer =
            (delegate* unmanaged[Cdecl]<Body, BodyType>)NativeInterop.GetExport("b2Body_GetType");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetType", ExactSpelling = true)]
    private static extern BodyType b2Body_GetType(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_SetType(Body bodyId, BodyType type) => b2Body_SetTypeFunction.Pointer(bodyId, type);

    private static class b2Body_SetTypeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, BodyType, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, BodyType, void>)NativeInterop.GetExport("b2Body_SetType");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetType", ExactSpelling = true)]
    private static extern void b2Body_SetType(Body bodyId, BodyType type);
#endif

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetName", ExactSpelling = true)]
    private static extern void b2Body_SetName(Body bodyId, [In] byte[]? name);

#if NET5_0_OR_GREATER
    private static unsafe nint b2Body_GetName(Body bodyId) => b2Body_GetNameFunction.Pointer(bodyId);

    private static class b2Body_GetNameFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, nint> Pointer =
            (delegate* unmanaged[Cdecl]<Body, nint>)NativeInterop.GetExport("b2Body_GetName");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetName", ExactSpelling = true)]
    private static extern nint b2Body_GetName(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_SetUserData(Body bodyId, nint userData) => b2Body_SetUserDataFunction.Pointer(bodyId, userData);

    private static class b2Body_SetUserDataFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, nint, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, nint, void>)NativeInterop.GetExport("b2Body_SetUserData");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetUserData", ExactSpelling = true)]
    private static extern void b2Body_SetUserData(Body bodyId, nint userData);
#endif

#if NET5_0_OR_GREATER
    private static unsafe nint b2Body_GetUserData(Body bodyId) => b2Body_GetUserDataFunction.Pointer(bodyId);

    private static class b2Body_GetUserDataFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, nint> Pointer =
            (delegate* unmanaged[Cdecl]<Body, nint>)NativeInterop.GetExport("b2Body_GetUserData");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetUserData", ExactSpelling = true)]
    private static extern nint b2Body_GetUserData(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Pos2 b2Body_GetPosition(Body bodyId) => b2Body_GetPositionFunction.Pointer(bodyId);

    private static class b2Body_GetPositionFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Pos2> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Pos2>)NativeInterop.GetExport("b2Body_GetPosition");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetPosition", ExactSpelling = true)]
    private static extern Pos2 b2Body_GetPosition(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Rotation b2Body_GetRotation(Body bodyId) => b2Body_GetRotationFunction.Pointer(bodyId);

    private static class b2Body_GetRotationFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Rotation> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Rotation>)NativeInterop.GetExport("b2Body_GetRotation");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetRotation", ExactSpelling = true)]
    private static extern Rotation b2Body_GetRotation(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Transform b2Body_GetTransform(Body bodyId) => b2Body_GetTransformFunction.Pointer(bodyId);

    private static class b2Body_GetTransformFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Transform> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Transform>)NativeInterop.GetExport("b2Body_GetTransform");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetTransform", ExactSpelling = true)]
    private static extern Transform b2Body_GetTransform(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_SetTransform(Body bodyId, Pos2 position, Rotation rotation) => b2Body_SetTransformFunction.Pointer(bodyId, position, rotation);

    private static class b2Body_SetTransformFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Pos2, Rotation, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Pos2, Rotation, void>)NativeInterop.GetExport("b2Body_SetTransform");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetTransform", ExactSpelling = true)]
    private static extern void b2Body_SetTransform(Body bodyId, Pos2 position, Rotation rotation);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2Body_GetLocalPoint(Body bodyId, Pos2 worldPoint) => b2Body_GetLocalPointFunction.Pointer(bodyId, worldPoint);

    private static class b2Body_GetLocalPointFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Pos2, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Pos2, Vec2>)NativeInterop.GetExport("b2Body_GetLocalPoint");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetLocalPoint", ExactSpelling = true)]
    private static extern Vec2 b2Body_GetLocalPoint(Body bodyId, Pos2 worldPoint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Pos2 b2Body_GetWorldPoint(Body bodyId, Vec2 localPoint) => b2Body_GetWorldPointFunction.Pointer(bodyId, localPoint);

    private static class b2Body_GetWorldPointFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Vec2, Pos2> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Vec2, Pos2>)NativeInterop.GetExport("b2Body_GetWorldPoint");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetWorldPoint", ExactSpelling = true)]
    private static extern Pos2 b2Body_GetWorldPoint(Body bodyId, Vec2 localPoint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2Body_GetLocalVector(Body bodyId, Vec2 worldVector) => b2Body_GetLocalVectorFunction.Pointer(bodyId, worldVector);

    private static class b2Body_GetLocalVectorFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Vec2, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Vec2, Vec2>)NativeInterop.GetExport("b2Body_GetLocalVector");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetLocalVector", ExactSpelling = true)]
    private static extern Vec2 b2Body_GetLocalVector(Body bodyId, Vec2 worldVector);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2Body_GetWorldVector(Body bodyId, Vec2 localVector) => b2Body_GetWorldVectorFunction.Pointer(bodyId, localVector);

    private static class b2Body_GetWorldVectorFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Vec2, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Vec2, Vec2>)NativeInterop.GetExport("b2Body_GetWorldVector");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetWorldVector", ExactSpelling = true)]
    private static extern Vec2 b2Body_GetWorldVector(Body bodyId, Vec2 localVector);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_SetLinearVelocity(Body bodyId, Vec2 linearVelocity) => b2Body_SetLinearVelocityFunction.Pointer(bodyId, linearVelocity);

    private static class b2Body_SetLinearVelocityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Vec2, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Vec2, void>)NativeInterop.GetExport("b2Body_SetLinearVelocity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetLinearVelocity", ExactSpelling = true)]
    private static extern void b2Body_SetLinearVelocity(Body bodyId, Vec2 linearVelocity);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2Body_GetLinearVelocity(Body bodyId) => b2Body_GetLinearVelocityFunction.Pointer(bodyId);

    private static class b2Body_GetLinearVelocityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Vec2>)NativeInterop.GetExport("b2Body_GetLinearVelocity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetLinearVelocity", ExactSpelling = true)]
    private static extern Vec2 b2Body_GetLinearVelocity(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Body_GetAngularVelocity(Body bodyId) => b2Body_GetAngularVelocityFunction.Pointer(bodyId);

    private static class b2Body_GetAngularVelocityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float>)NativeInterop.GetExport("b2Body_GetAngularVelocity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetAngularVelocity", ExactSpelling = true)]
    private static extern float b2Body_GetAngularVelocity(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_SetAngularVelocity(Body bodyId, float angularVelocity) => b2Body_SetAngularVelocityFunction.Pointer(bodyId, angularVelocity);

    private static class b2Body_SetAngularVelocityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float, void>)NativeInterop.GetExport("b2Body_SetAngularVelocity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetAngularVelocity", ExactSpelling = true)]
    private static extern void b2Body_SetAngularVelocity(Body bodyId, float angularVelocity);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_SetTargetTransform(Body bodyId, Transform target, float timeStep, byte wake) => b2Body_SetTargetTransformFunction.Pointer(bodyId, target, timeStep, wake);

    private static class b2Body_SetTargetTransformFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Transform, float, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Transform, float, byte, void>)NativeInterop.GetExport("b2Body_SetTargetTransform");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetTargetTransform", ExactSpelling = true)]
    private static extern void b2Body_SetTargetTransform(Body bodyId, Transform target, float timeStep, byte wake);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2Body_GetLocalPointVelocity(Body bodyId, Vec2 localPoint) => b2Body_GetLocalPointVelocityFunction.Pointer(bodyId, localPoint);

    private static class b2Body_GetLocalPointVelocityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Vec2, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Vec2, Vec2>)NativeInterop.GetExport("b2Body_GetLocalPointVelocity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetLocalPointVelocity", ExactSpelling = true)]
    private static extern Vec2 b2Body_GetLocalPointVelocity(Body bodyId, Vec2 localPoint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2Body_GetWorldPointVelocity(Body bodyId, Pos2 worldPoint) => b2Body_GetWorldPointVelocityFunction.Pointer(bodyId, worldPoint);

    private static class b2Body_GetWorldPointVelocityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Pos2, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Pos2, Vec2>)NativeInterop.GetExport("b2Body_GetWorldPointVelocity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetWorldPointVelocity", ExactSpelling = true)]
    private static extern Vec2 b2Body_GetWorldPointVelocity(Body bodyId, Pos2 worldPoint);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_ApplyForce(Body bodyId, Vec2 force, Pos2 point, byte wake) => b2Body_ApplyForceFunction.Pointer(bodyId, force, point, wake);

    private static class b2Body_ApplyForceFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Vec2, Pos2, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Vec2, Pos2, byte, void>)NativeInterop.GetExport("b2Body_ApplyForce");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_ApplyForce", ExactSpelling = true)]
    private static extern void b2Body_ApplyForce(Body bodyId, Vec2 force, Pos2 point, byte wake);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_ApplyForceToCenter(Body bodyId, Vec2 force, byte wake) => b2Body_ApplyForceToCenterFunction.Pointer(bodyId, force, wake);

    private static class b2Body_ApplyForceToCenterFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Vec2, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Vec2, byte, void>)NativeInterop.GetExport("b2Body_ApplyForceToCenter");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_ApplyForceToCenter", ExactSpelling = true)]
    private static extern void b2Body_ApplyForceToCenter(Body bodyId, Vec2 force, byte wake);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_ApplyTorque(Body bodyId, float torque, byte wake) => b2Body_ApplyTorqueFunction.Pointer(bodyId, torque, wake);

    private static class b2Body_ApplyTorqueFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float, byte, void>)NativeInterop.GetExport("b2Body_ApplyTorque");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_ApplyTorque", ExactSpelling = true)]
    private static extern void b2Body_ApplyTorque(Body bodyId, float torque, byte wake);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_ApplyLinearImpulse(Body bodyId, Vec2 impulse, Pos2 point, byte wake) => b2Body_ApplyLinearImpulseFunction.Pointer(bodyId, impulse, point, wake);

    private static class b2Body_ApplyLinearImpulseFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Vec2, Pos2, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Vec2, Pos2, byte, void>)NativeInterop.GetExport("b2Body_ApplyLinearImpulse");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_ApplyLinearImpulse", ExactSpelling = true)]
    private static extern void b2Body_ApplyLinearImpulse(Body bodyId, Vec2 impulse, Pos2 point, byte wake);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_ApplyLinearImpulseToCenter(Body bodyId, Vec2 impulse, byte wake) => b2Body_ApplyLinearImpulseToCenterFunction.Pointer(bodyId, impulse, wake);

    private static class b2Body_ApplyLinearImpulseToCenterFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Vec2, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Vec2, byte, void>)NativeInterop.GetExport("b2Body_ApplyLinearImpulseToCenter");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_ApplyLinearImpulseToCenter", ExactSpelling = true)]
    private static extern void b2Body_ApplyLinearImpulseToCenter(Body bodyId, Vec2 impulse, byte wake);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_ApplyAngularImpulse(Body bodyId, float impulse, byte wake) => b2Body_ApplyAngularImpulseFunction.Pointer(bodyId, impulse, wake);

    private static class b2Body_ApplyAngularImpulseFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float, byte, void>)NativeInterop.GetExport("b2Body_ApplyAngularImpulse");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_ApplyAngularImpulse", ExactSpelling = true)]
    private static extern void b2Body_ApplyAngularImpulse(Body bodyId, float impulse, byte wake);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Body_GetMass(Body bodyId) => b2Body_GetMassFunction.Pointer(bodyId);

    private static class b2Body_GetMassFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float>)NativeInterop.GetExport("b2Body_GetMass");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetMass", ExactSpelling = true)]
    private static extern float b2Body_GetMass(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Body_GetRotationalInertia(Body bodyId) => b2Body_GetRotationalInertiaFunction.Pointer(bodyId);

    private static class b2Body_GetRotationalInertiaFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float>)NativeInterop.GetExport("b2Body_GetRotationalInertia");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetRotationalInertia", ExactSpelling = true)]
    private static extern float b2Body_GetRotationalInertia(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Vec2 b2Body_GetLocalCenter(Body bodyId) => b2Body_GetLocalCenterFunction.Pointer(bodyId);

    private static class b2Body_GetLocalCenterFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Vec2> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Vec2>)NativeInterop.GetExport("b2Body_GetLocalCenter");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetLocalCenter", ExactSpelling = true)]
    private static extern Vec2 b2Body_GetLocalCenter(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Pos2 b2Body_GetWorldCenter(Body bodyId) => b2Body_GetWorldCenterFunction.Pointer(bodyId);

    private static class b2Body_GetWorldCenterFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Pos2> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Pos2>)NativeInterop.GetExport("b2Body_GetWorldCenter");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetWorldCenter", ExactSpelling = true)]
    private static extern Pos2 b2Body_GetWorldCenter(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_SetMassData(Body bodyId, MassData massData) => b2Body_SetMassDataFunction.Pointer(bodyId, massData);

    private static class b2Body_SetMassDataFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, MassData, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, MassData, void>)NativeInterop.GetExport("b2Body_SetMassData");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetMassData", ExactSpelling = true)]
    private static extern void b2Body_SetMassData(Body bodyId, MassData massData);
#endif

#if NET5_0_OR_GREATER
    private static unsafe MassData b2Body_GetMassData(Body bodyId) => b2Body_GetMassDataFunction.Pointer(bodyId);

    private static class b2Body_GetMassDataFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, MassData> Pointer =
            (delegate* unmanaged[Cdecl]<Body, MassData>)NativeInterop.GetExport("b2Body_GetMassData");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetMassData", ExactSpelling = true)]
    private static extern MassData b2Body_GetMassData(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_UpdateMassFromShapes(Body bodyId) => b2Body_UpdateMassFromShapesFunction.Pointer(bodyId);

    private static class b2Body_UpdateMassFromShapesFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, void>)NativeInterop.GetExport("b2Body_UpdateMassFromShapes");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_UpdateMassFromShapes", ExactSpelling = true)]
    private static extern void b2Body_UpdateMassFromShapes(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_SetLinearDamping(Body bodyId, float linearDamping) => b2Body_SetLinearDampingFunction.Pointer(bodyId, linearDamping);

    private static class b2Body_SetLinearDampingFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float, void>)NativeInterop.GetExport("b2Body_SetLinearDamping");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetLinearDamping", ExactSpelling = true)]
    private static extern void b2Body_SetLinearDamping(Body bodyId, float linearDamping);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Body_GetLinearDamping(Body bodyId) => b2Body_GetLinearDampingFunction.Pointer(bodyId);

    private static class b2Body_GetLinearDampingFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float>)NativeInterop.GetExport("b2Body_GetLinearDamping");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetLinearDamping", ExactSpelling = true)]
    private static extern float b2Body_GetLinearDamping(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_SetAngularDamping(Body bodyId, float angularDamping) => b2Body_SetAngularDampingFunction.Pointer(bodyId, angularDamping);

    private static class b2Body_SetAngularDampingFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float, void>)NativeInterop.GetExport("b2Body_SetAngularDamping");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetAngularDamping", ExactSpelling = true)]
    private static extern void b2Body_SetAngularDamping(Body bodyId, float angularDamping);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Body_GetAngularDamping(Body bodyId) => b2Body_GetAngularDampingFunction.Pointer(bodyId);

    private static class b2Body_GetAngularDampingFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float>)NativeInterop.GetExport("b2Body_GetAngularDamping");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetAngularDamping", ExactSpelling = true)]
    private static extern float b2Body_GetAngularDamping(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_SetGravityScale(Body bodyId, float gravityScale) => b2Body_SetGravityScaleFunction.Pointer(bodyId, gravityScale);

    private static class b2Body_SetGravityScaleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float, void>)NativeInterop.GetExport("b2Body_SetGravityScale");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetGravityScale", ExactSpelling = true)]
    private static extern void b2Body_SetGravityScale(Body bodyId, float gravityScale);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Body_GetGravityScale(Body bodyId) => b2Body_GetGravityScaleFunction.Pointer(bodyId);

    private static class b2Body_GetGravityScaleFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float>)NativeInterop.GetExport("b2Body_GetGravityScale");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetGravityScale", ExactSpelling = true)]
    private static extern float b2Body_GetGravityScale(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Body_IsAwake(Body bodyId) => b2Body_IsAwakeFunction.Pointer(bodyId);

    private static class b2Body_IsAwakeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Body, byte>)NativeInterop.GetExport("b2Body_IsAwake");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_IsAwake", ExactSpelling = true)]
    private static extern byte b2Body_IsAwake(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_SetAwake(Body bodyId, byte awake) => b2Body_SetAwakeFunction.Pointer(bodyId, awake);

    private static class b2Body_SetAwakeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, byte, void>)NativeInterop.GetExport("b2Body_SetAwake");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetAwake", ExactSpelling = true)]
    private static extern void b2Body_SetAwake(Body bodyId, byte awake);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_EnableSleeping(Body bodyId, byte enableSleep) => b2Body_EnableSleepingFunction.Pointer(bodyId, enableSleep);

    private static class b2Body_EnableSleepingFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, byte, void>)NativeInterop.GetExport("b2Body_EnableSleeping");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_EnableSleeping", ExactSpelling = true)]
    private static extern void b2Body_EnableSleeping(Body bodyId, byte enableSleep);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Body_IsSleepingEnabled(Body bodyId) => b2Body_IsSleepingEnabledFunction.Pointer(bodyId);

    private static class b2Body_IsSleepingEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Body, byte>)NativeInterop.GetExport("b2Body_IsSleepingEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_IsSleepingEnabled", ExactSpelling = true)]
    private static extern byte b2Body_IsSleepingEnabled(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_SetSleepThreshold(Body bodyId, float sleepThreshold) => b2Body_SetSleepThresholdFunction.Pointer(bodyId, sleepThreshold);

    private static class b2Body_SetSleepThresholdFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float, void>)NativeInterop.GetExport("b2Body_SetSleepThreshold");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetSleepThreshold", ExactSpelling = true)]
    private static extern void b2Body_SetSleepThreshold(Body bodyId, float sleepThreshold);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Body_GetSleepThreshold(Body bodyId) => b2Body_GetSleepThresholdFunction.Pointer(bodyId);

    private static class b2Body_GetSleepThresholdFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float>)NativeInterop.GetExport("b2Body_GetSleepThreshold");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetSleepThreshold", ExactSpelling = true)]
    private static extern float b2Body_GetSleepThreshold(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Body_IsEnabled(Body bodyId) => b2Body_IsEnabledFunction.Pointer(bodyId);

    private static class b2Body_IsEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Body, byte>)NativeInterop.GetExport("b2Body_IsEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_IsEnabled", ExactSpelling = true)]
    private static extern byte b2Body_IsEnabled(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_Disable(Body bodyId) => b2Body_DisableFunction.Pointer(bodyId);

    private static class b2Body_DisableFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, void>)NativeInterop.GetExport("b2Body_Disable");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_Disable", ExactSpelling = true)]
    private static extern void b2Body_Disable(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_Enable(Body bodyId) => b2Body_EnableFunction.Pointer(bodyId);

    private static class b2Body_EnableFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, void>)NativeInterop.GetExport("b2Body_Enable");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_Enable", ExactSpelling = true)]
    private static extern void b2Body_Enable(Body bodyId);
#endif

    private static void b2Body_SetFixedRotation(Body body, byte flag)
    {
        var locks = b2Body_GetMotionLocks(body); locks.AngularZ = flag != 0;
        b2Body_SetMotionLocks(body, locks);
    }

    private static byte b2Body_IsFixedRotation(Body body) => b2Body_GetMotionLocks(body).AngularZ ? (byte)1 : (byte)0;

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_SetBullet(Body bodyId, byte flag) => b2Body_SetBulletFunction.Pointer(bodyId, flag);

    private static class b2Body_SetBulletFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, byte, void>)NativeInterop.GetExport("b2Body_SetBullet");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetBullet", ExactSpelling = true)]
    private static extern void b2Body_SetBullet(Body bodyId, byte flag);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Body_IsBullet(Body bodyId) => b2Body_IsBulletFunction.Pointer(bodyId);

    private static class b2Body_IsBulletFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Body, byte>)NativeInterop.GetExport("b2Body_IsBullet");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_IsBullet", ExactSpelling = true)]
    private static extern byte b2Body_IsBullet(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_EnableContactEvents(Body bodyId, byte flag) => b2Body_EnableContactEventsFunction.Pointer(bodyId, flag);

    private static class b2Body_EnableContactEventsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, byte, void>)NativeInterop.GetExport("b2Body_EnableContactEvents");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_EnableContactEvents", ExactSpelling = true)]
    private static extern void b2Body_EnableContactEvents(Body bodyId, byte flag);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_EnableHitEvents(Body bodyId, byte flag) => b2Body_EnableHitEventsFunction.Pointer(bodyId, flag);

    private static class b2Body_EnableHitEventsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, byte, void>)NativeInterop.GetExport("b2Body_EnableHitEvents");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_EnableHitEvents", ExactSpelling = true)]
    private static extern void b2Body_EnableHitEvents(Body bodyId, byte flag);
#endif

#if NET5_0_OR_GREATER
    private static unsafe WorldId b2Body_GetWorld(Body bodyId) => b2Body_GetWorldFunction.Pointer(bodyId);

    private static class b2Body_GetWorldFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, WorldId> Pointer =
            (delegate* unmanaged[Cdecl]<Body, WorldId>)NativeInterop.GetExport("b2Body_GetWorld");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetWorld", ExactSpelling = true)]
    private static extern WorldId b2Body_GetWorld(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2Body_GetShapeCount(Body bodyId) => b2Body_GetShapeCountFunction.Pointer(bodyId);

    private static class b2Body_GetShapeCountFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, int> Pointer =
            (delegate* unmanaged[Cdecl]<Body, int>)NativeInterop.GetExport("b2Body_GetShapeCount");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetShapeCount", ExactSpelling = true)]
    private static extern int b2Body_GetShapeCount(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2Body_GetShapes(Body bodyId, Shape* shapeArray, int capacity) => b2Body_GetShapesFunction.Pointer(bodyId, shapeArray, capacity);

    private static class b2Body_GetShapesFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, Shape*, int, int> Pointer =
            (delegate* unmanaged[Cdecl]<Body, Shape*, int, int>)NativeInterop.GetExport("b2Body_GetShapes");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetShapes", ExactSpelling = true)]
    private static extern int b2Body_GetShapes(Body bodyId, Shape* shapeArray, int capacity);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2Body_GetJointCount(Body bodyId) => b2Body_GetJointCountFunction.Pointer(bodyId);

    private static class b2Body_GetJointCountFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, int> Pointer =
            (delegate* unmanaged[Cdecl]<Body, int>)NativeInterop.GetExport("b2Body_GetJointCount");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetJointCount", ExactSpelling = true)]
    private static extern int b2Body_GetJointCount(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2Body_GetJoints(Body bodyId, JointId* jointArray, int capacity) => b2Body_GetJointsFunction.Pointer(bodyId, jointArray, capacity);

    private static class b2Body_GetJointsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, JointId*, int, int> Pointer =
            (delegate* unmanaged[Cdecl]<Body, JointId*, int, int>)NativeInterop.GetExport("b2Body_GetJoints");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetJoints", ExactSpelling = true)]
    private static extern int b2Body_GetJoints(Body bodyId, JointId* jointArray, int capacity);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2Body_GetContactCapacity(Body bodyId) => b2Body_GetContactCapacityFunction.Pointer(bodyId);

    private static class b2Body_GetContactCapacityFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, int> Pointer =
            (delegate* unmanaged[Cdecl]<Body, int>)NativeInterop.GetExport("b2Body_GetContactCapacity");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetContactCapacity", ExactSpelling = true)]
    private static extern int b2Body_GetContactCapacity(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe int b2Body_GetContactData(Body bodyId, ContactData* contactData, int capacity) => b2Body_GetContactDataFunction.Pointer(bodyId, contactData, capacity);

    private static class b2Body_GetContactDataFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, ContactData*, int, int> Pointer =
            (delegate* unmanaged[Cdecl]<Body, ContactData*, int, int>)NativeInterop.GetExport("b2Body_GetContactData");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetContactData", ExactSpelling = true)]
    private static extern int b2Body_GetContactData(Body bodyId, ContactData* contactData, int capacity);
#endif

#if NET5_0_OR_GREATER
    private static unsafe AABB b2Body_ComputeBounds(Body bodyId) => b2Body_ComputeBoundsFunction.Pointer(bodyId);

    private static class b2Body_ComputeBoundsFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, AABB> Pointer =
            (delegate* unmanaged[Cdecl]<Body, AABB>)NativeInterop.GetExport("b2Body_ComputeBounds");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_ComputeBounds", ExactSpelling = true)]
    private static extern AABB b2Body_ComputeBounds(Body bodyId);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Shape b2CreateCircleShape(Body bodyId, in ShapeDefInternal def, in Circle circle) => b2CreateCircleShapeFunction.Pointer(bodyId, def, circle);

    private static class b2CreateCircleShapeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, in ShapeDefInternal, in Circle, Shape> Pointer =
            (delegate* unmanaged[Cdecl]<Body, in ShapeDefInternal, in Circle, Shape>)NativeInterop.GetExport("b2CreateCircleShape");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreateCircleShape", ExactSpelling = true)]
    private static extern Shape b2CreateCircleShape(Body bodyId, in ShapeDefInternal def, in Circle circle);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Shape b2CreateSegmentShape(Body bodyId, in ShapeDefInternal def, in Segment segment) => b2CreateSegmentShapeFunction.Pointer(bodyId, def, segment);

    private static class b2CreateSegmentShapeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, in ShapeDefInternal, in Segment, Shape> Pointer =
            (delegate* unmanaged[Cdecl]<Body, in ShapeDefInternal, in Segment, Shape>)NativeInterop.GetExport("b2CreateSegmentShape");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreateSegmentShape", ExactSpelling = true)]
    private static extern Shape b2CreateSegmentShape(Body bodyId, in ShapeDefInternal def, in Segment segment);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Shape b2CreateCapsuleShape(Body bodyId, in ShapeDefInternal def, in Capsule capsule) => b2CreateCapsuleShapeFunction.Pointer(bodyId, def, capsule);

    private static class b2CreateCapsuleShapeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, in ShapeDefInternal, in Capsule, Shape> Pointer =
            (delegate* unmanaged[Cdecl]<Body, in ShapeDefInternal, in Capsule, Shape>)NativeInterop.GetExport("b2CreateCapsuleShape");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreateCapsuleShape", ExactSpelling = true)]
    private static extern Shape b2CreateCapsuleShape(Body bodyId, in ShapeDefInternal def, in Capsule capsule);
#endif

#if NET5_0_OR_GREATER
    private static unsafe Shape b2CreatePolygonShape(Body bodyId, in ShapeDefInternal def, in Polygon polygon) => b2CreatePolygonShapeFunction.Pointer(bodyId, def, polygon);

    private static class b2CreatePolygonShapeFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, in ShapeDefInternal, in Polygon, Shape> Pointer =
            (delegate* unmanaged[Cdecl]<Body, in ShapeDefInternal, in Polygon, Shape>)NativeInterop.GetExport("b2CreatePolygonShape");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreatePolygonShape", ExactSpelling = true)]
    private static extern Shape b2CreatePolygonShape(Body bodyId, in ShapeDefInternal def, in Polygon polygon);
#endif

#if NET5_0_OR_GREATER
    private static unsafe ChainShapeId b2CreateChain(Body bodyId, in ChainDefInternal def) => b2CreateChainFunction.Pointer(bodyId, def);

    private static class b2CreateChainFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, in ChainDefInternal, ChainShapeId> Pointer =
            (delegate* unmanaged[Cdecl]<Body, in ChainDefInternal, ChainShapeId>)NativeInterop.GetExport("b2CreateChain");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2CreateChain", ExactSpelling = true)]
    private static extern ChainShapeId b2CreateChain(Body bodyId, in ChainDefInternal def);
#endif

#if NET5_0_OR_GREATER
    private static unsafe MotionLocks b2Body_GetMotionLocks(Body body) => b2Body_GetMotionLocksFunction.Pointer(body);

    private static class b2Body_GetMotionLocksFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, MotionLocks> Pointer =
            (delegate* unmanaged[Cdecl]<Body, MotionLocks>)NativeInterop.GetExport("b2Body_GetMotionLocks");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetMotionLocks", ExactSpelling = true)]
    private static extern MotionLocks b2Body_GetMotionLocks(Body body);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_SetMotionLocks(Body body, MotionLocks locks) => b2Body_SetMotionLocksFunction.Pointer(body, locks);

    private static class b2Body_SetMotionLocksFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, MotionLocks, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, MotionLocks, void>)NativeInterop.GetExport("b2Body_SetMotionLocks");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetMotionLocks", ExactSpelling = true)]
    private static extern void b2Body_SetMotionLocks(Body body, MotionLocks locks);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Body_GetSafetyFactor(Body body) => b2Body_GetSafetyFactorFunction.Pointer(body);

    private static class b2Body_GetSafetyFactorFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float>)NativeInterop.GetExport("b2Body_GetSafetyFactor");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetSafetyFactor", ExactSpelling = true)]
    private static extern float b2Body_GetSafetyFactor(Body body);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_SetSafetyFactor(Body body, float value) => b2Body_SetSafetyFactorFunction.Pointer(body, value);

    private static class b2Body_SetSafetyFactorFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float, void>)NativeInterop.GetExport("b2Body_SetSafetyFactor");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_SetSafetyFactor", ExactSpelling = true)]
    private static extern void b2Body_SetSafetyFactor(Body body, float value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe byte b2Body_IsContactRecyclingEnabled(Body body) => b2Body_IsContactRecyclingEnabledFunction.Pointer(body);

    private static class b2Body_IsContactRecyclingEnabledFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, byte> Pointer =
            (delegate* unmanaged[Cdecl]<Body, byte>)NativeInterop.GetExport("b2Body_IsContactRecyclingEnabled");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_IsContactRecyclingEnabled", ExactSpelling = true)]
    private static extern byte b2Body_IsContactRecyclingEnabled(Body body);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_EnableContactRecycling(Body body, byte value) => b2Body_EnableContactRecyclingFunction.Pointer(body, value);

    private static class b2Body_EnableContactRecyclingFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, byte, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, byte, void>)NativeInterop.GetExport("b2Body_EnableContactRecycling");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_EnableContactRecycling", ExactSpelling = true)]
    private static extern void b2Body_EnableContactRecycling(Body body, byte value);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Body_GetMinExtent(Body body) => b2Body_GetMinExtentFunction.Pointer(body);

    private static class b2Body_GetMinExtentFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float>)NativeInterop.GetExport("b2Body_GetMinExtent");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetMinExtent", ExactSpelling = true)]
    private static extern float b2Body_GetMinExtent(Body body);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Body_GetMaxExtent(Body body) => b2Body_GetMaxExtentFunction.Pointer(body);

    private static class b2Body_GetMaxExtentFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float>)NativeInterop.GetExport("b2Body_GetMaxExtent");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetMaxExtent", ExactSpelling = true)]
    private static extern float b2Body_GetMaxExtent(Body body);
#endif

#if NET5_0_OR_GREATER
    private static unsafe float b2Body_GetMaxExtentFromOrigin(Body body) => b2Body_GetMaxExtentFromOriginFunction.Pointer(body);

    private static class b2Body_GetMaxExtentFromOriginFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, float> Pointer =
            (delegate* unmanaged[Cdecl]<Body, float>)NativeInterop.GetExport("b2Body_GetMaxExtentFromOrigin");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_GetMaxExtentFromOrigin", ExactSpelling = true)]
    private static extern float b2Body_GetMaxExtentFromOrigin(Body body);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_ClearForces(Body body) => b2Body_ClearForcesFunction.Pointer(body);

    private static class b2Body_ClearForcesFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, void>)NativeInterop.GetExport("b2Body_ClearForces");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_ClearForces", ExactSpelling = true)]
    private static extern void b2Body_ClearForces(Body body);
#endif

#if NET5_0_OR_GREATER
    private static unsafe void b2Body_WakeTouching(Body body) => b2Body_WakeTouchingFunction.Pointer(body);

    private static class b2Body_WakeTouchingFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<Body, void> Pointer =
            (delegate* unmanaged[Cdecl]<Body, void>)NativeInterop.GetExport("b2Body_WakeTouching");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Body_WakeTouching", ExactSpelling = true)]
    private static extern void b2Body_WakeTouching(Body body);
#endif
}
