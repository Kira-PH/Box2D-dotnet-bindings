using Box2D;
using System.Numerics;

namespace UnitTests;

[Collection("Sequential")]
public class Legacy320DebugImpulseTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ImpulseDrawing_UsesImpulseLengthsRatherThanForceLengths(bool bounded)
    {
        World world = new(new WorldDef());
        try
        {
            Body ground = world.CreateBody(new BodyDef());
            ground.CreateShape(new ShapeDef(), Polygon.MakeBox(10, 0.5f));
            Body body = world.CreateBody(new BodyDef { Type = BodyType.Dynamic, Position = new Vector2(0, 1.4f), LinearVelocity = new Vector2(1, -2) });
            body.CreateShape(new ShapeDef(), new Circle(Vector2.Zero, 1));
            for (int i = 0; i < 5; i++) world.Step();
            Manifold contact = body.Contacts[0].Manifold;
            var point = contact.Points[0];
            Assert.True(point.TotalNormalImpulse > 0);
            float normalLength = -1, frictionLength = -1;
            DebugDrawUnsafe draw = new() { DrawContacts = true, DrawContactNormals = false, DrawContactFeatures = true, DrawContactImpulses = true, DrawFrictionImpulses = true, UseDrawingBounds = bounded, DrawingBounds = new AABB(new Vector2(-100), new Vector2(100)) };
            draw.DrawSegment = (a, b, color, context) =>
            {
                if (color == HexColor.Magenta) normalLength = Vector2.Distance(a, b);
                if (color == HexColor.Yellow) frictionLength = Vector2.Distance(a, b);
            };
            world.Draw(draw);
            Assert.Equal(bounded ? point.NormalImpulse : point.TotalNormalImpulse, normalLength, 4);
            Assert.Equal(MathF.Abs(point.TangentImpulse), frictionLength, 4);
        }
        finally { world.Destroy(); }
    }
}
