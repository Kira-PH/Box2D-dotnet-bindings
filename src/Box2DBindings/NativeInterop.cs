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
    private static readonly nint library = Load();

    private static unsafe nint Load()
    {
        nint handle = NativeLibrary.Load(libraryName, typeof(Core).Assembly, null);
        try
        {
            var version = ((delegate* unmanaged[Cdecl]<Box2DVersion>)NativeLibrary.GetExport(handle, "b2GetVersion"))();
            NativeCompatibility.ValidateVersion(version);
            byte doublePrecision = ((delegate* unmanaged[Cdecl]<byte>)NativeLibrary.GetExport(handle, "b2IsDoublePrecision"))();
            NativeCompatibility.ValidatePrecision(doublePrecision != 0);
            return handle;
        }
        catch
        {
            NativeLibrary.Free(handle);
            throw;
        }
    }

    // Callers cache each export separately so an unavailable, unused function
    // does not require resolving every function when one function is used.
    internal static nint GetExport(string name) => NativeLibrary.GetExport(library, name);
}
#endif
