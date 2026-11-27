using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Receive a native Box2D log message converted from UTF-8.
/// </summary>
/// <param name="message">Log message converted from the native UTF-8 string.</param>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void LogCallback([MarshalAs(UnmanagedType.LPUTF8Str)] string message);
