using JetBrains.Annotations;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// The query filter is used to filter collisions between queries and shapes. For example,
/// you may want a ray-cast representing a projectile to hit players and the static environment
/// but not debris.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public ref struct QueryFilter
{
#if NET5_0_OR_GREATER
    private static unsafe QueryFilter b2DefaultQueryFilter() => b2DefaultQueryFilterFunction.Pointer();

    private static unsafe class b2DefaultQueryFilterFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<QueryFilter> Pointer =
            (delegate* unmanaged[Cdecl]<QueryFilter>)NativeInterop.GetExport("b2DefaultQueryFilter");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultQueryFilter", ExactSpelling = true)]
    private static extern QueryFilter b2DefaultQueryFilter();
#endif
    
    /// <summary>
    /// The collision category bits of this query. Normally you would just set one bit.
    /// </summary>
    public ulong CategoryBits;

    /// <summary>
    /// The collision mask bits. This states the shape categories that this
    /// query would accept for collision.
    /// </summary>
    public ulong MaskBits;

    /// <summary>
    /// Constructor for the query filter.
    /// </summary>
    public QueryFilter(ulong categoryBits, ulong maskBits)
    {
        CategoryBits = categoryBits;
        MaskBits = maskBits;
    }
    
    /// <summary>
    /// Default constructor for the query filter. This will set the filter to the default settings.
    /// </summary>
    public unsafe QueryFilter()
    {
        this = b2DefaultQueryFilter();
    }
}