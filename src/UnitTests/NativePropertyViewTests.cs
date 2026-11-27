using Box2D;
using System.Collections.Concurrent;
using System.Numerics;
using System.Reflection;

namespace UnitTests;

[Collection("Sequential")]
public class NativePropertyViewTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public unsafe void BeginEvents_UseNativeStrideAndDeliverEveryCallback(bool parallel)
    {
        World world = new(new WorldDef { Gravity = Vector2.Zero, NativeWorkerCount = 1, EnableParallelEvents = parallel });
        try
        {
            ConcurrentQueue<(Shape A, Shape B)> observed = new();
            world.ContactBeginTouch = (in ContactBeginTouchEvent e) => observed.Enqueue((e.ShapeA, e.ShapeB));
            var expected = new HashSet<(Shape, Shape)>();
            for (int i = 0; i < 4; i++)
            {
                Body a = world.CreateBody(new BodyDef { Position = new Vector2(i * 10, 0) });
                Body b = world.CreateBody(new BodyDef { Type = BodyType.Dynamic, Position = new Vector2(i * 10 + 1.5f, 0) });
                ShapeDef definition = new() { EnableContactEvents = true };
                expected.Add((a.CreateShape(definition, new Circle(Vector2.Zero, 1)), b.CreateShape(definition, new Circle(Vector2.Zero, 1))));
            }

            world.Step();
            var events = world.ContactEvents;
            Assert.Equal(4, events.BeginEvents.Length);
            Assert.Equal(4, observed.Count);
            foreach (var pair in observed)
                Assert.True(expected.Contains(pair) || expected.Contains((pair.B, pair.A)));

            fixed (ContactBeginTouchEvent* pointer = events.BeginEvents)
                Assert.Equal((nint)events.beginEvents, (nint)pointer);

            var ids = new HashSet<ContactId>();
            foreach (var e in events.BeginEvents)
            {
                Assert.True(ids.Add(e.ContactId));
                Assert.True(expected.Contains((e.ShapeA, e.ShapeB)) || expected.Contains((e.ShapeB, e.ShapeA)));
                var data = e.ContactId.GetData();
                Assert.Equal(e.ShapeA, data.ShapeA);
                Assert.Equal(e.ShapeB, data.ShapeB);
                Assert.InRange(data.Manifold.PointCount, 1, 2);
            }

            // Reading the event view must not allocate a compatibility buffer, even on repeated reads.
            long before = GC.GetAllocatedBytesForCurrentThread();
            int count = 0;
            for (int i = 0; i < 100; i++) count += world.ContactEvents.BeginEvents.Length;
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.Equal(400, count);
            Assert.Equal(0, allocated);
        }
        finally { world.Destroy(); }
    }

    [Fact]
    public unsafe void CounterProperties_AliasNativeStorageAndPreserveLegacyTruncation()
    {
        Counters counters = default;
        *(nuint*)&counters = unchecked((nuint)((ulong)uint.MaxValue + 123));
#pragma warning disable CS0618 // Exercise the compatibility properties.
        Assert.Equal(unchecked((int)counters.AllocatedByteCount), counters.ByteCount);
        Assert.Equal(12, counters.ColorCounts.Length);
        for (int i = 0; i < 12; i++) counters.ColorCounts[i] = i + 100;
#pragma warning restore CS0618
        Assert.Equal(24, counters.ConstraintColorCounts.Length);
        for (int i = 0; i < 12; i++) Assert.Equal(i + 100, counters.ConstraintColorCounts[i]);
        for (int i = 12; i < 24; i++) Assert.Equal(0, counters.ConstraintColorCounts[i]);
    }

    [Fact]
    public void RemovedWorldPoint_IsAnErrorObsoletePropertyWithoutStorage()
    {
        Assert.Null(typeof(ManifoldPoint).GetField("Point"));
        var property = typeof(ManifoldPoint).GetProperty("Point")!;
        Assert.True(property.GetCustomAttribute<ObsoleteAttribute>()!.IsError);
        Assert.Contains("GetWorldPoint", property.GetCustomAttribute<ObsoleteAttribute>()!.Message);
        var exception = Assert.Throws<TargetInvocationException>(() => property.GetValue(default(ManifoldPoint)));
        Assert.IsType<NotSupportedException>(exception.InnerException);
    }
}
