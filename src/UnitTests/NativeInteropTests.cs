using Box2D;
using System.Numerics;
using System.Reflection;
using System.Runtime.Versioning;

namespace UnitTests;

[Collection("Sequential")]
public class NativeInteropTests
{
    [Fact]
    public void FunctionPointerSignatures_UseOnlyNativeCompatibleTypes()
    {
        var assembly = typeof(Core).Assembly;
        var pointers = assembly.GetTypes()
            .SelectMany(type => type.GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public))
            .Where(field => field.FieldType.IsFunctionPointer)
            .ToArray();

        var framework = assembly.GetCustomAttribute<TargetFrameworkAttribute>()!.FrameworkName;
        if (framework.StartsWith(".NETStandard"))
        {
            Assert.Empty(pointers);
            return;
        }

        // Catch accidental removal of SDK framework symbols as well as unsafe signatures.
        Assert.NotEmpty(pointers);
        foreach (var field in pointers)
        {
            var signature = field.FieldType;
            Assert.True(IsNativeCompatible(signature.GetFunctionPointerReturnType()), field.DeclaringType!.FullName);
            foreach (var parameter in signature.GetFunctionPointerParameterTypes())
                Assert.True(IsNativeCompatible(parameter), $"{field.DeclaringType!.FullName}: {parameter}");
        }
    }

    private static bool IsNativeCompatible(Type type)
    {
        if (type.IsByRef)
            return IsNativeCompatible(type.GetElementType()!);
        if (type == typeof(void) || type.IsPointer || type.IsFunctionPointer || type.IsEnum)
            return true;
        if (type == typeof(bool) || type == typeof(char) || !type.IsValueType)
            return false;
        if (type.IsPrimitive)
            return true;
        return type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
            .All(field => IsNativeCompatible(field.FieldType));
    }

    [Fact]
    public void NativeEntryPoints_PreservePublicMethodApi()
    {
        Assert.NotNull(typeof(Core).GetMethod(nameof(Core.GetVersion)));
        Assert.NotNull(typeof(Core).GetMethod(nameof(Core.Hash)));
        Assert.Equal(12, typeof(Collision).GetMethods().Count(method => method.Name == nameof(Collision.Collide)));
    }

    [Fact]
    public void Hash_MarshalsManagedBytes()
    {
        byte[] bytes = [0, 1, 127, 128, 255];
        uint expected = 5381;
        foreach (byte value in bytes)
            expected = unchecked(expected * 33 + value);

        Assert.Equal(expected, Core.Hash(5381, bytes, bytes.Length));
    }

    [Fact]
    public void WorldDefinition_MarshalsMixingCallbacks()
    {
        int frictionCalls = 0;
        int restitutionCalls = 0;
        WorldDef definition = new(
            gravity: Vector2.Zero,
            frictionCallback: (_, _, _, _) =>
            {
                Interlocked.Increment(ref frictionCalls);
                return 0.5f;
            },
            restitutionCallback: (_, _, _, _) =>
            {
                Interlocked.Increment(ref restitutionCalls);
                return 0;
            });
        World world = new(definition);
        try
        {
            Body first = world.CreateBody(new BodyDef { Type = BodyType.Dynamic });
            Body second = world.CreateBody(new BodyDef { Type = BodyType.Dynamic, Position = new Vector2(1.5f, 0) });
            Circle circle = new() { Radius = 1 };
            ShapeDef shape = new() { Density = 1 };
            first.CreateShape(shape, circle);
            second.CreateShape(shape, circle);

            world.Step(1f / 60, 4);

            Assert.True(frictionCalls > 0);
            Assert.True(restitutionCalls > 0);
        }
        finally
        {
            world.Destroy();
            GC.KeepAlive(definition);
        }
    }
}
