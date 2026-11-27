using Box2D;
using System.Numerics;

namespace UnitTests;

[Collection("Sequential")]
public class Legacy320QueryTests
{
    [Fact]
    public void CircleRayCast_InitialOverlapIsReported()
    {
        Circle circle = new(Vector2.Zero, 1);
        RayCastInput ray = new() { Origin = Vector2.Zero, Translation = new Vector2(10, 0), MaxFraction = 1 };
        Assert.True(circle.RayCast(ray).Hit);
    }

    [Fact]
    public void WorldClosestRay_SkipsInitialOverlapAndFindsNextShape()
    {
        World world = new(new WorldDef());
        try
        {
            Body body = world.CreateBody(new BodyDef());
            body.CreateShape(new ShapeDef(), new Circle(Vector2.Zero, 1));
            Shape next = body.CreateShape(new ShapeDef(), new Circle(new Vector2(5, 0), 1));
            var result = world.CastRayClosest(Vector2.Zero, new Vector2(10, 0), new QueryFilter());
            Assert.True(result.Hit);
            Assert.Equal(next, result.Shape);
            Assert.Equal(0.4f, result.Fraction, 4);
        }
        finally { world.Destroy(); }
    }
}
