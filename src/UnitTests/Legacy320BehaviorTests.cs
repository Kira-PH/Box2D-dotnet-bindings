using Box2D;
using System.Numerics;
using System.Reflection;

namespace UnitTests;

// Characterizations recorded against Box2D 3.1.1 before the 3.2 migration.
[Collection("Sequential")]
public class Legacy320BehaviorTests
{
    [Fact]
    public void WorldDefinition_PreservesConfiguredSpeedAndContactSettings()
    {
        WorldDef definition = new(Vector2.Zero, maxContactPushSpeed: 7, maximumLinearSpeed: 125);
        Assert.Equal(7, definition.MaxContactPushSpeed);
        Assert.Equal(125, definition.MaximumLinearSpeed);
        World world = new(definition);
        try { Assert.Equal(125, world.MaximumLinearSpeed); }
        finally { world.Destroy(); }
    }

    [Fact]
    public void Body_FixedRotationSleepAndMassUpdates()
    {
        World world = new(new WorldDef());
        try
        {
            Body body = world.CreateBody(new BodyDef { Type = BodyType.Dynamic, FixedRotation = true });
            body.CreateShape(new ShapeDef { Density = 2 }, new Circle(Vector2.Zero, 1));
            Assert.True(body.FixedRotation);
            body.FixedRotation = false;
            Assert.False(body.FixedRotation);
            body.SleepEnabled = false;
            Assert.False(body.SleepEnabled);
            body.ApplyMassFromShapes();
            Assert.Equal(2 * MathF.PI, body.MassData.Mass, 4);
            Assert.Equal(Vector2.Zero, body.LocalCenterOfMass);
            Assert.True(body.AABB.Width >= 2);
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public void Shape_MaterialIdAndSurfaceMaterialRoundTrip()
    {
        World world = new(new WorldDef());
        try
        {
            Body body = world.CreateBody(new BodyDef());
            Shape shape = body.CreateShape(new ShapeDef(), new Circle(Vector2.Zero, 1));
            shape.Material = 123;
            Assert.Equal(123, shape.Material);
            SurfaceMaterial material = new() { Friction = 0.7f, UserMaterialId = 456 };
            shape.SurfaceMaterial = material;
            Assert.Equal(456, shape.SurfaceMaterial.UserMaterialId);
            Assert.Equal(0.7f, shape.Friction);
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public void Collision_ManifoldPointsAreInWorldCoordinates()
    {
        Circle circle = new(Vector2.Zero, 1);
        Transform first = new(new Vector2(10, 20), Rotation.Identity);
        Transform second = new(new Vector2(11.5f, 20), Rotation.Identity);
        Manifold manifold = Collision.Collide(circle, first, circle, second);
        Assert.Single(manifold.Points.ToArray());
        Assert.Equal(Vector2.UnitX, manifold.Normal);
        var oldPoint = typeof(ManifoldPoint).GetField("Point");
        if (oldPoint != null)
            Assert.Equal(new Vector2(10.75f, 20), oldPoint.GetValue(manifold.Points[0]));
        else
        {
            var property = typeof(ManifoldPoint).GetProperty("Point")!;
            Assert.True(property.GetCustomAttribute<ObsoleteAttribute>()!.IsError);
            Assert.Equal(new Vector2(0.75f, 0), manifold.Points[0].AnchorA);
            Assert.Equal(new Vector2(-0.75f, 0), manifold.Points[0].AnchorB);
        }
        Assert.Equal(-0.5f, manifold.Points[0].Separation, 4);
    }

    [Fact]
    public void Geometry_PointTestsRayCastsAndBounds()
    {
        Circle circle = new(Vector2.Zero, 1);
        Assert.True(circle.TestPoint(Vector2.Zero));
        Assert.False(circle.TestPoint(new Vector2(2, 0)));
        Transform transform = new(new Vector2(10, 20), Rotation.Identity);
        AABB bounds = circle.ComputeAABB(transform);
        if (Core.GetVersion().Minor == 1)
        {
            // The existing binding incorrectly passes the native transform by reference.
            Assert.Equal(new Vector2(-1), bounds.LowerBound);
            Assert.Equal(Vector2.One, bounds.UpperBound);
        }
        else
        {
            Assert.Equal(new Vector2(9, 19), bounds.LowerBound);
            Assert.Equal(new Vector2(11, 21), bounds.UpperBound);
        }
        RayCastInput input = new() { Origin = new Vector2(-2, 0), Translation = new Vector2(4, 0), MaxFraction = 1 };
        CastOutput output = circle.RayCast(input);
        Assert.True(output.Hit);
        Assert.Equal(0.25f, output.Fraction, 4);
        Assert.Equal(new Vector2(-1, 0), output.Point);
    }

    [Fact]
    public void Distance_UsesBothWorldTransforms()
    {
        DistanceInput input = new(
            Core.MakeProxy(new Circle(Vector2.Zero, 1)), Core.MakeProxy(new Circle(Vector2.Zero, 1)),
            new Transform(new Vector2(10, 20), Rotation.Identity),
            new Transform(new Vector2(15, 20), Rotation.Identity), true);
        SimplexCache cache = new();
        DistanceOutput result = Core.ShapeDistance(input, ref cache, ReadOnlySpan<Simplex>.Empty);
        Assert.Equal(3, result.Distance, 4);
        Assert.Equal(new Vector2(11, 20), result.PointA);
        Assert.Equal(new Vector2(14, 20), result.PointB);
    }

    [Theory]
    [InlineData("DistanceJointDef")]
    [InlineData("MotorJointDef")]
    [InlineData("MouseJointDef")]
    [InlineData("FilterJointDef")]
    [InlineData("PrismaticJointDef")]
    [InlineData("RevoluteJointDef")]
    [InlineData("WeldJointDef")]
    [InlineData("WheelJointDef")]
    public void JointDefinitions_ExposeBodiesAndLegacyAnchorConfiguration(string name)
    {
        Type type = typeof(World).Assembly.GetType("Box2D." + name)!;
        if (name == "FilterJointDef" && Core.GetVersion().Minor == 1)
        {
            // Existing 3.1 binding refers to the nonexistent b2DefaultNullJointDef.
            Assert.ThrowsAny<Exception>(() => Activator.CreateInstance(type));
            return;
        }
        if (Core.GetVersion().Minor >= 2 && name is "MouseJointDef" or "MotorJointDef")
        {
            var obsolete = type.GetCustomAttribute<ObsoleteAttribute>() ?? type.GetConstructor(Type.EmptyTypes)!.GetCustomAttribute<ObsoleteAttribute>();
            Assert.True(obsolete!.IsError);
            return;
        }
        object definition = Activator.CreateInstance(type)!;
        Assert.NotNull(type.GetProperty("BodyA"));
        Assert.NotNull(type.GetProperty("BodyB"));
        Assert.NotNull(type.GetProperty("UserData"));
        if (name != "FilterJointDef") Assert.NotNull(type.GetProperty("CollideConnected"));
        if (name is not ("MotorJointDef" or "MouseJointDef" or "FilterJointDef"))
        {
            Assert.NotNull(type.GetProperty("LocalAnchorA"));
            Assert.NotNull(type.GetProperty("LocalAnchorB"));
        }
        GC.KeepAlive(definition);
    }

    [Fact]
    public void DistanceJoint_RestLengthLimitsAndMotorSpeedRoundTrip()
    {
        World world = new(new WorldDef());
        try
        {
            Body first = world.CreateBody(new BodyDef());
            Body second = world.CreateBody(new BodyDef { Type = BodyType.Dynamic, Position = new Vector2(3, 0) });
            DistanceJoint joint = world.CreateJoint(new DistanceJointDef(first, second, Vector2.Zero, Vector2.Zero) { Length = 3 });
            Assert.Equal(3, joint.Length);
            joint.Length = 4;
            Assert.Equal(4, joint.Length);
            joint.SetLengthRange(2, 6);
            Assert.Equal(2, joint.MinLength);
            Assert.Equal(6, joint.MaxLength);
            joint.MotorSpeed = 1.5f;
            Assert.Equal(1.5f, joint.MotorSpeed);
            joint.Destroy();
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public void DynamicTree_ProxyLifecycleAndBounds()
    {
        DynamicTree tree = DynamicTree.Create();
        try
        {
            AABB bounds = new(Vector2.Zero, Vector2.One);
            int proxy = tree.CreateProxy(bounds, 1, 123);
            Assert.Equal(1, tree.ProxyCount);
            Assert.Equal(123UL, tree.GetUserData(proxy));
            Assert.Equal(bounds, tree.GetAABB(proxy));
            Assert.True(tree.ByteCount > 0);
            var nodes = typeof(DynamicTree).GetProperty("Nodes")!;
            if (Core.GetVersion().Minor >= 2) Assert.True(nodes.GetCustomAttribute<ObsoleteAttribute>()!.IsError);
            tree.MoveProxy(proxy, new AABB(Vector2.One, new Vector2(2)));
            Assert.Equal(Vector2.One, tree.GetAABB(proxy).LowerBound);
            tree.DestroyProxy(proxy);
            Assert.Equal(0, tree.ProxyCount);
        }
        finally { tree.Destroy(); }
    }

    [Fact]
    public void LegacyCallbackSignatures_AreRecorded()
    {
        var task = typeof(TaskCallback).GetMethod("Invoke")!;
        Assert.Equal(typeof(void), task.ReturnType);
        Assert.Equal(new[] { typeof(int), typeof(int), typeof(uint), typeof(nint) }, task.GetParameters().Select(p => p.ParameterType));
        Assert.Equal(5, typeof(EnqueueTaskCallback).GetMethod("Invoke")!.GetParameters().Length);
        Assert.Equal(typeof(bool), typeof(PreSolveCallback).GetMethod("Invoke")!.ReturnType);
        Assert.Equal(typeof(int), typeof(FrictionCallback).GetMethod("Invoke")!.GetParameters()[1].ParameterType);
    }

    [Fact]
    public void Statistics_ReturnNonnegativeMemoryAndBodyCount()
    {
        World world = new(new WorldDef());
        try
        {
            world.CreateBody(new BodyDef());
            Assert.Equal(1, world.Counters.BodyCount);
            Assert.True(world.Counters.ByteCount > 0);
            Assert.True(Stats.GetAllocatedBytes() > 0);
        }
        finally { world.Destroy(); }
    }
}
