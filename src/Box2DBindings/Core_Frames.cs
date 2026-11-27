namespace Box2D;

public static partial class Core
{
    /// <summary>
    /// Rotate a vector into the frame described by the rotation.
    /// </summary>
    /// <param name="rotation"><see cref="Rotation"/> represented by cosine and sine.</param>
    /// <param name="vector">Vector to rotate, without translation.</param>
    /// <returns>The rotated vector.</returns>
    public static Vec2 Rotate(Rotation rotation, Vec2 vector) => new(
        rotation.Cos * vector.X - rotation.Sin * vector.Y,
        rotation.Sin * vector.X + rotation.Cos * vector.Y);

    /// <summary>
    /// Apply the inverse rotation to a vector.
    /// </summary>
    /// <param name="rotation"><see cref="Rotation"/> whose inverse is applied.</param>
    /// <param name="vector">Vector to rotate, without translation.</param>
    /// <returns>The vector expressed in the inverse-rotated frame.</returns>
    public static Vec2 InverseRotate(Rotation rotation, Vec2 vector) => new(
        rotation.Cos * vector.X + rotation.Sin * vector.Y,
        -rotation.Sin * vector.X + rotation.Cos * vector.Y);

    /// <summary>
    /// Compute the pose of frame B relative to frame A.
    /// </summary>
    /// <param name="frameA">Pose of frame A in a common parent frame.</param>
    /// <param name="frameB">Pose of frame B in the same parent frame.</param>
    /// <returns>A transform that maps points from B's frame into A's frame.</returns>
    public static Transform RelativeTransform(Transform frameA, Transform frameB) => new(
        InverseRotate(frameA.Rotation, frameB.Position - frameA.Position),
        new Rotation(frameA.Rotation.Cos * frameB.Rotation.Cos + frameA.Rotation.Sin * frameB.Rotation.Sin,
            frameA.Rotation.Cos * frameB.Rotation.Sin - frameA.Rotation.Sin * frameB.Rotation.Cos));
}
