using Box2D;
using System.Numerics;
using System.Reflection;

namespace UnitTests;

[Collection("Sequential")]
public class Legacy320CallbackTests
{
    [Fact]
    public void GlobalFiltering_PreviouslyAppliedWithoutShapeOptIn()
    {
        var setter = typeof(World).GetMethod("SetCustomFilterCallback", new[] { typeof(CustomFilterNintCallback), typeof(nint) })!;
        if (Core.GetVersion().Minor >= 2)
        {
            Assert.True(setter.GetCustomAttribute<ObsoleteAttribute>()!.IsError);
            return;
        }
        int calls = 0;
        CustomFilterNintCallback callback = (a, b, data) => { calls++; return false; };
        World world = new(new WorldDef());
        try
        {
            setter.Invoke(world, new object[] { callback, (nint)0 });
            AddTouchingCircles(world);
            world.Step();
            Assert.True(calls > 0);
        }
        finally { world.Destroy(); GC.KeepAlive(callback); }
    }

    [Fact]
    public void BooleanPreSolve_PreviouslyDisabledContactsByReturningFalse()
    {
        var setter = typeof(World).GetMethod("SetPreSolveCallback", new[] { typeof(PreSolveNintCallback), typeof(nint) })!;
        if (Core.GetVersion().Minor >= 2)
        {
            Assert.True(setter.GetCustomAttribute<ObsoleteAttribute>()!.IsError);
            return;
        }
        int calls = 0;
        PreSolveNintCallback callback = (a, b, manifold, context) => { calls++; return false; };
        World world = new(new WorldDef());
        try
        {
            setter.Invoke(world, new object[] { callback, (nint)0 });
            AddTouchingCircles(world, true);
            world.Step();
            Assert.True(calls > 0);
        }
        finally { world.Destroy(); GC.KeepAlive(callback); }
    }

    [Fact]
    public void DebugDraw_SolidCircleDelegateReceivesWorldCenter()
    {
        World world = new(new WorldDef());
        try
        {
            Body body = world.CreateBody(new BodyDef { Position = new Vector2(10, 20) });
            body.CreateShape(new ShapeDef(), new Circle(new Vector2(2, 3), 1));
            Vector2? center = null;
            DebugDrawUnsafe draw = new() { DrawShapes = true };
            draw.DrawSolidCircle = (transform, radius, color, context) => center = transform.Position;
            world.Draw(draw);
            Assert.Equal(new Vector2(12, 23), center);
        }
        finally { world.Destroy(); }
    }

    private static void AddTouchingCircles(World world, bool preSolve = false)
    {
        Body first = world.CreateBody(new BodyDef());
        Body second = world.CreateBody(new BodyDef { Type = BodyType.Dynamic, Position = new Vector2(1.5f, 0) });
        ShapeDef definition = new() { EnablePreSolveEvents = preSolve };
        first.CreateShape(definition, new Circle(Vector2.Zero, 1));
        second.CreateShape(definition, new Circle(Vector2.Zero, 1));
    }
}
