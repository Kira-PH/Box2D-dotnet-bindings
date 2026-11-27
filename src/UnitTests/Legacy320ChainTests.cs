using Box2D;
using System.Numerics;

namespace UnitTests;

[Collection("Sequential")]
public class Legacy320ChainTests
{
    [Fact]
    public void OpenChain_MaterialGettersRetainTheLeadingGhostMaterial()
    {
        World world = new(new WorldDef());
        try
        {
            ChainDef definition = new(new[] { new Vector2(3, 0), new Vector2(2, 0), new Vector2(1, 0), Vector2.Zero });
            definition.Materials = new SurfaceMaterial[]
            {
                new() { Friction = 0.1f, Restitution = 0.2f, UserMaterialId = 10 },
                new() { Friction = 0.3f, Restitution = 0.4f, UserMaterialId = 20 },
                new(), new()
            };
            ChainShape chain = world.CreateBody(new BodyDef()).CreateChain(definition);
            Assert.Equal(1, chain.Segments.Length);
            Assert.Equal(0.1f, chain.Friction);
            Assert.Equal(0.2f, chain.Restitution);
            Assert.Equal(10, chain.Material);
            Assert.Equal(0.3f, chain.Segments[0].Friction);
            chain.Friction = 0.7f; chain.Restitution = 0.8f; chain.Material = 30;
            Assert.Equal(0.7f, chain.Friction); Assert.Equal(0.8f, chain.Restitution); Assert.Equal(30, chain.Material);
            Assert.Equal(0.7f, chain.Segments[0].Friction);
            Assert.Equal(0.8f, chain.Segments[0].Restitution);
            Assert.Equal(30, chain.Segments[0].Material);
        }
        finally { world.Destroy(); }
    }
}
