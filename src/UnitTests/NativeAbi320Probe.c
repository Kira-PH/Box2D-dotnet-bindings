#include <stdio.h>
#include <stddef.h>
#include <box2d/box2d.h>
#define S(T) printf(#T " %zu\n", sizeof(T))
#define O(T,F) printf(#T "." #F " %zu\n", offsetof(T,F))
int main(void) {
S(b2Vec2);S(b2Pos);
S(b2WorldDef);S(b2BodyDef);S(b2ShapeDef);S(b2ChainDef);S(b2JointDef);S(b2DistanceJointDef);S(b2MotorJointDef);S(b2MoverJointDef);S(b2PogoJointDef);S(b2PrismaticJointDef);S(b2RevoluteJointDef);S(b2WeldJointDef);S(b2WheelJointDef);S(b2FilterJointDef);
S(b2SurfaceMaterial);S(b2MotionLocks);S(b2Capacity);S(b2Profile);S(b2Counters);S(b2Manifold);S(b2ManifoldPoint);S(b2LocalManifold);S(b2LocalManifoldPoint);S(b2ContactId);S(b2ContactData);S(b2ContactBeginTouchEvent);S(b2ContactEvents);S(b2ContactEndTouchEvent);S(b2ContactHitEvent);S(b2BodyMoveEvent);S(b2DebugDraw);S(b2TOIOutput);S(b2DistanceInput);S(b2ShapeCastPairInput);
O(b2WorldDef,gravity);O(b2WorldDef,restitutionIterations);O(b2WorldDef,frictionCallback);O(b2WorldDef,enqueueTask);O(b2WorldDef,capacity);O(b2WorldDef,internalValue);O(b2BodyDef,motionLocks);O(b2DebugDraw,context);O(b2ContactData,manifold);O(b2SurfaceMaterial,userMaterialId);O(b2SurfaceMaterial,customColor);
O(b2ContactBeginTouchEvent,contactId);O(b2ContactEvents,beginCount);O(b2ContactEvents,hitCount);
O(b2Manifold,points);O(b2Manifold,pointCount);O(b2ManifoldPoint,anchorA);O(b2ManifoldPoint,baseSeparation);O(b2ManifoldPoint,id);O(b2ManifoldPoint,persisted);
O(b2Counters,byteCount);O(b2Counters,bodyCount);O(b2Counters,colorCounts);O(b2Counters,awakeContactCount);O(b2Counters,recycledContactCount);
}
