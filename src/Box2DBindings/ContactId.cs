using System;
using System.Runtime.InteropServices;

namespace Box2D;

/// <summary>
/// Opaque identifier used to track a native contact across steps.
/// </summary>
/// <remarks>
/// <para>A contact can be destroyed automatically when the world is stepped or modified. Always validate a retained identifier before reading current data. Validity does not imply that the shapes are currently touching.</para>
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly struct ContactId
{
    private readonly int index1;
    private readonly ushort world0;
    private readonly short padding;
    private readonly uint generation;
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Contact_IsValid", ExactSpelling = true)]
    private static extern byte b2Contact_IsValid(ContactId id);
    [DllImport(libraryName, CallingConvention = CallingConvention.Cdecl, EntryPoint = "b2Contact_GetData", ExactSpelling = true)]
    private static extern ContactData b2Contact_GetData(ContactId id);
    /// <summary>
    /// Whether this contact identifier still refers to a live native contact.
    /// </summary>
    /// <remarks>
    /// <para>Contacts may be destroyed automatically when the world is modified or stepped. Validate retained identifiers before querying them. A valid contact need not currently be touching.</para>
    /// </remarks>
    public bool Valid => b2Contact_IsValid(this) != 0;
    /// <summary>
    /// Read the current shapes and manifold for this contact.
    /// </summary>
    /// <remarks>
    /// <para>The manifold can contain zero points if the contact is not touching. This is current contact data, not the initial pre-solver snapshot formerly stored in begin-touch events. The returned value is a copy; retained shape and contact identifiers can subsequently become invalid.</para>
    /// </remarks>
    /// <returns>Current contact data, including shape A, shape B, and their manifold.</returns>
    /// <exception cref="InvalidOperationException">The contact identifier is no longer valid.</exception>
    public ContactData GetData() => Valid ? b2Contact_GetData(this) : throw new InvalidOperationException("Contact is not valid.");
}
