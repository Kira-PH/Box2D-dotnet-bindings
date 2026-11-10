#if NET5_0_OR_GREATER
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Resolves ABI-compatible native calls without data conversion.
/// </summary>
internal static class NativeInterop
{
    // Cached function pointers require the library to remain loaded for the
    // process lifetime. Use assembly-aware loading to find NuGet runtime assets.
    private static readonly nint library = NativeLibrary.Load(Core.libraryName, typeof(Core).Assembly, null);

    // Callers cache each export separately so an unavailable, unused function
    // cannot prevent unrelated functions from working with older native builds.
    internal static nint GetExport(string name) => NativeLibrary.GetExport(library, name);
}
#endif
