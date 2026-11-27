using Box2D;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnitTests;

[Collection("Sequential")]
public class Native320LayoutTests
{
    // Sizes measured with sizeof/offsetof against the checked-out v3.2.0 headers.
    [Theory]
    [InlineData("WorldDefInternal", 128)]
    [InlineData("BodyDefInternal", 88)]
    [InlineData("ShapeDefInternal", 88)]
    [InlineData("ChainDefInternal", 88)]
    [InlineData("JointDef", 80)]
    [InlineData("DistanceJointDefInternal", 136)]
    [InlineData("MotorJointDefInternal", 128)]
    [InlineData("MoverJointDefInternal", 104)]
    [InlineData("PogoJointDefInternal", 120)]
    [InlineData("PrismaticJointDefInternal", 128)]
    [InlineData("RevoluteJointDefInternal", 128)]
    [InlineData("WeldJointDefInternal", 104)]
    [InlineData("WheelJointDefInternal", 120)]
    [InlineData("FilterJointDefInternal", 88)]
    [InlineData("SurfaceMaterial", 32)]
    [InlineData("MotionLocks", 3)]
    [InlineData("Capacity", 24)]
    [InlineData("Profile", 92)]
    [InlineData("Counters", 152)]
    [InlineData("Manifold", 104)]
    [InlineData("ManifoldPoint", 44)]
    [InlineData("LocalManifold", 44)]
    [InlineData("LocalManifoldPoint", 16)]
    [InlineData("ContactId", 12)]
    [InlineData("ContactData", 132)]
    [InlineData("ContactBeginTouchEvent", 28)]
    [InlineData("ContactEvents", 40)]
    [InlineData("ContactEndTouchEvent", 28)]
    [InlineData("ContactHitEvent", 48)]
    [InlineData("BodyMoveEvent", 40)]
    [InlineData("NativeDebugDraw", 128)]
    [InlineData("TOIOutput", 24)]
    [InlineData("ShapeDistanceInput", 164)]
    [InlineData("RelativeShapeCastInput", 176)]
    public void ManagedLayout_MatchesNative64BitAbi(string name, int expected)
    {
        if (IntPtr.Size != 8) return;
        Type type = typeof(World).Assembly.GetType("Box2D." + name)!;
        Assert.Equal(expected, Marshal.SizeOf(type));
    }

    [Theory]
    [InlineData("WorldDefInternal", "RestitutionIterations", 12)]
    [InlineData("WorldDefInternal", "FrictionCallback", 40)]
    [InlineData("WorldDefInternal", "EnqueueTask", 64)]
    [InlineData("WorldDefInternal", "Capacity", 96)]
    [InlineData("WorldDefInternal", "InternalValue", 120)]
    [InlineData("BodyDefInternal", "MotionLocks", 72)]
    [InlineData("NativeDebugDraw", "Context", 120)]
    [InlineData("ContactData", "Manifold", 28)]
    [InlineData("ContactBeginTouchEvent", "ContactId", 16)]
    [InlineData("ContactEvents", "beginCount", 24)]
    [InlineData("ContactEvents", "hitCount", 32)]
    [InlineData("Manifold", "manifoldPoint0", 12)]
    [InlineData("Manifold", "pointCount", 100)]
    [InlineData("ManifoldPoint", "AnchorA", 0)]
    [InlineData("ManifoldPoint", "BaseSeparation", 36)]
    [InlineData("ManifoldPoint", "Id", 40)]
    [InlineData("ManifoldPoint", "persisted", 42)]
    [InlineData("Counters", "AllocatedByteCount", 0)]
    [InlineData("Counters", "BodyCount", 8)]
    [InlineData("Counters", "nativeColors", 44)]
    [InlineData("Counters", "AwakeContactCount", 140)]
    [InlineData("Counters", "RecycledContactCount", 144)]
    [InlineData("SurfaceMaterial", "userMaterial", 16)]
    [InlineData("SurfaceMaterial", "CustomColor", 24)]
    public void FieldOffset_MatchesNative64BitAbi(string name, string field, int expected)
    {
        if (IntPtr.Size != 8) return;
        Type type = typeof(World).Assembly.GetType("Box2D." + name)!;
        Assert.Equal(expected, Marshal.OffsetOf(type, field).ToInt32());
    }

    [Fact]
    public void EveryDeclaredNativeEntryPoint_ExistsInTheMatchingLibrary()
    {
        var assembly = typeof(World).Assembly;
        nint library = NativeLibrary.Load("box2d", assembly, null);
        try
        {
            foreach (var type in assembly.GetTypes())
            {
                foreach (var method in type.GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly))
                {
                    var import = method.GetCustomAttribute<DllImportAttribute>();
                    if (import == null) continue;
                    Assert.True(NativeLibrary.TryGetExport(library, import.EntryPoint ?? method.Name, out _), import.EntryPoint);
                }
                if (type.GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public).Any(field => field.FieldType.IsFunctionPointer))
                    RuntimeHelpers.RunClassConstructor(type.TypeHandle);
            }
        }
        finally { NativeLibrary.Free(library); }
    }
}
