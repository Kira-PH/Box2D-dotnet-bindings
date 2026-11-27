using Box2D;

namespace UnitTests;

[Collection("Sequential")]
public class Box2DVersionTest
{
    [Fact]
    public void CheckVersion()
    {
        string? error = null;
        Core.SetAssertFunction((condition, name, number) =>
        {
            error = condition;
            return 0;
        });
        
        var version = Core.GetVersion();
        string versionString = $"v{version.Major}.{version.Minor}.{version.Revision}";
        Assert.Equal("v3.2.0", versionString);
        
        if (error is not null) Assert.Fail(error);
    }
    
}