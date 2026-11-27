using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Legacy friction mixing callback using signed 32-bit material identifiers.
/// </summary>
/// <remarks>
/// <para>The 3.2 adapter truncates each 64-bit native identifier to its low signed 32 bits. Prefer the corresponding mixing callback type to preserve all identifier bits. This callback must be thread-safe and must not modify the world or application state.</para>
/// </remarks>
/// <param name="frictionA">Non-dimensional friction coefficient of shape A.</param>
/// <param name="userMaterialIdA">Low signed 32 bits of shape A's material identifier.</param>
/// <param name="frictionB">Non-dimensional friction coefficient of shape B.</param>
/// <param name="userMaterialIdB">Low signed 32 bits of shape B's material identifier.</param>
/// <returns>The mixed, non-dimensional friction coefficient.</returns>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate float FrictionCallback(float frictionA, int userMaterialIdA, float frictionB, int userMaterialIdB);