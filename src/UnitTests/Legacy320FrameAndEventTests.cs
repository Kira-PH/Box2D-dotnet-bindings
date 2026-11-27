using Box2D;
using System.Numerics;
using System.Reflection;

namespace UnitTests;

[Collection("Sequential")]
public class Legacy320FrameAndEventTests
{
    [Fact]
    public void PrismaticAxis_DoesNotChangeTheReferenceAngle()
    {
        World world = new(new WorldDef());
        try
        {
            Body a = world.CreateBody(new BodyDef());
            Body b = world.CreateBody(new BodyDef { Type = BodyType.Dynamic });
            PrismaticJointDef definition = new() { BodyA = a, BodyB = b, LocalAxisA = Vector2.UnitY };
            PrismaticJoint joint = world.CreateJoint(definition);
            Assert.Equal(Vector2.UnitY.X, joint.LocalAxisA.X, 5);
            Assert.Equal(Vector2.UnitY.Y, joint.LocalAxisA.Y, 5);
            Assert.Equal(0, joint.ReferenceAngle, 5);
            joint.ReferenceAngle = 0.3f;
            joint.LocalAxisA = Vector2.UnitX;
            Assert.Equal(0.3f, joint.ReferenceAngle, 5);
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public void ContactBeginEvent_ExposesTheOriginalManifoldField()
    {
        var property = typeof(ContactBeginTouchEvent).GetProperty("Manifold");
        if (property != null)
        {
            Assert.Equal(typeof(Manifold), property.PropertyType);
            Assert.True(property.GetCustomAttribute<ObsoleteAttribute>()!.IsError);
            var exception = Assert.Throws<TargetInvocationException>(() => property.GetValue(default(ContactBeginTouchEvent)));
            Assert.IsType<NotSupportedException>(exception.InnerException);
            return;
        }
        var field = typeof(ContactBeginTouchEvent).GetField("Manifold");
        Assert.NotNull(field);
        Assert.Equal(typeof(Manifold), field.FieldType);
        Assert.True(field.IsInitOnly);
        if (Core.GetVersion().Minor >= 2)
        {
            Assert.True(field.GetCustomAttribute<ObsoleteAttribute>()!.IsError);
            return;
        }
        World world = new(new WorldDef { Gravity = Vector2.Zero });
        try
        {
            Body a = world.CreateBody(new BodyDef());
            Body b = world.CreateBody(new BodyDef { Type = BodyType.Dynamic, Position = new Vector2(1.5f, 0) });
            ShapeDef definition = new() { EnableContactEvents = true };
            a.CreateShape(definition, new Circle(Vector2.Zero, 1));
            b.CreateShape(definition, new Circle(Vector2.Zero, 1));
            world.Step();
            var begin = world.ContactEvents.BeginEvents;
            Assert.Equal(1, begin.Length);
            Manifold manifold = (Manifold)field.GetValue(begin[0])!;
            Assert.Equal(1, manifold.Points.Length);
            Assert.Equal(0, manifold.Points[0].NormalImpulse);
        }
        finally { world.Destroy(); }
    }
}
