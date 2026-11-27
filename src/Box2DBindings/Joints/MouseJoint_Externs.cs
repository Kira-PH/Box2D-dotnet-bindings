using System;

namespace Box2D;
public partial class MouseJoint
{
    private static void b2MouseJoint_SetTarget(JointId jointId, Vec2 target) => throw new NotSupportedException("Mouse joints were removed; use a linear spring motor joint.");

    private static Vec2 b2MouseJoint_GetTarget(JointId jointId) => throw new NotSupportedException("Mouse joints were removed; use a linear spring motor joint.");

    private static void b2MouseJoint_SetSpringHertz(JointId jointId, float hertz) => throw new NotSupportedException("Mouse joints were removed; use a linear spring motor joint.");

    private static float b2MouseJoint_GetSpringHertz(JointId jointId) => throw new NotSupportedException("Mouse joints were removed; use a linear spring motor joint.");

    private static void b2MouseJoint_SetSpringDampingRatio(JointId jointId, float ratio) => throw new NotSupportedException("Mouse joints were removed; use a linear spring motor joint.");

    private static float b2MouseJoint_GetSpringDampingRatio(JointId jointId) => throw new NotSupportedException("Mouse joints were removed; use a linear spring motor joint.");

    private static void b2MouseJoint_SetMaxForce(JointId jointId, float maxForce) => throw new NotSupportedException("Mouse joints were removed; use a linear spring motor joint.");

    private static float b2MouseJoint_GetMaxForce(JointId jointId) => throw new NotSupportedException("Mouse joints were removed; use a linear spring motor joint.");
}
