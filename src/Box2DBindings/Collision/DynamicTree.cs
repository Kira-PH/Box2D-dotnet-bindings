using JetBrains.Annotations;
using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Dynamic tree for broad-phase collision detection.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
[PublicAPI]
public unsafe partial struct DynamicTree
{
    private nint handle;

    /// <summary>
    /// Constructing the tree initializes the node pool.
    /// </summary>
    /// <param name="proxyCapacity">The initial proxy capacity. Defaults to zero, which selects the native minimum capacity.
    /// The node pool grows as proxies are added.</param>
    /// <returns>The new tree. Call <see cref="Destroy"/> when it is no longer needed.</returns>
    public static DynamicTree Create(int proxyCapacity = 0) => new() { handle = b2CreateDynamicTree(proxyCapacity) };

    /// <summary>
    /// Removed access to native tree nodes.
    /// </summary>
    /// <remarks>
    /// <para>Box2D 3.2 dynamic trees are opaque. Use proxy bounds and query APIs instead.</para>
    /// </remarks>
    /// <exception cref="NotSupportedException">The original native operation is unavailable.</exception>
    [Obsolete("Box2D 3.2 dynamic trees are opaque. Use proxy bounds and query APIs instead.", true)]
    public ReadOnlySpan<TreeNode> Nodes => throw new NotSupportedException("Native tree nodes are internal.");
    /// <summary>
    /// Removed access to native leaf indices.
    /// </summary>
    /// <remarks>
    /// <para>Box2D 3.2 dynamic trees are opaque. Use proxy query APIs instead.</para>
    /// </remarks>
    /// <exception cref="NotSupportedException">The original native operation is unavailable.</exception>
    [Obsolete("Box2D 3.2 dynamic trees are opaque. Use proxy query APIs instead.", true)]
    public ReadOnlySpan<int> LeafIndices => throw new NotSupportedException("Native tree leaves are internal.");
    /// <summary>
    /// Removed access to native leaf bounds.
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="GetProxyBounds"/> instead.</para>
    /// </remarks>
    /// <exception cref="NotSupportedException">The original native operation is unavailable.</exception>
    [Obsolete("Use GetProxyBounds instead.", true)]
    public ReadOnlySpan<AABB> LeafBoxes => throw new NotSupportedException("Native tree leaves are internal.");
    /// <summary>
    /// Removed access to native leaf centers.
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="GetProxyBounds"/> instead.</para>
    /// </remarks>
    /// <exception cref="NotSupportedException">The original native operation is unavailable.</exception>
    [Obsolete("Use GetProxyBounds instead.", true)]
    public ReadOnlySpan<Vec2> LeafCenters => throw new NotSupportedException("Native tree leaves are internal.");
    /// <summary>
    /// Removed access to native rebuild bins.
    /// </summary>
    /// <remarks>
    /// <para>Box2D 3.2 does not expose tree bins. Use query APIs instead.</para>
    /// </remarks>
    /// <exception cref="NotSupportedException">The original native operation is unavailable.</exception>
    [Obsolete("Box2D 3.2 does not expose tree bins. Use query APIs instead.", true)]
    public ReadOnlySpan<int> BinIndices => throw new NotSupportedException("Native tree bins are internal.");

    /// <summary>
    /// <see cref="Destroy"/> this tree, freeing the node pool.
    /// </summary>
    public void Destroy()
    {
        if (handle == 0) return;
        b2DestroyDynamicTree(handle); handle = 0;
    }

    /// <summary>
    /// Create a proxy.
    /// </summary>
    /// <remarks>
    /// <para>Provide an <see cref="AABB"/> and a userData value.</para>
    /// </remarks>
    /// <param name="aabb">Axis-aligned query bounds.</param>
    /// <param name="categoryBits">The category bits.</param>
    /// <param name="userData">The user data.</param>
    public int CreateProxy(AABB aabb, uint64_t categoryBits, uint64_t userData) => b2CreateTreeProxy(handle, aabb, categoryBits, userData);

    /// <summary>
    /// <see cref="Destroy"/> a proxy.
    /// </summary>
    /// <remarks>
    /// <para>This asserts if the id is invalid.</para>
    /// </remarks>
    /// <param name="proxyId">The proxy id.</param>
    public void DestroyProxy(int proxyId) => b2DestroyTreeProxy(handle, proxyId);

    /// <summary>
    /// Move a proxy to a new <see cref="AABB"/> by removing and reinserting into this tree.
    /// </summary>
    /// <param name="proxyId">The proxy id.</param>
    /// <param name="aabb">Axis-aligned query bounds.</param>
    public void MoveProxy(int proxyId, AABB aabb) => b2DynamicTree_MoveProxy(handle, proxyId, aabb);

    /// <summary>
    /// Enlarge a proxy and enlarge ancestors as necessary.
    /// </summary>
    [Obsolete("Use MoveProxy with the desired bounds instead.", false)]
    public void EnlargeProxy(int proxyId, AABB aabb)
    {
        AABB old = GetProxyBounds(proxyId);
        MoveProxy(proxyId, new AABB(Vec2.Min(old.LowerBound, aabb.LowerBound), Vec2.Max(old.UpperBound, aabb.UpperBound)));
    }

    /// <summary>
    /// Modify the category bits on a proxy.
    /// </summary>
    /// <param name="proxyId">The proxy id.</param>
    /// <param name="categoryBits">The category bits.</param>
    public void SetCategoryBits(int proxyId, uint64_t categoryBits) => b2DynamicTree_SetCategoryBits(handle, proxyId, categoryBits);

    /// <summary>
    /// Get the category bits on a proxy.
    /// </summary>
    /// <param name="proxyId">The proxy id.</param>
    public uint64_t GetCategoryBits(int proxyId) => b2DynamicTree_GetCategoryBits(handle, proxyId);

    private static bool TreeQueryCallbackThunk<TContext>(int proxyId, uint64_t userData, nint context) where TContext : class
    {
        var contextBuffer = (nint*)context;
        TContext contextObj = (TContext)GCHandle.FromIntPtr(contextBuffer[0]).Target!;
        var callback = (TreeQueryCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(proxyId, userData, contextObj);
    }

    private static bool TreeQueryCallbackRefThunk<TContext>(int proxyId, uint64_t userData, nint context) where TContext : unmanaged
    {
        var contextBuffer = (nint*)context;
        ref TContext contextObj = ref *(TContext*)contextBuffer[0];
        var callback = (TreeQueryRefCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(proxyId, userData, ref contextObj);
    }

    /// <summary>
    /// Query this tree for proxies overlapping an <see cref="AABB"/>.
    /// </summary>
    /// <remarks>
    /// <para>The callback class is called for each proxy that overlaps the supplied <see cref="AABB"/>.</para>
    /// </remarks>
    /// <returns>Performance data</returns>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public TreeStats Query<TContext>(AABB aabb, uint64_t maskBits, TreeQueryCallback<TContext> callback, TContext context) where TContext : class
    {
        var contextBuffer = stackalloc nint[2];
        contextBuffer[0] = GCHandle.ToIntPtr(GCHandle.Alloc(context));
        contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        try
        {
            return b2DynamicTree_OverlapAABB(handle, aabb, maskBits, TreeQueryCallbackThunk<TContext>, (nint)contextBuffer);
        }
        finally
        {
            GCHandle.FromIntPtr(contextBuffer[0]).Free();
            GCHandle.FromIntPtr(contextBuffer[1]).Free();
        }
    }

    /// <summary>
    /// Query this tree for proxies overlapping an <see cref="AABB"/>.
    /// </summary>
    /// <remarks>
    /// <para>The callback is called for each proxy that overlaps the supplied <see cref="AABB"/>.</para>
    /// </remarks>
    /// <param name="aabb">Axis-aligned query bounds.</param>
    /// <param name="maskBits">The mask bits.</param>
    /// <param name="callback">Callback invoked for each query result.</param>
    /// <param name="context">Application context passed to each callback.</param>
    /// <returns>performance data</returns>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public TreeStats Query<TContext>(AABB aabb, uint64_t maskBits, TreeQueryRefCallback<TContext> callback, ref TContext context) where TContext : unmanaged
    {
        fixed (TContext* contextPtr = &context)
        {
            var contextBuffer = stackalloc nint[2];
            contextBuffer[0] = (nint)contextPtr;
            contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
            try
            {
                return b2DynamicTree_OverlapAABB(handle, aabb, maskBits, TreeQueryCallbackRefThunk<TContext>, (nint)contextBuffer);
            }
            finally
            {
                GCHandle.FromIntPtr(contextBuffer[1]).Free();
            }
        }
    }

    private static bool TreeQueryCallbackThunk(int proxyId, uint64_t userData, nint context)
    {
        var callback = (TreeQueryCallback)GCHandle.FromIntPtr(context).Target!;
        return callback(proxyId, userData);
    }

    /// <summary>
    /// Query this tree for proxies overlapping an <see cref="AABB"/>.
    /// </summary>
    /// <remarks>
    /// <para>The callback is called for each proxy that overlaps the supplied <see cref="AABB"/>.</para>
    /// </remarks>
    /// <param name="aabb">Axis-aligned query bounds.</param>
    /// <param name="maskBits">The mask bits.</param>
    /// <param name="callback">Callback invoked for each query result.</param>
    /// <returns>performance data</returns>
    public TreeStats Query(AABB aabb, uint64_t maskBits, TreeQueryCallback callback)
    {
        nint context = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        try
        {
            return b2DynamicTree_OverlapAABB(handle, aabb, maskBits, TreeQueryCallbackThunk, context);
        }
        finally
        {
            GCHandle.FromIntPtr(context).Free();
        }
    }

    /// <summary>
    /// Query this tree for proxies overlapping an <see cref="AABB"/>.
    /// </summary>
    /// <remarks>
    /// <para>The callback is called for each proxy that overlaps the supplied <see cref="AABB"/>.</para>
    /// </remarks>
    /// <param name="aabb">Axis-aligned query bounds.</param>
    /// <param name="maskBits">The mask bits.</param>
    /// <param name="callback">Callback invoked for each query result.</param>
    /// <param name="context">Application context passed to each callback.</param>
    /// <returns>performance data</returns>
    public TreeStats Query(AABB aabb, uint64_t maskBits, TreeQueryNintCallback callback, nint context) =>
        b2DynamicTree_OverlapAABB(handle, aabb, maskBits, callback, context);

    private static float TreeRayCastCallbackThunk<TContext>(in RayCastInput input, int proxyId, uint64_t userData, nint context) where TContext : class
    {
        var contextBuffer = (nint*)context;
        TContext contextObj = (TContext)GCHandle.FromIntPtr(contextBuffer[0]).Target!;
        var callback = (TreeRayCastCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(input, proxyId, userData, contextObj);
    }

    private static float TreeRayCastCallbackRefThunk<TContext>(in RayCastInput input, int proxyId, uint64_t userData, nint context) where TContext : unmanaged
    {
        var contextBuffer = (nint*)context;
        ref TContext contextObj = ref *(TContext*)contextBuffer[0];
        var callback = (TreeRayCastRefCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(input, proxyId, userData, ref contextObj);
    }

    /// <summary>
    /// Ray cast against the proxies in this tree.
    /// </summary>
    /// <remarks>
    /// <para>This relies on the callback to perform a exact ray cast in the case were the proxy contains a shape.</para>
    /// <para>The callback also performs the any collision filtering.</para>
    /// <para>This has performance roughly equal to k * log(n), where k is the number of collisions and n is the number of proxies in the tree.</para>
    /// </remarks>
    /// <param name="input">The ray cast input data. The ray extends from p1 to p1 + maxFraction * (p2 - p1)</param>
    /// <param name="maskBits">Mask bit hint: `bool accept = (maskBits &amp; node-&gt;categoryBits) != 0;`</param>
    /// <param name="callback">A callback class that is called for each proxy that is hit by the ray</param>
    /// <param name="context">User context that is passed to the callback</param>
    /// <returns>Performance data</returns>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public TreeStats RayCast<TContext>(in RayCastInput input, uint64_t maskBits, TreeRayCastCallback<TContext> callback, TContext context) where TContext : class
    {
        nint* contextBuffer = stackalloc nint[2];
        contextBuffer[0] = GCHandle.ToIntPtr(GCHandle.Alloc(context));
        contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        try
        {
            return b2DynamicTree_CastRay(handle, input, maskBits, TreeRayCastCallbackThunk<TContext>, (nint)contextBuffer);
        }
        finally
        {
            GCHandle.FromIntPtr(contextBuffer[0]).Free();
            GCHandle.FromIntPtr(contextBuffer[1]).Free();
        }
    }

    /// <summary>
    /// Ray cast against the proxies in this tree.
    /// </summary>
    /// <remarks>
    /// <para>This relies on the callback to perform an exact ray cast in the case where the proxy contains a shape.</para>
    /// <para>The callback also performs any collision filtering.</para>
    /// <para>This has performance roughly equal to k * log(n), where k is the number of collisions and n is the number of proxies in the tree.</para>
    /// <para>Bit-wise filtering using mask bits can improve performance in some scenarios.</para>
    /// <para>However, this filtering may be approximate, so the user should still apply filtering to results.</para>
    /// </remarks>
    /// <param name="input">The ray cast input data. The ray extends from p1 to p1 + maxFraction * (p2 - p1)</param>
    /// <param name="maskBits">Mask bit hint: `bool accept = (maskBits &amp; node-&gt;categoryBits) != 0;`</param>
    /// <param name="callback">A callback class that is called for each proxy that is hit by the ray</param>
    /// <param name="context">User context that is passed to the callback</param>
    /// <returns>performance data</returns>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public TreeStats RayCast<TContext>(in RayCastInput input, uint64_t maskBits, TreeRayCastRefCallback<TContext> callback, ref TContext context) where TContext : unmanaged
    {
        fixed (TContext* contextPtr = &context)
        {
            nint* contextBuffer = stackalloc nint[2];
            contextBuffer[0] = (nint)contextPtr;
            contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
            try
            {
                return b2DynamicTree_CastRay(handle, input, maskBits, TreeRayCastCallbackRefThunk<TContext>, (nint)contextBuffer);
            }
            finally
            {
                GCHandle.FromIntPtr(contextBuffer[1]).Free();
            }
        }
    }

    private static float TreeRayCastCallbackThunk(in RayCastInput input, int proxyId, uint64_t userData, nint context)
    {
        var callback = (TreeRayCastCallback)GCHandle.FromIntPtr(context).Target!;
        return callback(input, proxyId, userData);
    }

    /// <summary>
    /// Ray cast against the proxies in this tree.
    /// </summary>
    /// <remarks>
    /// <para>This relies on the callback to perform an exact ray cast in the case where the proxy contains a shape.</para>
    /// <para>The callback also performs any collision filtering.</para>
    /// <para>This has performance roughly equal to k * log(n), where k is the number of collisions and n is the number of proxies in the tree.</para>
    /// <para>Bit-wise filtering using mask bits can improve performance in some scenarios.</para>
    /// <para>However, this filtering may be approximate, so the user should still apply filtering to results.</para>
    /// </remarks>
    /// <param name="input">The ray cast input data. The ray extends from p1 to p1 + maxFraction * (p2 - p1)</param>
    /// <param name="maskBits">Mask bit hint: `bool accept = (maskBits &amp; node-&gt;categoryBits) != 0;`</param>
    /// <param name="callback">A callback class that is called for each proxy that is hit by the ray</param>
    /// <returns>performance data</returns>
    public TreeStats RayCast(in RayCastInput input, uint64_t maskBits, TreeRayCastCallback callback)
    {
        nint context = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        try
        {
            return b2DynamicTree_CastRay(handle, input, maskBits, TreeRayCastCallbackThunk, context);
        }
        finally
        {
            GCHandle.FromIntPtr(context).Free();
        }
    }

    /// <summary>
    /// Ray cast against the proxies in this tree.
    /// </summary>
    /// <remarks>
    /// <para>This relies on the callback to perform an exact ray cast in the case where the proxy contains a shape.</para>
    /// <para>The callback also performs any collision filtering.</para>
    /// <para>This has performance roughly equal to k * log(n), where k is the number of collisions and n is the number of proxies in the tree.</para>
    /// <para>Bit-wise filtering using mask bits can improve performance in some scenarios.</para>
    /// <para>However, this filtering may be approximate, so the user should still apply filtering to results.</para>
    /// </remarks>
    /// <param name="input">The ray cast input data. The ray extends from p1 to p1 + maxFraction * (p2 - p1)</param>
    /// <param name="maskBits">Mask bit hint: `bool accept = (maskBits &amp; node-&gt;categoryBits) != 0;`</param>
    /// <param name="callback">A callback class that is called for each proxy that is hit by the ray</param>
    /// <param name="context">User context that is passed to the callback</param>
    /// <returns>performance data</returns>
    public TreeStats RayCast(in RayCastInput input, uint64_t maskBits, TreeRayCastNintCallback callback, nint context)
    {
        return b2DynamicTree_CastRay(handle, input, maskBits, callback, context);
    }

    private static float TreeShapeCastCallbackThunk<TContext>(in ShapeCastInput input, int proxyId, uint64_t userData, nint context) where TContext : class
    {
        var contextBuffer = (nint*)context;
        TContext contextObj = (TContext)GCHandle.FromIntPtr(contextBuffer[0]).Target!;
        var callback = (TreeShapeCastCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(input, proxyId, userData, contextObj);
    }

    private static float TreeShapeCastCallbackRefThunk<TContext>(in ShapeCastInput input, int proxyId, uint64_t userData, nint context) where TContext : unmanaged
    {
        var contextBuffer = (nint*)context;
        ref TContext contextObj = ref *(TContext*)contextBuffer[0];
        var callback = (TreeShapeCastRefCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(input, proxyId, userData, ref contextObj);
    }

    /// <summary>
    /// Ray cast against the proxies in this tree.
    /// </summary>
    /// <remarks>
    /// <para>This relies on the callback to perform a exact ray cast in the case were the proxy contains a shape.</para>
    /// <para>The callback also performs the any collision filtering.</para>
    /// <para>This has performance roughly equal to k * log(n), where k is the number of collisions and n is the number of proxies in the tree.</para>
    /// </remarks>
    /// <param name="input">The ray cast input data. The ray extends from p1 to p1 + maxFraction * (p2 - p1).</param>
    /// <param name="maskBits">Filter bits: `bool accept = (maskBits &amp; node-&gt;categoryBits) != 0;`</param>
    /// <param name="callback">A callback class that is called for each proxy that is hit by the shape</param>
    /// <param name="context">User context that is passed to the callback</param>
    /// <returns>Performance data</returns>
    [Obsolete("Native tree shape casts were replaced by CastBox. Use CastBox for broad-phase traversal and perform an exact shape test in the callback.", true)]
    public TreeStats ShapeCast<TContext>(in ShapeCastInput input, uint64_t maskBits, TreeShapeCastCallback<TContext> callback, TContext context) where TContext : class
    {
        nint* contextBuffer = stackalloc nint[2];
        contextBuffer[0] = GCHandle.ToIntPtr(GCHandle.Alloc(context));
        contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        try
        {
            return b2DynamicTree_ShapeCast(handle, input, maskBits, TreeShapeCastCallbackThunk<TContext>, (nint)contextBuffer);
        }
        finally
        {
            GCHandle.FromIntPtr(contextBuffer[0]).Free();
            GCHandle.FromIntPtr(contextBuffer[1]).Free();
        }
    }

    /// <summary>
    /// Ray cast against the proxies in this tree.
    /// </summary>
    /// <remarks>
    /// <para>This relies on the callback to perform a exact ray cast in the case were the proxy contains a shape.</para>
    /// <para>The callback also performs the any collision filtering.</para>
    /// <para>This has performance roughly equal to k * log(n), where k is the number of collisions and n is the number of proxies in the tree.</para>
    /// </remarks>
    /// <param name="input">The ray cast input data. The ray extends from p1 to p1 + maxFraction * (p2 - p1).</param>
    /// <param name="maskBits">Filter bits: `bool accept = (maskBits &amp; node-&gt;categoryBits) != 0;`</param>
    /// <param name="callback">A callback class that is called for each proxy that is hit by the shape</param>
    /// <param name="context">User context that is passed to the callback</param>
    /// <returns>Performance data</returns>
    [Obsolete("Native tree shape casts were replaced by CastBox. Use CastBox for broad-phase traversal and perform an exact shape test in the callback.", true)]
    public TreeStats ShapeCast<TContext>(in ShapeCastInput input, uint64_t maskBits, TreeShapeCastRefCallback<TContext> callback, ref TContext context) where TContext : unmanaged
    {
        fixed (TContext* contextPtr = &context)
        {
            nint* contextBuffer = stackalloc nint[2];
            contextBuffer[0] = (nint)contextPtr;
            contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
            try
            {
                return b2DynamicTree_ShapeCast(handle, input, maskBits, TreeShapeCastCallbackRefThunk<TContext>, (nint)contextBuffer);
            }
            finally
            {
                GCHandle.FromIntPtr(contextBuffer[1]).Free();
            }
        }
    }

    private static float TreeShapeCastCallbackThunk(in ShapeCastInput input, int proxyId, uint64_t userData, nint context)
    {
        var callback = (TreeShapeCastCallback)GCHandle.FromIntPtr(context).Target!;
        return callback(input, proxyId, userData);
    }

    /// <summary>
    /// Ray cast against the proxies in this tree.
    /// </summary>
    /// <remarks>
    /// <para>This relies on the callback to perform a exact ray cast in the case were the proxy contains a shape.</para>
    /// <para>The callback also performs the any collision filtering.</para>
    /// <para>This has performance roughly equal to k * log(n), where k is the number of collisions and n is the number of proxies in the tree.</para>
    /// </remarks>
    /// <param name="input">The ray cast input data. The ray extends from p1 to p1 + maxFraction * (p2 - p1).</param>
    /// <param name="maskBits">Filter bits: `bool accept = (maskBits &amp; node-&gt;categoryBits) != 0;`</param>
    /// <param name="callback">A callback class that is called for each proxy that is hit by the shape</param>
    /// <returns>Performance data</returns>
    [Obsolete("Native tree shape casts were replaced by CastBox. Use CastBox for broad-phase traversal and perform an exact shape test in the callback.", true)]
    public TreeStats ShapeCast(in ShapeCastInput input, uint64_t maskBits, TreeShapeCastCallback callback)
    {
        nint context = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        try
        {
            return b2DynamicTree_ShapeCast(handle, input, maskBits, TreeShapeCastCallbackThunk, context);
        }
        finally
        {
            GCHandle.FromIntPtr(context).Free();
        }
    }

    /// <summary>
    /// Ray cast against the proxies in this tree.
    /// </summary>
    /// <remarks>
    /// <para>This relies on the callback to perform a exact ray cast in the case were the proxy contains a shape.</para>
    /// <para>The callback also performs the any collision filtering.</para>
    /// <para>This has performance roughly equal to k * log(n), where k is the number of collisions and n is the number of proxies in the tree.</para>
    /// </remarks>
    /// <param name="input">The ray cast input data. The ray extends from p1 to p1 + maxFraction * (p2 - p1).</param>
    /// <param name="maskBits">Filter bits: `bool accept = (maskBits &amp; node-&gt;categoryBits) != 0;`</param>
    /// <param name="callback">A callback class that is called for each proxy that is hit by the shape</param>
    /// <param name="context">User context that is passed to the callback</param>
    /// <returns>Performance data</returns>
    [Obsolete("Native tree shape casts were replaced by CastBox. Use CastBox for broad-phase traversal and perform an exact shape test in the callback.", true)]
    public TreeStats ShapeCast(in ShapeCastInput input, uint64_t maskBits, TreeShapeCastNintCallback callback, nint context)
    {
        return b2DynamicTree_ShapeCast(handle, input, maskBits, callback, context);
    }

    /// <summary>
    /// Get the height of this binary tree.
    /// </summary>
    public int Height => b2DynamicTree_GetHeight(handle);

    /// <summary>
    /// Get the ratio of the sum of the internal node areas to the root area.
    /// </summary>
    public float AreaRatio => b2DynamicTree_GetAreaRatio(handle);

    /// <summary>
    /// Get the bounding box that contains this entire tree
    /// </summary>
    public AABB RootBounds => b2DynamicTree_GetRootBounds(handle);

    /// <summary>
    /// Get the number of proxies created
    /// </summary>
    public int ProxyCount => b2DynamicTree_GetProxyCount(handle);

    /// <summary>
    /// Legacy explicit tree-rebuilding operation, unavailable in Box2D 3.2.
    /// </summary>
    /// <remarks>
    /// <para>Explicit tree rebuilding was removed. The native tree maintains itself through proxy updates.</para>
    /// </remarks>
    /// <param name="fullBuild">If true, the tree is fully rebuilt. If false, only the boxes that have changed are rebuilt.</param>
    /// <exception cref="NotSupportedException">The original native operation is unavailable.</exception>
    [Obsolete("Explicit tree rebuilding was removed. The native tree maintains itself through proxy updates.", true)]
    public int Rebuild(bool fullBuild) => throw new NotSupportedException("Update proxies with MoveProxy; rebuilding is internal.");

    /// <summary>
    /// Get the number of bytes used by this tree
    /// </summary>
    [Obsolete("Use AllocatedByteCount for a pointer-sized count.", false)]
    public int ByteCount => unchecked((int)AllocatedByteCount);
    /// <summary>
    /// Get the number of bytes used by this tree
    /// </summary>
    public nuint AllocatedByteCount => b2DynamicTree_GetByteCount(handle);

    /// <summary>
    /// Get proxy user data
    /// </summary>
    /// <param name="proxyId">The proxy id.</param>
    public uint64_t GetUserData(int proxyId) => b2DynamicTree_GetUserData(handle, proxyId);

    /// <summary>
    /// Get the <see cref="AABB"/> of a proxy in this tree
    /// </summary>
    /// <remarks>
    /// <para>Use <see cref="GetProxyBounds"/> instead.</para>
    /// </remarks>
    /// <param name="proxyId">The proxy id.</param>
    [Obsolete("Use GetProxyBounds instead.", false)]
    public AABB GetAABB(int proxyId) => b2DynamicTree_GetProxyBounds(handle, proxyId);

    /// <summary>
    /// Validate this tree.
    /// </summary>
    public void Validate() => b2DynamicTree_Validate(handle);

    /// <summary>
    /// Validate this tree.
    /// </summary>
    /// <remarks>
    /// <para>For testing.</para>
    /// </remarks>
    [Obsolete("Use Validate; enlarged-node state is no longer exposed.", false)]
    public void ValidateNoEnlarged() => Validate();
    private static TreeStats b2DynamicTree_ShapeCast(nint tree, in ShapeCastInput input, ulong mask, TreeShapeCastNintCallback callback, nint context) => throw new NotSupportedException("Use CastBox.");
    /// <summary>
    /// Get the <see cref="AABB"/> of a proxy in this tree
    /// </summary>
    /// <param name="proxyId">The proxy id.</param>
    public AABB GetProxyBounds(int proxyId) => b2DynamicTree_GetProxyBounds(handle, proxyId);
    /// <summary>
    /// Cast a swept <see cref="AABB"/> through this tree.
    /// </summary>
    /// <remarks>
    /// <para>This has performance roughly equal to k * log(n), where k is the number of collisions and n is the number of proxies in the tree.</para>
    /// </remarks>
    /// <param name="input">the <see cref="AABB"/> cast input. The box sweeps from its origin to origin + maxFraction * translation.</param>
    /// <param name="maskBits">filter bits: `bool accept = (maskBits &amp; proxy-&gt;categoryBits) != 0;`</param>
    /// <param name="callback">a callback that is called for each proxy the swept box may hit</param>
    /// <param name="context">user context that is passed to the callback</param>
    /// <returns>performance data</returns>
    public TreeStats CastBox(in BoxCastInput input, ulong maskBits, TreeBoxCastCallback callback, nint context) => b2DynamicTree_CastBox(handle, input, maskBits, callback, context);
}
