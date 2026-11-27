using Box2D;

namespace UnitTests;

[Collection("Sequential")]
public class BodyNameTests
{
    [Theory]
    [InlineData("abcdefghij", "abcdefghij")]
    [InlineData("abcdefghijklmno", "abcdefghij")]
    [InlineData("abcdefghijklmnopqrstuvwxyz0123456789", "abcdefghij")]
    [InlineData("café雪", "caf??")]
    [InlineData("é123456789Z", "?123456789")]
    [InlineData("before\0after", "before")]
    [InlineData("", "")]
    [InlineData(null, null)]
    public void DefinitionName_UsesTenByteAsciiBuffer(string? input, string? expected)
    {
        BodyDef definition = new() { Name = "previous" };
        definition.Name = input;
        Assert.Equal(expected, definition.Name);

        World world = new(new WorldDef());
        try
        {
            Body body = world.CreateBody(definition);
            Assert.Equal(expected ?? "", body.Name);

            // Definitions can be reused or renamed without changing existing bodies.
            definition.Name = "replacement";
            Assert.Equal(expected ?? "", body.Name);
        }
        finally { world.Destroy(); }
    }

    [Theory]
    [InlineData("abcdefghij", "abcdefghij")]
    [InlineData("abcdefghijklmno", "abcdefghij")]
    [InlineData("café雪", "caf??")]
    [InlineData("é123456789Z", "?123456789")]
    [InlineData("before\0after", "before")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void BodyName_UsesTenByteAsciiBuffer(string? input, string expected)
    {
        World world = new(new WorldDef());
        try
        {
            Body body = world.CreateBody(new BodyDef { Name = "previous" });
            body.Name = input;
            Assert.Equal(expected, body.Name);
            body.Name = "short";
            Assert.Equal("short", body.Name);
            body.Name = null;
            Assert.Equal("", body.Name);
        }
        finally { world.Destroy(); }
    }
}
