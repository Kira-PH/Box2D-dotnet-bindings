using JetBrains.Annotations;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// The query filter is used to filter collisions between queries and shapes.
/// </summary>
/// <remarks>
/// <para>For example, you may want a ray-cast representing a projectile to hit players and the static environment but not debris.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public ref struct QueryFilter
{
#if NET5_0_OR_GREATER
    private static unsafe QueryFilter b2DefaultQueryFilter() => b2DefaultQueryFilterFunction.Pointer();

    private static class b2DefaultQueryFilterFunction
    {
        internal static readonly delegate* unmanaged[Cdecl]<QueryFilter> Pointer =
            (delegate* unmanaged[Cdecl]<QueryFilter>)NativeInterop.GetExport("b2DefaultQueryFilter");
    }
#else
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2DefaultQueryFilter", ExactSpelling = true)]
    private static extern QueryFilter b2DefaultQueryFilter();
#endif
    
    /// <summary>
    /// The collision category bits of this query.
    /// </summary>
    /// <remarks>
    /// <para>Normally you would just set one bit.</para>
    /// </remarks>
    public ulong CategoryBits;

    /// <summary>
    /// The collision mask bits.
    /// </summary>
    /// <remarks>
    /// <para>This states the shape categories that this query would accept for collision.</para>
    /// </remarks>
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
    /// Use this to initialize your query filter
    /// </summary>
    public QueryFilter()
    {
        this = b2DefaultQueryFilter();
    }
}