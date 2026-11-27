using Box2D;
using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.InteropServices;
using Vec2Alias = System.Numerics.Vector2;

namespace UnitTests;

[Collection("Sequential")]
public class Box2D320Tests
{
    [Fact]
    public void WorldSettings_RestitutionCapacityAndWorkerCountRoundTrip()
    {
        WorldDef definition = new() { Gravity = Vec2Alias.Zero, RestitutionIterations = 3, NativeWorkerCount = 1, ContactSpeed = 5 };
        definition.Capacity.DynamicBodyCount = 32;
        definition.Capacity.DynamicShapeCount = 32;
        World world = new(definition);
        try
        {
            Assert.Equal(3, world.RestitutionIterations);
            world.RestitutionIterations = 4;
            Assert.Equal(4, world.RestitutionIterations);
            world.RestitutionPropagationEnabled = true;
            Assert.True(world.RestitutionPropagationEnabled);
            Assert.Equal(1, world.WorkerCount);
            world.ContactRecycleDistance = 0.02f;
            Assert.Equal(0.02f, world.ContactRecycleDistance);
            for (int i = 0; i < 33; i++) world.CreateBody(new BodyDef { Type = BodyType.Dynamic });
            world.Step();
            Assert.True(world.MaxCapacity.DynamicBodyCount >= 33);
            Assert.Equal(24, world.Counters.ConstraintColorCounts.Length);
            Assert.True(world.Counters.AllocatedByteCount > 0);
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public void MaterialMixing_RetainsAll64IdentifierBits()
    {
        const ulong firstId = (1UL << 48) + 123;
        const ulong secondId = (1UL << 56) + 456;
        ConcurrentQueue<ulong> observed = new();
        WorldDef definition = new() { Gravity = Vec2Alias.Zero, NativeWorkerCount = 1 };
        definition.FrictionMixing = (a, ia, b, ib) => { observed.Enqueue(ia); observed.Enqueue(ib); return 0.5f; };
        World world = new(definition);
        try
        {
            Body first = world.CreateBody(new BodyDef());
            Body second = world.CreateBody(new BodyDef { Type = BodyType.Dynamic, Position = new Vec2Alias(1.5f, 0) });
            SurfaceMaterial a = new() { UserMaterial = firstId };
            SurfaceMaterial b = new() { UserMaterial = secondId };
            first.CreateShape(new ShapeDef { Material = a }, new Circle(Vec2Alias.Zero, 1));
            Shape shape = second.CreateShape(new ShapeDef { Material = b }, new Circle(Vec2Alias.Zero, 1));
            Assert.Equal(secondId, shape.UserMaterial);
            Assert.Equal(secondId, shape.SurfaceMaterial.UserMaterial);
            GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
            world.Step();
            Assert.Contains(firstId, observed);
            Assert.Contains(secondId, observed);
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public void MotionLocks_ChangingLegacyRotationDoesNotClearLinearLocks()
    {
        World world = new(new WorldDef { NativeWorkerCount = 1 });
        try
        {
            Body body = world.CreateBody(new BodyDef { Type = BodyType.Dynamic, MotionLocks = new MotionLocks { LinearX = true, AngularZ = true } });
#pragma warning disable CS0618 // Deliberately exercise the compatibility shim.
            body.FixedRotation = false;
#pragma warning restore CS0618
            Assert.True(body.MotionLocks.LinearX);
            Assert.False(body.MotionLocks.AngularZ);
            body.SafetyFactor = 0.2f;
            Assert.Equal(0.2f, body.SafetyFactor);
            body.ContactRecyclingEnabled = false;
            Assert.False(body.ContactRecyclingEnabled);
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public void RelativeCollisionAndDistance_ReturnLocalCoordinates()
    {
        Circle circle = new(Vec2Alias.Zero, 1);
        LocalManifold manifold = Collision.Collide(circle, circle, new Transform(new Vec2Alias(1.5f, 0), Rotation.Identity));
        Assert.Equal(1, manifold.PointCount);
        Assert.Equal(Vec2Alias.UnitX, manifold.Normal);
        Assert.Equal(new Vec2Alias(0.75f, 0), manifold.Points[0].Point);
        ShapeDistanceInput input = new()
        {
            ProxyA = Core.MakeProxy(circle), ProxyB = Core.MakeProxy(circle),
            Transform = new Transform(new Vec2Alias(5, 0), Rotation.Identity), UseRadii = true
        };
        SimplexCache cache = default;
        var result = Core.ComputeShapeDistance(input, ref cache, ReadOnlySpan<Simplex>.Empty);
        Assert.Equal(3, result.Distance, 4);
        Assert.Equal(Vec2Alias.UnitX, result.PointA);
        Assert.Equal(new Vec2Alias(4, 0), result.PointB);
        var segments = Core.ComputeSegmentDistance(Vec2Alias.Zero, Vec2Alias.UnitX, Vec2Alias.UnitY, Vec2Alias.One);
        Assert.Equal(1, segments.DistanceSquared);
    }

    [Fact]
    public void ShapeRayCast_PreservesMaxFractionAndExposesTheNewValueSignature()
    {
        World world = new(new WorldDef { NativeWorkerCount = 1 });
        try
        {
            Shape shape = world.CreateBody(new BodyDef()).CreateShape(new ShapeDef(), new Circle(Vec2Alias.Zero, 1));
            RayCastInput ray = new() { Origin = new Vec2Alias(-5, 0), Translation = new Vec2Alias(10, 0), MaxFraction = 0.5f };
            CastOutput old = shape.RayCast(ray);
            Assert.True(old.Hit);
            Assert.Equal(0.4f, old.Fraction, 4);
            Assert.Equal(new Vec2Alias(-1, 0), old.Point);
            ray.MaxFraction = 0.3f;
            Assert.False(shape.RayCast(ray).Hit);
            Assert.True(shape.CastRay(Vec2Alias.Zero, Vec2Alias.UnitX).Hit);
            Assert.False(world.CastRayClosest(Vec2Alias.Zero, Vec2Alias.UnitX, new QueryFilter()).Hit);
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public void ContactEvents_ProvidePersistentContactIdsAndCurrentData()
    {
        World world = new(new WorldDef { Gravity = Vec2Alias.Zero, NativeWorkerCount = 1 });
        try
        {
            Body first = world.CreateBody(new BodyDef());
            Body second = world.CreateBody(new BodyDef { Type = BodyType.Dynamic, Position = new Vec2Alias(1.5f, 0) });
            ShapeDef shape = new() { EnableContactEvents = true };
            first.CreateShape(shape, new Circle(Vec2Alias.Zero, 1));
            second.CreateShape(shape, new Circle(Vec2Alias.Zero, 1));
            world.Step();
            var begin = world.ContactEvents.BeginEvents;
            Assert.Equal(1, begin.Length);
            ContactId contact = begin[0].ContactId;
            Assert.True(contact.Valid);
            ContactData data = contact.GetData();
            Assert.True(data.Manifold.PointCount > 0);
            Vec2Alias point = data.Manifold.Points[0].GetWorldPoint(data.ShapeA.Body);
            Assert.True(float.IsFinite(point.X) && float.IsFinite(point.Y));
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public void CustomFiltering_RequiresOptInAndKeepsItsContextAlive()
    {
        World world = new(new WorldDef { Gravity = Vec2Alias.Zero, NativeWorkerCount = 1 });
        try
        {
            var calls = new Counter();
            world.SetCustomFilter<Counter>((a, b, state) => { state.Value++; return false; }, calls);
            Body first = world.CreateBody(new BodyDef());
            Body second = world.CreateBody(new BodyDef { Type = BodyType.Dynamic, Position = new Vec2Alias(1.5f, 0) });
            ShapeDef shape = new() { EnableCustomFiltering = true };
            first.CreateShape(shape, new Circle(Vec2Alias.Zero, 1));
            second.CreateShape(shape, new Circle(Vec2Alias.Zero, 1));
            GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
            world.Step();
            Assert.True(calls.Value > 0);
            Assert.Equal(0, world.Counters.ContactCount);
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public void PreSolve_ModifiesTheManifoldInPlace()
    {
        World world = new(new WorldDef { Gravity = Vec2Alias.Zero, NativeWorkerCount = 1 });
        try
        {
            int calls = 0;
            world.SetPreSolveCallbacks((a, b, ref manifold) => { calls++; manifold.PointCount = 0; });
            Body first = world.CreateBody(new BodyDef());
            Body second = world.CreateBody(new BodyDef { Type = BodyType.Dynamic, Position = new Vec2Alias(1.5f, 0) });
            ShapeDef shape = new() { EnablePreSolveEvents = true };
            first.CreateShape(shape, new Circle(Vec2Alias.Zero, 1));
            second.CreateShape(shape, new Circle(Vec2Alias.Zero, 1));
            world.Step();
            Assert.True(calls > 0);
            Assert.Equal(new Vec2Alias(1.5f, 0), second.Position);
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public void NativeAndLegacyTaskSchedulers_ExecuteJobsExactlyOnce()
    {
        foreach (bool legacy in new[] { false, true })
        {
            int enqueued = 0, executed = 0;
            WorldDef definition = new() { NativeWorkerCount = 2 };
            if (legacy)
            {
#pragma warning disable CS0618
                definition.EnqueueTask = (task, count, minRange, context, user) =>
                {
                    Assert.Equal(1, count); Assert.Equal(1, minRange);
                    enqueued++;
                    Marshal.GetDelegateForFunctionPointer<TaskCallback>(task)(0, count, 0, context);
                    executed++;
                    return 0;
                };
#pragma warning restore CS0618
                definition.FinishTask = (task, user) => throw new Exception("Synchronous jobs must not be finished.");
            }
            else
            {
                definition.EnqueueNativeTask = (task, context, user) =>
                {
                    enqueued++;
                    Marshal.GetDelegateForFunctionPointer<TaskCallback32>(task)(context);
                    executed++;
                    return 0;
                };
                definition.FinishTask = (task, user) => throw new Exception("Synchronous jobs must not be finished.");
            }
            World world = new(definition);
            try
            {
                for (int i = 0; i < 100; i++)
                    world.CreateBody(new BodyDef { Type = BodyType.Dynamic, Position = new Vec2Alias(i * 3, 5) }).CreateShape(new ShapeDef(), new Circle(Vec2Alias.Zero, 1));
                GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
                world.Step();
                Assert.True(enqueued > 0);
                Assert.Equal(enqueued, executed);
            }
            finally { world.Destroy(); }
        }
    }

    [Fact]
    public void OpenChains_UseExplicitGhostsAndPerSegmentMaterials()
    {
        World world = new(new WorldDef { NativeWorkerCount = 1 });
        try
        {
            Body body = world.CreateBody(new BodyDef());
            ChainDef definition = new(new[] { new Vec2Alias(2, 0), Vec2Alias.Zero, new Vec2Alias(-2, 0) }, new Vec2Alias(4, 0), new Vec2Alias(-4, 0));
            ChainShape chain = body.CreateChain(definition);
            Assert.True(chain.Valid);
            Assert.Equal(2, chain.Segments.Length);
            SurfaceMaterial material = new() { Friction = 0.7f, UserMaterial = 1UL << 48 };
            chain.SetSurfaceMaterial(1, material);
            Assert.Equal(material.UserMaterial, chain.GetSurfaceMaterial(1).UserMaterial);
#pragma warning disable CS0618
            chain.Friction = 0.2f;
#pragma warning restore CS0618
            Assert.Equal(0.2f, chain.GetSurfaceMaterial(0).Friction);
            Assert.Equal(material.UserMaterial, chain.GetSurfaceMaterial(1).UserMaterial);
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public unsafe void DebugPolygonAdapter_ConvertsLocalPointsToWorldCoordinates()
    {
        Vec2Alias actual = default;
        DebugDrawSimple draw = new();
        draw.DrawPolygon = (vertices, color) => actual = vertices[0];
        var native = draw.BuildNative(1f / 60);
        Vec2Alias* point = stackalloc Vec2Alias[1];
        point[0] = new Vec2Alias(2, 3);
        native.DrawPolygon(new Transform(new Vec2Alias(10, 20), Rotation.Identity), point, 1, default, 0);
        Assert.Equal(new Vec2Alias(12, 23), actual);
        GC.KeepAlive(draw);
    }

    [Fact]
    public void OpaqueTree_BoxCastFindsAProxy()
    {
        DynamicTree tree = DynamicTree.Create(8);
        try
        {
            int proxy = tree.CreateProxy(new AABB(new Vec2Alias(4, -1), new Vec2Alias(6, 1)), 1, 123);
            int hits = 0;
            BoxCastInput input = new() { Box = new AABB(new Vec2Alias(-0.5f), new Vec2Alias(0.5f)), Translation = new Vec2Alias(10, 0), MaxFraction = 1 };
            tree.CastBox(input, ulong.MaxValue, (in clipped, id, user, context) =>
            {
                Assert.Equal(proxy, id); Assert.Equal(123UL, user); hits++; return clipped.MaxFraction;
            }, 0);
            Assert.Equal(1, hits);
            tree.DestroyProxy(proxy);
        }
        finally { tree.Destroy(); }
    }

    [Fact]
    public void JointKinds_MapTheReorderedNativeEnumAndExposeNewControls()
    {
        World world = new(new WorldDef { Gravity = Vec2Alias.Zero, NativeWorkerCount = 1 });
        try
        {
            Body a = world.CreateBody(new BodyDef());
            Body b = world.CreateBody(new BodyDef { Type = BodyType.Dynamic });
            b.CreateShape(new ShapeDef(), new Circle(Vec2Alias.Zero, 1));
            MotorJointDef motor = MotorJointDef.Create(); motor.BodyA = a; motor.BodyB = b;
            Joint[] joints =
            [
                world.CreateJoint(new DistanceJointDef { BodyA = a, BodyB = b }),
                world.CreateJoint(new FilterJointDef { BodyA = a, BodyB = b }),
                world.CreateJoint(motor),
                world.CreateJoint(new PrismaticJointDef { BodyA = a, BodyB = b }),
                world.CreateJoint(new RevoluteJointDef { BodyA = a, BodyB = b }),
                world.CreateJoint(new WeldJointDef { BodyA = a, BodyB = b }),
                world.CreateJoint(new WheelJointDef { BodyA = a, BodyB = b }),
                world.CreateJoint(new MoverJointDef { BodyA = a, BodyB = b }),
                world.CreateJoint(new PogoJointDef { BodyA = a, BodyB = b, Normal = Vec2Alias.UnitY })
            ];
            JointType[] expected = [JointType.Distance, JointType.Filter, JointType.Motor, JointType.Prismatic, JointType.Revolute, JointType.Weld, JointType.Wheel, JointType.Mover, JointType.Pogo];
            Assert.Equal(expected, joints.Select(joint => joint.Type));
            Assert.Equal(expected.OrderBy(t => (int)t), b.Joints.ToArray().Select(j => j.Type).OrderBy(t => (int)t));
            DistanceJoint distance = (DistanceJoint)joints[0]; distance.SpringForceRange = (-10, 20);
            Assert.Equal((-10f, 20f), distance.SpringForceRange);
            Assert.Equal(0, distance.SpringForce);
            Assert.Equal(Rotation.Identity, new JointDef().LocalFrameA.Rotation);
            MotorJoint actualMotor = (MotorJoint)joints[2];
            actualMotor.LinearVelocity = new Vec2Alias(2, 3); actualMotor.LinearHertz = 4; actualMotor.MaxSpringForce = 20;
            Assert.Equal(new Vec2Alias(2, 3), actualMotor.LinearVelocity);
            Assert.Equal(4, actualMotor.LinearHertz); Assert.Equal(20, actualMotor.MaxSpringForce);
            MoverJoint mover = (MoverJoint)joints[7];
            mover.LinearVelocity = new Vec2Alias(1, 2); mover.MaxVelocityForce = new Vec2Alias(3, 4);
            Assert.Equal(new Vec2Alias(1, 2), mover.LinearVelocity); Assert.Equal(new Vec2Alias(3, 4), mover.MaxVelocityForce);
            PogoJoint pogo = (PogoJoint)joints[8]; pogo.RestLength = 2; pogo.SpringHertz = 3;
            Assert.Equal(2, pogo.RestLength); Assert.Equal(3, pogo.SpringHertz);
            joints[4].ForceThreshold = 1; joints[4].TorqueThreshold = 2;
            Assert.Equal(1, joints[4].ForceThreshold); Assert.Equal(2, joints[4].TorqueThreshold);
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public void LegacyAsyncTasks_AreFinishedWithTheOriginalOpaqueHandle()
    {
        int enqueued = 0, finished = 0;
        WorldDef definition = new() { NativeWorkerCount = 2 };
#pragma warning disable CS0618
        definition.EnqueueTask = (pointer, count, minRange, context, user) =>
        {
            Interlocked.Increment(ref enqueued);
            var callback = Marshal.GetDelegateForFunctionPointer<TaskCallback>(pointer);
            Task task = Task.Run(() => callback(0, count, 0, context));
            return GCHandle.ToIntPtr(GCHandle.Alloc(task));
        };
#pragma warning restore CS0618
        definition.FinishTask = (pointer, user) =>
        {
            var handle = GCHandle.FromIntPtr(pointer);
            try { ((Task)handle.Target!).GetAwaiter().GetResult(); Interlocked.Increment(ref finished); }
            finally { handle.Free(); }
        };
        World world = new(definition);
        try
        {
            for (int i = 0; i < 100; i++) world.CreateBody(new BodyDef { Type = BodyType.Dynamic, Position = new Vec2Alias(i * 3, 5) }).CreateShape(new ShapeDef(), new Circle(Vec2Alias.Zero, 1));
            world.Step();
            Assert.True(enqueued > 0); Assert.Equal(enqueued, finished);
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public void ContactCompatibilityViews_ReconstructWorldPointsWithoutLosingImpulseData()
    {
        World world = new(new WorldDef { Gravity = Vec2Alias.Zero, NativeWorkerCount = 1 });
        try
        {
            Body a = world.CreateBody(new BodyDef { Position = new Vec2Alias(10, 20) });
            Body b = world.CreateBody(new BodyDef { Type = BodyType.Dynamic, Position = new Vec2Alias(11.5f, 20) });
            a.CreateShape(new ShapeDef(), new Circle(Vec2Alias.Zero, 1));
            Shape shape = b.CreateShape(new ShapeDef(), new Circle(Vec2Alias.Zero, 1));
            world.Step();
            ContactData data = shape.ContactData[0];
            var point = data.Manifold.Points[0];
            var worldPoint = point.GetWorldPoint(data.ShapeA.Body);
            Assert.InRange(worldPoint.X, 10.5f, 11.1f);
            Assert.Equal(20, worldPoint.Y, 4);
            Assert.True(point.NormalImpulse >= 0);
            Assert.Equal(data.Manifold.PointCount, b.Contacts[0].Manifold.PointCount);
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public unsafe void NativeCompatibility_RejectsWrongVersionsAndDoublePrecision()
    {
        Assert.Throws<NotSupportedException>(() => NativeCompatibility.ValidatePrecision(true));
        Assert.Throws<NotSupportedException>(() =>
        {
            int* version = stackalloc int[] { 3, 1, 1 };
            NativeCompatibility.ValidateVersion(*(Box2DVersion*)version);
        });
        NativeCompatibility.ValidatePrecision(false);
        NativeCompatibility.ValidateVersion(Core.GetVersion());
    }

    [Fact]
    public void JointDefinitionFrames_ReflectLegacyEditsAndAllowMigrationToFrameSettings()
    {
#pragma warning disable CS0618
        PrismaticJointDef definition = new() { LocalAxisA = Vec2Alias.UnitY, ReferenceAngle = 0.3f };
        Assert.Equal(1, definition.LocalFrameA.Rotation.Sin, 5);
        Assert.Equal(MathF.PI / 2 - 0.3f, definition.LocalFrameB.Rotation.GetAngle(), 5);
        definition.LocalFrameA.Rotation = new Rotation(0.4f);
        definition.LocalFrameB.Rotation = new Rotation(0.2f);
        Assert.Equal(0.2f, definition.ReferenceAngle, 5);
        Assert.Equal(MathF.Cos(0.4f), definition.LocalAxisA.X, 5);
        MotorJointDef motor = MotorJointDef.Create(); motor.AngularOffset = 0.5f;
        Assert.Equal(-0.5f, motor.LocalFrameB.Rotation.GetAngle(), 5);
        motor.AngularOffset = 0;
        Assert.Equal(0, motor.LocalFrameB.Rotation.GetAngle(), 5);
#pragma warning restore CS0618
    }

    [Theory]
    [InlineData("ContactBeginTouchEvent", "Manifold")]
    [InlineData("Profile", "MergeIslands")]
    [InlineData("Profile", "PrepareStages")]
    [InlineData("Profile", "SolveConstraints")]
    [InlineData("MotorJoint", "CorrectionFactor")]
    [InlineData("MotorJointDef", "CorrectionFactor")]
    [InlineData("DynamicTree", "Nodes")]
    [InlineData("DynamicTree", "Rebuild")]
    public void UnavailableLegacyBehavior_HasAnErrorAndMigrationMessage(string typeName, string memberName)
    {
        Type type = typeof(World).Assembly.GetType("Box2D." + typeName)!;
        var member = type.GetMember(memberName).First();
        var obsolete = member.GetCustomAttribute<ObsoleteAttribute>();
        Assert.NotNull(obsolete);
        Assert.True(obsolete.IsError);
        Assert.False(string.IsNullOrWhiteSpace(obsolete.Message));
    }

    private sealed class Counter { internal int Value; }
}
