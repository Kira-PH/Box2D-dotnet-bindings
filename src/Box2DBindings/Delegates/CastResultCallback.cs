namespace Box2D;

/// <summary>
/// Process a world-space ray- or shape-cast hit and control subsequent traversal.
/// </summary>
/// <remarks>
/// <para>Return -1 to ignore the shape, 0 to terminate, fraction to clip the remaining cast, or 1 to continue without clipping. Initial overlap produces a zero fraction and zero normal.</para>
/// </remarks>
/// <param name="shape"><see cref="Shape"/> reported by the query.</param>
/// <param name="point">World-space point of initial intersection.</param>
/// <param name="normal">World-space normal from shape A toward shape B, or the hit surface normal for a cast.</param>
/// <param name="fraction">Fraction of the cast translation at the hit; zero for initial overlap.</param>
/// <param name="context">Application context passed through from the registering/querying call.</param>
/// <returns>The fraction or traversal-control value described above.</returns>
/// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
public delegate float CastResultCallback<in TContext>(Shape shape, Pos2 point, Vec2 normal, float fraction, TContext context) where TContext : class;

/// <summary>
/// Process a world-space ray- or shape-cast hit and control subsequent traversal.
/// </summary>
/// <remarks>
/// <para>Return -1 to ignore the shape, 0 to terminate, fraction to clip the remaining cast, or 1 to continue without clipping. Initial overlap produces a zero fraction and zero normal.</para>
/// </remarks>
/// <param name="shape"><see cref="Shape"/> reported by the query.</param>
/// <param name="point">World-space point of initial intersection.</param>
/// <param name="normal">World-space normal from shape A toward shape B, or the hit surface normal for a cast.</param>
/// <param name="fraction">Fraction of the cast translation at the hit; zero for initial overlap.</param>
/// <param name="context">Application context passed through from the registering/querying call.</param>
/// <returns>The fraction or traversal-control value described above.</returns>
/// <typeparam name="TContext">Type of application context supplied to the callback.</typeparam>
public delegate float CastResultRefCallback<TContext>(Shape shape, Pos2 point, Vec2 normal, float fraction, ref TContext context) where TContext : unmanaged;

/// <summary>
/// Process a world-space ray- or shape-cast hit and control subsequent traversal.
/// </summary>
/// <remarks>
/// <para>Return -1 to ignore the shape, 0 to terminate, fraction to clip the remaining cast, or 1 to continue without clipping. Initial overlap produces a zero fraction and zero normal.</para>
/// </remarks>
/// <param name="shape"><see cref="Shape"/> reported by the query.</param>
/// <param name="point">World-space point of initial intersection.</param>
/// <param name="normal">World-space normal from shape A toward shape B, or the hit surface normal for a cast.</param>
/// <param name="fraction">Fraction of the cast translation at the hit; zero for initial overlap.</param>
/// <returns>The fraction or traversal-control value described above.</returns>
public delegate float CastResultCallback(Shape shape, Pos2 point, Vec2 normal, float fraction);

/// <summary>
/// Process a world-space ray- or shape-cast hit and control subsequent traversal.
/// </summary>
/// <remarks>
/// <para>Return -1 to ignore the shape, 0 to terminate, fraction to clip the remaining cast, or 1 to continue without clipping. Initial overlap produces a zero fraction and zero normal.</para>
/// </remarks>
/// <param name="shape"><see cref="Shape"/> reported by the query.</param>
/// <param name="point">World-space point of initial intersection.</param>
/// <param name="normal">World-space normal from shape A toward shape B, or the hit surface normal for a cast.</param>
/// <param name="fraction">Fraction of the cast translation at the hit; zero for initial overlap.</param>
/// <param name="context">Application context passed through from the registering/querying call.</param>
/// <returns>The fraction or traversal-control value described above.</returns>
public delegate float CastResultNintCallback(Shape shape, Pos2 point, Vec2 normal, float fraction, nint context);
