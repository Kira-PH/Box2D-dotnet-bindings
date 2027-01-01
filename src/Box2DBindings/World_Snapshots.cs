using System;

namespace Box2D;

public sealed partial class World
{
    // Snapshot docs: https://github.com/erincatto/box2d/blob/3fb7f9d72d4c0ac653cce9f184add2610074ebe3/docs/snapshot.md

    /// <summary>
    /// Write a snapshot of the world's simulation state into <paramref name="buffer"/>.
    /// </summary>
    /// <param name="buffer">Destination buffer. If it is too small to store the snapshot, this method will expand it automatically.</param>
    /// <returns>The number of bytes used in the buffer for the snapshot.</returns>
    public unsafe int SaveSnapshot(ref byte[] buffer)
    {
        int size;
        
        fixed (byte* bufferPointer = buffer)
            size = b2World_GetSnapshot(id, bufferPointer, buffer.Length);
            
        if (size > buffer.Length)
        {
            buffer = new byte[size * 2];
            
            fixed (byte* bufferPointer = buffer)
                size = b2World_GetSnapshot(id, bufferPointer, buffer.Length);
        }
        
        return size;
    }

    /// <summary>
    /// Restore a world's simulation state from a snapshot image. The b2WorldId and ids held from this same world stay valid for objects that existed at the snapshot instant. Callbacks and threading configuration are preserved. User data on shapes, bodies, and joints is nulled.
    /// </summary>
    /// <param name="image">A snapshot image produced by <see cref="SaveSnapshot"/></param>
    /// <returns>true on success. On a rejected image (bad magic, version, or layout) the world is left unchanged. A corrupt payload detected after the rebuild begins returns false and leaves the world unusable, so the caller must destroy it.</returns>
    public unsafe bool RestoreSnapshot(ReadOnlySpan<byte> image)
    {
        fixed (byte* imagePointer = image)
            return b2World_RestoreFromSnapshot(id, imagePointer, image.Length) != 0;
    }
}
