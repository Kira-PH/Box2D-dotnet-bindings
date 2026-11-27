using System;
using System.Text;

namespace Box2D;

internal static class NativeName
{
    // B2_NAME_LENGTH in Box2D 3.2.0; the terminator occupies one additional byte.
    internal const int MaxLength = 10;

    internal static byte[]? Encode(string? value)
    {
        if (value == null)
            return null;

        int length = Math.Min(value.Length, MaxLength);
        byte[] bytes = new byte[length + 1];
        Encoding.ASCII.GetBytes(value.AsSpan(0, length), bytes.AsSpan(0, length));
        return bytes;
    }

    internal static unsafe string? Decode(nint value)
    {
        if (value == 0)
            return null;

        byte* bytes = (byte*)value;
        int length = 0;
        while (length < MaxLength && bytes[length] != 0)
            ++length;

        return Encoding.ASCII.GetString(new ReadOnlySpan<byte>(bytes, length));
    }
}
