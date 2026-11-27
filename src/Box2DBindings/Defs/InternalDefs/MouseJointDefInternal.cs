using System;
using System.Runtime.InteropServices;

namespace Box2D;

//! \internal
[StructLayout(LayoutKind.Sequential)]
struct MouseJointDefInternal
{
    private static MouseJointDefInternal b2DefaultMouseJointDef() => throw new NotSupportedException("Mouse joints were removed; use a linear spring motor joint.");
    
    internal Body BodyA;
    
    internal Body BodyB;

    internal Vec2 Target;

    internal float Hertz;

    internal float DampingRatio;

    internal float MaxForce;

    internal byte CollideConnected;

    internal nint UserData;

    // ReSharper disable once PrivateFieldCanBeConvertedToLocalVariable
    private readonly int internalValue;
    
    private static MouseJointDefInternal Default => b2DefaultMouseJointDef();
    
    public MouseJointDefInternal()
    {
        this = Default;
    }
}