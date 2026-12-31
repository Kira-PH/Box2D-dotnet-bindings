using System.Runtime.InteropServices;

namespace Box2D;

partial class World
{
    // For reference: https://github.com/erincatto/box2d/blob/3fb7f9d72d4c0ac653cce9f184add2610074ebe3/include/box2d/box2d.h#L344
    
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_GetSnapshot", ExactSpelling = true)]
    private static extern int b2World_GetSnapshot(WorldId worldId, byte* image, int capacity);

    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2World_RestoreFromSnapshot", ExactSpelling = true)]
    private static extern byte b2World_RestoreFromSnapshot(WorldId worldId, byte* image, int size);
}
