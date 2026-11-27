using Box2D.Character_Movement;
using System.Runtime.InteropServices;

namespace Box2D;

public partial class World
{
#region CallbackThunks
    private static float CastResultThunk(Shape shape, Pos2 point, Vec2 normal, float fraction, nint ctx)
    {
        var callback = (CastResultCallback)GCHandle.FromIntPtr(ctx).Target!;
        return callback(shape, point, normal, fraction);
    }
    
    private static unsafe float CastResultThunk<TContext>(Shape shape, Pos2 point, Vec2 normal, float fraction, nint ctx) where TContext : class
    {
        var contextBuffer = (nint*)ctx;
        TContext contextObj = (TContext)GCHandle.FromIntPtr(contextBuffer[0]).Target!;
        var callback = (CastResultCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(shape, point, normal, fraction, contextObj);
    }

    private static unsafe float CastResultRefThunk<TContext>(Shape shape, Pos2 point, Vec2 normal, float fraction, nint ctx) where TContext : unmanaged
    {
        var contextBuffer = (nint*)ctx;
        ref TContext contextObj = ref *(TContext*)contextBuffer[0];
        var callback = (CastResultRefCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(shape, point, normal, fraction, ref contextObj);
    }

    private static bool PlaneResultThunk(Shape shape, in PlaneResult plane, nint context)
    {
        var callback = (PlaneResultCallback)GCHandle.FromIntPtr(context).Target!;
        return callback(shape, plane);
    }
    
    private static unsafe bool PlaneResultThunk<TContext>(Shape shape, in PlaneResult plane, nint context) where TContext : class
    {
        var contextBuffer = (nint*)context;
        TContext contextObj = (TContext)GCHandle.FromIntPtr(contextBuffer[0]).Target!;
        var callback = (PlaneResultCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(shape, plane, contextObj);
    }
    
    private static unsafe bool PlaneResultRefThunk<TContext>(Shape shape, in PlaneResult plane, nint context) where TContext : unmanaged
    {
        var contextBuffer = (nint*)context;
        ref TContext contextObj = ref *(TContext*)contextBuffer[0];
        var callback = (PlaneResultRefCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(shape, plane, ref contextObj);
    }

    private static unsafe bool OverlapResultThunk<TContext>(Shape shape, nint ptr) where TContext : class
    {
        var contextBuffer = (nint*)ptr;
        TContext context = (TContext)GCHandle.FromIntPtr(contextBuffer[0]).Target!;
        var callback = (OverlapResultCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(shape, context);
    }
    
    private static unsafe bool OverlapResultRefThunk<TContext>(Shape shape, nint ptr) where TContext : unmanaged
    {
        var contextBuffer = (nint*)ptr;
        ref TContext context = ref *(TContext*)contextBuffer[0];
        var callback = (OverlapResultRefCallback<TContext>)GCHandle.FromIntPtr(contextBuffer[1]).Target!;
        return callback(shape, ref context);
    }

    private static bool OverlapResultThunk(Shape shape, nint ptr)
    {
        var callback = (OverlapResultCallback)GCHandle.FromIntPtr(ptr).Target!;
        return callback(shape);
    }

#endregion

#region RayCastClosest

    /// <summary>
    /// Cast a ray into this world to collect the closest hit.
    /// </summary>
    /// <remarks>
    /// <para>This is a convenience function.</para>
    /// <para>Ignores initial overlap.</para>
    /// <para>This is less general than <see cref="CastRay(Pos2, Vec2, QueryFilter, CastResultCallback)"/> and does not allow for custom filtering.</para>
    /// </remarks>
    /// <param name="origin">The start point of the ray</param>
    /// <param name="translation">The translation of the ray from the start point to the end point</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <returns>The ray result</returns>
    public RayResult CastRayClosest(Pos2 origin, Vec2 translation, QueryFilter filter) => b2World_CastRayClosest(id, origin, translation, filter);

#endregion

#region CastRay

    /// <summary>
    /// Cast a ray into this world to collect shapes in the path of the ray.
    /// </summary>
    /// <param name="origin">The start point of the ray</param>
    /// <param name="translation">The translation of the ray from the start point to the end point</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <param name="context">A user context that is passed along to the callback function</param>
    /// <returns>Traversal performance counters</returns>
    /// <remarks>Your callback function controls whether you get the closest point, any point, or n-points. The ray-cast ignores shapes that contain the starting point. The callback function may receive shapes in any order</remarks>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public unsafe TreeStats CastRay<TContext>(Pos2 origin, Vec2 translation, QueryFilter filter, CastResultCallback<TContext> callback, TContext context) where TContext : class
    {
        nint* contextBuffer = stackalloc nint[2];
        contextBuffer[0] = GCHandle.ToIntPtr(GCHandle.Alloc(context));
        contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        try
        {
            return b2World_CastRay(id, origin, translation, filter, CastResultThunk<TContext>, (nint)contextBuffer);
        }
        finally
        {
            GCHandle.FromIntPtr(contextBuffer[0]).Free();
            GCHandle.FromIntPtr(contextBuffer[1]).Free();
        }
    }

    /// <summary>
    /// Cast a ray into this world to collect shapes in the path of the ray.
    /// </summary>
    /// <remarks>
    /// <para>Your callback function controls whether you get the closest point, any point, or n-points.</para>
    /// <para>Note: The callback function may receive shapes in any order</para>
    /// <para>The ray-cast ignores shapes that contain the starting point.</para>
    /// </remarks>
    /// <param name="origin">The start point of the ray</param>
    /// <param name="translation">The translation of the ray from the start point to the end point</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <param name="context">A user context that is passed along to the callback function</param>
    /// <returns>traversal performance counters</returns>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public unsafe TreeStats CastRay<TContext>(Pos2 origin, Vec2 translation, QueryFilter filter, CastResultRefCallback<TContext> callback, ref TContext context) where TContext : unmanaged
    {
        fixed (TContext* contextPtr = &context)
        {
            nint* contextBuffer = stackalloc nint[2];
            contextBuffer[0] = (nint)contextPtr;
            contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
            try
            {
                return b2World_CastRay(id, origin, translation, filter, CastResultRefThunk<TContext>, (nint)contextBuffer);
            }
            finally
            {
                GCHandle.FromIntPtr(contextBuffer[1]).Free();
            }
        }
    }
    
    /// <summary>
    /// Cast a ray into this world to collect shapes in the path of the ray.
    /// </summary>
    /// <remarks>
    /// <para>Your callback function controls whether you get the closest point, any point, or n-points.</para>
    /// <para>Note: The callback function may receive shapes in any order</para>
    /// <para>Your callback function controls whether you get the closest point, any point, or n-points.<br/> /// <i>Note: The callback function may receive shapes in any order</i></para>
    /// </remarks>
    /// <param name="origin">The start point of the ray</param>
    /// <param name="translation">The translation of the ray from the start point to the end point</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <returns>traversal performance counters</returns>
    public TreeStats CastRay(Pos2 origin, Vec2 translation, QueryFilter filter, CastResultCallback callback)
    {
        nint contextBuffer = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        try
        {
            return b2World_CastRay(id, origin, translation, filter, CastResultThunk, contextBuffer);
        }
        finally
        {
            GCHandle.FromIntPtr(contextBuffer).Free();
        }
    }

    /// <summary>
    /// Cast a ray into this world to collect shapes in the path of the ray.
    /// </summary>
    /// <remarks>
    /// <para>Your callback function controls whether you get the closest point, any point, or n-points.</para>
    /// <para>Note: The callback function may receive shapes in any order</para>
    /// <para>Your callback function controls whether you get the closest point, any point, or n-points.<br/> /// <i>Note: The callback function may receive shapes in any order</i></para>
    /// </remarks>
    /// <param name="origin">The start point of the ray</param>
    /// <param name="translation">The translation of the ray from the start point to the end point</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <param name="context">A user context that is passed along to the callback function</param>
    /// <returns>traversal performance counters</returns>
    public TreeStats CastRay(Pos2 origin, Vec2 translation, QueryFilter filter, CastResultNintCallback callback, nint context)
    {
        return b2World_CastRay(id, origin, translation, filter, callback, context);
    }

#endregion

#region CastShape

    /// <summary>
    /// Cast a shape through this world.
    /// </summary>
    /// <remarks>
    /// <para>Similar to a cast ray except that a shape is cast instead of a point.</para>
    /// </remarks>
    /// <param name="proxy">The shape proxy</param>
    /// <param name="translation">The translation of the shape from the start point to the end point</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <param name="context">A user context that is passed along to the callback function</param>
    /// <returns>Broad-phase traversal statistics, including node and leaf visits.</returns>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public unsafe TreeStats CastShape<TContext>(in ShapeProxy proxy, Vec2 translation, QueryFilter filter, CastResultCallback<TContext> callback, TContext context) where TContext : class
    {
        nint* contextBuffer = stackalloc nint[2];
        contextBuffer[0] = GCHandle.ToIntPtr(GCHandle.Alloc(context));
        contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        try
        {
            return b2World_CastShape(id, in proxy, translation, filter, CastResultThunk<TContext>, (nint)contextBuffer);
        }
        finally
        {
            GCHandle.FromIntPtr(contextBuffer[0]).Free();
            GCHandle.FromIntPtr(contextBuffer[1]).Free();
        }
    }

    /// <summary>
    /// Cast a shape through this world.
    /// </summary>
    /// <remarks>
    /// <para>Similar to a cast ray except that a shape is cast instead of a point.</para>
    /// </remarks>
    /// <param name="proxy">The shape proxy</param>
    /// <param name="translation">The translation of the shape from the start point to the end point</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <param name="context">A user context that is passed along to the callback function</param>
    /// <returns>Broad-phase traversal statistics, including node and leaf visits.</returns>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public unsafe TreeStats CastShape<TContext>(in ShapeProxy proxy, Vec2 translation, QueryFilter filter, CastResultRefCallback<TContext> callback, ref TContext context) where TContext : unmanaged
    {
        fixed (TContext* contextPtr = &context)
        {
            nint* contextBuffer = stackalloc nint[2];
            contextBuffer[0] = (nint)contextPtr;
            contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
            try
            {
                return b2World_CastShape(id, in proxy, translation, filter, CastResultRefThunk<TContext>, (nint)contextBuffer);
            }
            finally
            {
                GCHandle.FromIntPtr(contextBuffer[1]).Free();
            }
        }
    }
    
    /// <summary>
    /// Cast a shape through this world.
    /// </summary>
    /// <remarks>
    /// <para>Similar to a cast ray except that a shape is cast instead of a point.</para>
    /// </remarks>
    /// <param name="proxy">The shape proxy</param>
    /// <param name="translation">The translation of the shape from the start point to the end point</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <returns>Broad-phase traversal statistics, including node and leaf visits.</returns>
    public TreeStats CastShape(in ShapeProxy proxy, Vec2 translation, QueryFilter filter, CastResultCallback callback)
    {
        nint contextBuffer = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        try
        {
            return b2World_CastShape(id, in proxy, translation, filter, CastResultThunk, contextBuffer);
        }
        finally
        {
            GCHandle.FromIntPtr(contextBuffer).Free();
        }
    }

    /// <summary>
    /// Cast a shape through this world.
    /// </summary>
    /// <remarks>
    /// <para>Similar to a cast ray except that a shape is cast instead of a point.</para>
    /// </remarks>
    /// <param name="proxy">The shape proxy</param>
    /// <param name="translation">The translation of the shape from the start point to the end point</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <param name="context">A user context that is passed along to the callback function</param>
    /// <returns>Broad-phase traversal statistics, including node and leaf visits.</returns>
    public TreeStats CastShape(in ShapeProxy proxy, Vec2 translation, QueryFilter filter, CastResultNintCallback callback, nint context)
    {
        return b2World_CastShape(id, in proxy, translation, filter, callback, context);
    }

#endregion

#region CastMover

    /// <summary>
    /// Cast a capsule mover through this world.
    /// </summary>
    /// <remarks>
    /// <para>This is a special shape cast that handles sliding along other shapes while reducing clipping.</para>
    /// <para>The mover capsule is relative to the origin.</para>
    /// <para>Near the origin pass <see cref="Vec2.Zero"/> and a world capsule.</para>
    /// <para>Returns the translation fraction at the first hit.</para>
    /// </remarks>
    /// <param name="mover">The capsule mover</param>
    /// <param name="translation">The translation of the capsule from the start point to the end point</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <returns>The fraction of the translation that was completed before a collision occurred</returns>
    public float CastMover(in Capsule mover, Vec2 translation, QueryFilter filter) =>
        b2World_CastMover(id, in mover, translation, filter);

#endregion

#region CollideMover

    /// <summary>
    /// Collide a capsule mover with this world, gathering collision planes that can be fed to <see cref="Mover.SolvePlanes(in Vec2, CollisionPlane[])"/>.
    /// </summary>
    /// <remarks>
    /// <para>Useful for kinematic character movement.</para>
    /// </remarks>
    /// <param name="mover">The capsule mover</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <param name="context">A user context that is passed along to the callback function</param>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public unsafe void CollideMover<TContext>(in Capsule mover, QueryFilter filter, PlaneResultCallback<TContext> callback, TContext context) where TContext : class
    {
        nint* contextBuffer = stackalloc nint[2];
        contextBuffer[0] = GCHandle.ToIntPtr(GCHandle.Alloc(context));
        contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        
        try
        {
            b2World_CollideMover(id, in mover, filter, PlaneResultThunk<TContext>, (nint)contextBuffer);
        }
        finally
        {
            GCHandle.FromIntPtr(contextBuffer[0]).Free();
            GCHandle.FromIntPtr(contextBuffer[1]).Free();
        }
    }
    
    /// <summary>
    /// Collide a capsule mover with this world, gathering collision planes that can be fed to <see cref="Mover.SolvePlanes(in Vec2, CollisionPlane[])"/>.
    /// </summary>
    /// <remarks>
    /// <para>Useful for kinematic character movement.</para>
    /// </remarks>
    /// <param name="mover">The capsule mover</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <param name="context">A user context that is passed along to the callback function</param>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public unsafe void CollideMover<TContext>(in Capsule mover, QueryFilter filter, PlaneResultRefCallback<TContext> callback, ref TContext context) where TContext : unmanaged
    {
        fixed (TContext* contextPtr = &context)
        {
            nint* contextBuffer = stackalloc nint[2];
            contextBuffer[0] = (nint)contextPtr;
            contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
            try
            {
                b2World_CollideMover(id, in mover, filter, PlaneResultRefThunk<TContext>, (nint)contextBuffer);
            }
            finally
            {
                GCHandle.FromIntPtr(contextBuffer[1]).Free();
            }
        }
    }

    /// <summary>
    /// Collide a capsule mover with this world, gathering collision planes that can be fed to <see cref="Mover.SolvePlanes(in Vec2, CollisionPlane[])"/>.
    /// </summary>
    /// <remarks>
    /// <para>Useful for kinematic character movement.</para>
    /// </remarks>
    /// <param name="mover">The capsule mover</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    public void CollideMover(in Capsule mover, QueryFilter filter, PlaneResultCallback callback)
    {
        nint contextBuffer = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        try
        {
            b2World_CollideMover(id, in mover, filter, PlaneResultThunk, contextBuffer);
        }
        finally
        {
            GCHandle.FromIntPtr(contextBuffer).Free();
        }
    }

    /// <summary>
    /// Collide a capsule mover with this world, gathering collision planes that can be fed to <see cref="Mover.SolvePlanes(in Vec2, CollisionPlane[])"/>.
    /// </summary>
    /// <remarks>
    /// <para>Useful for kinematic character movement.</para>
    /// </remarks>
    /// <param name="mover">The capsule mover</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <param name="context">A user context that is passed along to the callback function</param>
    public void CollideMover(in Capsule mover, QueryFilter filter, PlaneResultNintCallback callback, nint context) =>
        b2World_CollideMover(id, in mover, filter, callback, context);

#endregion

#region OverlapAABB

    /// <summary>
    /// Overlap test for all shapes in this world that *potentially* overlap the provided <see cref="AABB"/>
    /// </summary>
    /// <param name="aabb">The <see cref="AABB"/></param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <param name="context">The context</param>
    /// <returns>Broad-phase traversal statistics, including node and leaf visits.</returns>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public unsafe TreeStats OverlapAABB<TContext>(AABB aabb, QueryFilter filter, OverlapResultCallback<TContext> callback, TContext context) where TContext : class
    {
        nint* contextBuffer = stackalloc nint[2];
        contextBuffer[0] = GCHandle.ToIntPtr(GCHandle.Alloc(context));
        contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        
        try
        {
            return b2World_OverlapAABB(id, aabb, filter, OverlapResultThunk<TContext>, (nint)contextBuffer);
        }
        finally
        {
            GCHandle.FromIntPtr(contextBuffer[0]).Free();
            GCHandle.FromIntPtr(contextBuffer[1]).Free();
        }
    }

    /// <summary>
    /// Overlap test for all shapes in this world that *potentially* overlap the provided <see cref="AABB"/>
    /// </summary>
    /// <param name="aabb">The <see cref="AABB"/></param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <param name="context">The context</param>
    /// <returns>Broad-phase traversal statistics, including node and leaf visits.</returns>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public unsafe TreeStats OverlapAABB<TContext>(AABB aabb, QueryFilter filter, OverlapResultRefCallback<TContext> callback, ref TContext context) where TContext : unmanaged
    {
        fixed (TContext* contextPtr = &context)
        {
            nint* contextBuffer = stackalloc nint[2];
            contextBuffer[0] = (nint)contextPtr;
            contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
            try
            {
                return b2World_OverlapAABB(id, aabb, filter, OverlapResultRefThunk<TContext>, (nint)contextBuffer);
            }
            finally
            {
                GCHandle.FromIntPtr(contextBuffer[1]).Free();
            }
        }
    }
    
    /// <summary>
    /// Overlap test for all shapes in this world that *potentially* overlap the provided <see cref="AABB"/>
    /// </summary>
    /// <param name="aabb">The <see cref="AABB"/></param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <returns>Broad-phase traversal statistics, including node and leaf visits.</returns>
    public TreeStats OverlapAABB(AABB aabb, QueryFilter filter, ref OverlapResultCallback callback)
    {
        nint contextBuffer = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        
        try
        {
            return b2World_OverlapAABB(id, aabb, filter, OverlapResultThunk, contextBuffer);
        }
        finally
        {
            GCHandle.FromIntPtr(contextBuffer).Free();
        }
    }

    /// <summary>
    /// Overlap test for all shapes in this world that *potentially* overlap the provided <see cref="AABB"/>
    /// </summary>
    /// <param name="aabb">The <see cref="AABB"/></param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <param name="context">The context</param>
    /// <returns>Broad-phase traversal statistics, including node and leaf visits.</returns>
    public TreeStats OverlapAABB(AABB aabb, QueryFilter filter, OverlapResultNintCallback callback, nint context)
    {
        return b2World_OverlapAABB(id, aabb, filter, callback, context);
    }

#endregion

#region OverlapShape

    /// <summary>
    /// Overlap test for all shapes in this world that overlap the provided shape proxy
    /// </summary>
    /// <param name="proxy">The shape proxy</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <param name="context">The context</param>
    /// <returns>Broad-phase traversal statistics, including node and leaf visits.</returns>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public unsafe TreeStats OverlapShape<TContext>(in ShapeProxy proxy, QueryFilter filter, OverlapResultCallback<TContext> callback, TContext context) where TContext : class
    {
        nint* contextBuffer = stackalloc nint[2];
        contextBuffer[0] = GCHandle.ToIntPtr(GCHandle.Alloc(context));
        contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        try
        {
            return b2World_OverlapShape(id, in proxy, filter, OverlapResultThunk<TContext>, (nint)contextBuffer);
        }
        finally
        {
            GCHandle.FromIntPtr(contextBuffer[0]).Free();
            GCHandle.FromIntPtr(contextBuffer[1]).Free();
        }
    }
    
    /// <summary>
    /// Overlap test for all shapes in this world that overlap the provided shape proxy
    /// </summary>
    /// <param name="proxy">The shape proxy</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <param name="context">The context</param>
    /// <returns>Broad-phase traversal statistics, including node and leaf visits.</returns>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public unsafe TreeStats OverlapShape<TContext>(in ShapeProxy proxy, QueryFilter filter, OverlapResultRefCallback<TContext> callback, ref TContext context) where TContext : unmanaged
    {
        fixed (TContext* contextPtr = &context)
        {
            nint* contextBuffer = stackalloc nint[2];
            contextBuffer[0] = (nint)contextPtr;
            contextBuffer[1] = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
            try
            {
                return b2World_OverlapShape(id, in proxy, filter, OverlapResultRefThunk<TContext>, (nint)contextBuffer);
            }
            finally
            {
                GCHandle.FromIntPtr(contextBuffer[1]).Free();
            }
        }
    }

    /// <summary>
    /// Overlap test for all shapes in this world that overlap the provided shape proxy
    /// </summary>
    /// <param name="proxy">The shape proxy</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <param name="context">The context</param>
    /// <returns>Broad-phase traversal statistics, including node and leaf visits.</returns>
    /// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
    public TreeStats OverlapShape<TContext>(in ShapeProxy proxy, QueryFilter filter, OverlapResultNintCallback callback, nint context)
    {
        return b2World_OverlapShape(id, in proxy, filter, callback, context);
    }

    /// <summary>
    /// Overlap test for all shapes in this world that overlap the provided shape proxy
    /// </summary>
    /// <param name="proxy">The shape proxy</param>
    /// <param name="filter">Contains bit flags to filter unwanted shapes from the results</param>
    /// <param name="callback">A user implemented callback function</param>
    /// <returns>Broad-phase traversal statistics, including node and leaf visits.</returns>
    public TreeStats OverlapShape(in ShapeProxy proxy, QueryFilter filter, OverlapResultCallback callback)
    {
        nint contextBuffer = GCHandle.ToIntPtr(GCHandle.Alloc(callback));
        try
        {
            return b2World_OverlapShape(id, in proxy, filter, OverlapResultThunk, contextBuffer);
        }
        finally
        {
            GCHandle.FromIntPtr(contextBuffer).Free();
        }
    }

#endregion
}
