using Box2D;

namespace UnitTests;

public class Legacy320JointTypeTests
{
    [Theory]
    [InlineData("Distance", 0)]
    [InlineData("Motor", 2)]
    [InlineData("Mouse", 3)]
    [InlineData("Filter", 1)]
    [InlineData("Prismatic", 4)]
    [InlineData("Revolute", 5)]
    [InlineData("Weld", 6)]
    [InlineData("Wheel", 7)]
    public void ExistingManagedJointTypeValues_RemainStable(string name, int expected)
    {
        Assert.Equal(expected, Convert.ToInt32(Enum.Parse(typeof(JointType), name)));
    }
}
