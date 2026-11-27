using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>Locks individual degrees of freedom for a body.</summary>
[StructLayout(LayoutKind.Sequential)]
public struct MotionLocks
{
    private byte linearX, linearY, angularZ;
    /// <summary>
    /// Prevent translation along the x-axis
    /// </summary>
    public bool LinearX { get => linearX != 0; set => linearX = value ? (byte)1 : (byte)0; }
    /// <summary>
    /// Prevent translation along the y-axis
    /// </summary>
    public bool LinearY { get => linearY != 0; set => linearY = value ? (byte)1 : (byte)0; }
    /// <summary>
    /// Prevent rotation around the z-axis
    /// </summary>
    public bool AngularZ { get => angularZ != 0; set => angularZ = value ? (byte)1 : (byte)0; }
}
