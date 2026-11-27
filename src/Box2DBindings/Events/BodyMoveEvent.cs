using JetBrains.Annotations;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// <see cref="Box2D.Body"/> move events triggered when a body moves.
/// Triggered when a body moves due to simulation. Not reported for bodies moved by the user.
/// This also has a flag to indicate that the body went to sleep so the application can also
/// sleep that actor/entity/object associated with the body.
/// On the other hand if the flag does not indicate the body went to sleep then the application
/// can treat the actor/entity/object associated with the body as awake.
/// This is an efficient way for an application to update game object transforms rather than
/// calling properties such as <see cref="Body.Transform"/> because this data is delivered as a contiguous array
/// and it is only populated with bodies that have moved.
/// <i>Note: If sleeping is disabled all dynamic and kinematic bodies will trigger move events.</i>
/// </summary>
[PublicAPI]
[StructLayout(LayoutKind.Sequential)]
public readonly struct BodyMoveEvent
{
    private readonly nint userData;
    /// <summary>
    /// The transform of the body
    /// </summary>
    public readonly Transform Transform;
    
    /// <summary>
    /// The body that moved
    /// </summary>
    public readonly Body Body;
    

    
    /// <summary>
    /// Application-defined managed data associated with this body.
    /// </summary>
    /// <remarks>
    /// <para>The binding stores a managed handle in native user data. Assign null to clear it. Do not replace that native pointer outside the binding or treat it as an ordinary unmanaged context.</para>
    /// </remarks>
    public object? UserData => GetObjectAtPointer(userData);

    /// <summary>
    /// The body went to sleep
    /// </summary>
    private readonly byte fellAsleep;
    
    /// <summary>
    /// The body went to sleep
    /// </summary>
    public bool FellAsleep => fellAsleep != 0;
}