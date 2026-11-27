namespace Box2D;

public sealed partial class World
{
    /// <summary>
    /// Cast a shape through this world.
    /// </summary>
    /// <remarks>
    /// <para>Similar to a ray cast except that a shape is cast instead of a point.</para>
    /// <para>The proxy points are relative to the origin.</para>
    /// <para>Callback points are world positions.</para>
    /// <para>See: <see cref="CastRay(Pos2, Vec2, QueryFilter, CastResultCallback)"/></para>
    /// <para>This binding uses single precision. The origin defines the query frame; it does not enable double-precision large-world mode.</para>
    /// </remarks>
    /// <param name="origin">World-space origin relative to which the query geometry is expressed.</param>
    /// <param name="proxy">Shape proxy with points relative to the query origin.</param>
    /// <param name="translation">Sweep translation, usually in meters; this vector also determines the maximum travel distance.</param>
    /// <param name="filter">Category and mask bits used to filter query candidates.</param>
    /// <param name="callback">Callback invoked for each query result.</param>
    /// <param name="context">Application context passed to each callback.</param>
    /// <returns>Broad-phase traversal statistics, including node and leaf visits.</returns>
    public TreeStats CastShape(Pos2 origin, in ShapeProxy proxy, Vec2 translation, QueryFilter filter, CastResultNintCallback callback, nint context = 0) => b2World_CastShape(id, origin, proxy, translation, filter, callback, context);
    /// <summary>
    /// Overlap test for all shapes in this world that *potentially* overlap the provided <see cref="AABB"/>.
    /// </summary>
    /// <remarks>
    /// <para>The <see cref="AABB"/> is relative to the origin, which keeps the test precise far from the world origin in large world mode.</para>
    /// <para>Near the origin pass <see cref="Vec2.Zero"/> and a world <see cref="AABB"/>.</para>
    /// <para>This binding uses single precision. The origin defines the query frame; it does not enable double-precision large-world mode.</para>
    /// </remarks>
    /// <param name="origin">World-space origin relative to which the query geometry is expressed.</param>
    /// <param name="bounds">Axis-aligned query bounds relative to the supplied origin.</param>
    /// <param name="filter">Category and mask bits used to filter query candidates.</param>
    /// <param name="callback">Callback invoked for each query result.</param>
    /// <param name="context">Application context passed to each callback.</param>
    /// <returns>Broad-phase traversal statistics, including node and leaf visits.</returns>
    public TreeStats OverlapAABB(Pos2 origin, AABB bounds, QueryFilter filter, OverlapResultNintCallback callback, nint context = 0) => b2World_OverlapAABB(id, origin, bounds, filter, callback, context);
    /// <summary>
    /// Overlap test for all shapes in this world that overlap the provided shape proxy.
    /// </summary>
    /// <remarks>
    /// <para>The proxy points are relative to the origin.</para>
    /// <para>Near the origin pass <see cref="Vec2.Zero"/> and world points.</para>
    /// <para>This binding uses single precision. The origin defines the query frame; it does not enable double-precision large-world mode.</para>
    /// </remarks>
    /// <param name="origin">World-space origin relative to which the query geometry is expressed.</param>
    /// <param name="proxy">Shape proxy with points relative to the query origin.</param>
    /// <param name="filter">Category and mask bits used to filter query candidates.</param>
    /// <param name="callback">Callback invoked for each query result.</param>
    /// <param name="context">Application context passed to each callback.</param>
    /// <returns>Broad-phase traversal statistics, including node and leaf visits.</returns>
    public TreeStats OverlapShape(Pos2 origin, in ShapeProxy proxy, QueryFilter filter, OverlapResultNintCallback callback, nint context = 0) => b2World_OverlapShape(id, origin, proxy, filter, callback, context);
    /// <summary>
    /// Cast a capsule mover through this world.
    /// </summary>
    /// <remarks>
    /// <para>This is a special shape cast that handles sliding along other shapes while reducing clipping.</para>
    /// <para>The mover capsule is relative to the origin.</para>
    /// <para>Near the origin pass <see cref="Vec2.Zero"/> and a world capsule.</para>
    /// <para>Returns the translation fraction at the first hit.</para>
    /// <para>This binding uses single precision. The origin defines the query frame; it does not enable double-precision large-world mode.</para>
    /// </remarks>
    /// <param name="origin">World-space origin relative to which the query geometry is expressed.</param>
    /// <param name="mover">Mover capsule in the query origin's local frame.</param>
    /// <param name="translation">Sweep translation, usually in meters; this vector also determines the maximum travel distance.</param>
    /// <param name="filter">Category and mask bits used to filter query candidates.</param>
    public float CastMover(Pos2 origin, in Capsule mover, Vec2 translation, QueryFilter filter) => b2World_CastMover(id, origin, mover, translation, filter);
    /// <summary>
    /// Collide a capsule mover with this world, gathering collision planes that can be fed to <see cref="Character_Movement.Mover.SolvePlanes(in Vec2, Character_Movement.CollisionPlane[])"/>.
    /// </summary>
    /// <remarks>
    /// <para>Useful for kinematic character movement.</para>
    /// <para>The mover capsule and the resulting planes are relative to the origin.</para>
    /// <para>This binding uses single precision. The origin defines the query frame; it does not enable double-precision large-world mode.</para>
    /// </remarks>
    /// <param name="origin">World-space origin relative to which the query geometry is expressed.</param>
    /// <param name="mover">Mover capsule in the query origin's local frame.</param>
    /// <param name="filter">Category and mask bits used to filter query candidates.</param>
    /// <param name="callback">Callback invoked for each query result.</param>
    /// <param name="context">Application context passed to each callback.</param>
    public void CollideMover(Pos2 origin, in Capsule mover, QueryFilter filter, PlaneResultNintCallback callback, nint context = 0) => b2World_CollideMover(id, origin, mover, filter, callback, context);
}
