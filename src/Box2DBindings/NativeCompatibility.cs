using System;
using System.Runtime.InteropServices;

namespace Box2D;

internal static class NativeCompatibility
{
    private static readonly Lazy<bool> supported = new(() =>
    {
        ValidateVersion(b2GetVersion());
        ValidatePrecision(b2IsDoublePrecision() != 0);
        return true;
    });

    [DllImport(libraryName, EntryPoint = "b2GetVersion", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    private static extern Box2DVersion b2GetVersion();
    [DllImport(libraryName, EntryPoint = "b2IsDoublePrecision", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    private static extern byte b2IsDoublePrecision();

    internal static void Ensure() { _ = supported.Value; }

    internal static void ValidateVersion(Box2DVersion version)
    {
        if (version.Major != 3 || version.Minor != 2)
            throw new NotSupportedException($"These bindings require Box2D 3.2; the loaded library is {version.Major}.{version.Minor}.{version.Revision}.");
    }

    internal static void ValidatePrecision(bool doublePrecision)
    {
        if (doublePrecision)
            throw new NotSupportedException("These bindings require a single-precision Box2D build. Rebuild native Box2D with BOX2D_DOUBLE_PRECISION=OFF.");
    }
}
