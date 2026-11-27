using JetBrains.Annotations;
using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Surface materials allow chain shapes to have per segment surface properties.
/// </summary>
[StructLayout(LayoutKind.Explicit)]
[PublicAPI]
public struct SurfaceMaterial
{
#if NET5_0_OR_GREATER
    private static unsafe SurfaceMaterial b2DefaultSurfaceMaterial() => b2DefaultSurfaceMaterialFunction.Pointer();

    private static class b2DefaultSurfaceMaterialFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<SurfaceMaterial> Pointer =
            (delegate* unmanaged[Cdecl]<SurfaceMaterial>)NativeInterop.GetExport("b2DefaultSurfaceMaterial");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultSurfaceMaterial", ExactSpelling = true)]
    private static extern SurfaceMaterial b2DefaultSurfaceMaterial();
#endif

    /// <summary>
    /// The Coulomb (dry) friction coefficient, usually in the range [0,1].
    /// </summary>
    [FieldOffset(0)]
    public float Friction;

    /// <summary>
    /// The coefficient of restitution (bounce) usually in the range [0,1].<br/>
    /// https://en.wikipedia.org/wiki/Coefficient_of_restitution
    /// </summary>
    [FieldOffset(4)]
    public float Restitution;

    /// <summary>
    /// The rolling resistance usually in the range [0,1].
    /// </summary>
    [FieldOffset(8)]
    public float RollingResistance;

    /// <summary>
    /// The tangent speed for conveyor belts
    /// </summary>
    [FieldOffset(12)]
    public float TangentSpeed;

    /// <summary>
    /// User material identifier.
    /// </summary>
    /// <remarks>
    /// <para>This is passed with query results and to friction and restitution combining functions.</para>
    /// <para>It is not used internally.</para>
    /// </remarks>
    [FieldOffset(16)]
    private ulong userMaterial;

    /// <summary>
    /// Application-defined 64-bit material identifier used by friction and restitution mixing callbacks.
    /// </summary>
    /// <remarks>
    /// <para>The binding preserves all 64 bits. The obsolete <see cref="UserMaterialId"/> view exposes only the low signed 32 bits.</para>
    /// </remarks>
    public ulong UserMaterial { get => userMaterial; set => userMaterial = value; }

    /// <summary>
    /// Legacy signed 32-bit field overlapping the low half of <see cref="UserMaterial"/>.
    /// </summary>
    /// <remarks>
    /// <para>Reading exposes the low 32 bits. Assigning this field changes only those bits and preserves the high half of the 64-bit identifier. Prefer <see cref="UserMaterial"/> for new code.</para>
    /// </remarks>
    [Obsolete("Use UserMaterial for 64-bit material identifiers.", false)]
    [FieldOffset(16)]
    public int UserMaterialId;

    /// <summary>
    /// Custom debug draw color.
    /// </summary>
    [FieldOffset(24)]
    public HexColor CustomColor;
    
    /// <summary>
    /// Use this to initialize your surface material
    /// </summary>
    public SurfaceMaterial()
    {
        this = b2DefaultSurfaceMaterial();
    }
}