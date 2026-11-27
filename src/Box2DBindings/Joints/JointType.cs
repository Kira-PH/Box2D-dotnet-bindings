using System;

namespace Box2D;

/// <summary>
/// Managed joint kinds.
/// </summary>
/// <remarks>
/// <para>Existing numeric values are retained independently of native enum order.</para>
/// </remarks>
public enum JointType
{
    /// <summary><see cref="Distance"/> constraint.</summary>
    Distance = 0,
    /// <summary>Collision filtering joint.</summary>
    Filter = 1,
    /// <summary>Velocity and spring motor.</summary>
    Motor = 2,
    /// <summary>Removed mouse joint.</summary>
    [Obsolete("Mouse joints were removed. Use a Motor joint with linear spring settings.", true)]
    Mouse = 3,
    /// <summary>Translation along an axis.</summary>
    Prismatic = 4,
    /// <summary><see cref="Rotation"/> about an anchor.</summary>
    Revolute = 5,
    /// <summary>Fixed relative pose.</summary>
    Weld = 6,
    /// <summary>Wheel suspension.</summary>
    Wheel = 7,
    /// <summary>Linear velocity control.</summary>
    Mover = 8,
    /// <summary>Directional spring.</summary>
    Pogo = 9
}
