using System;
using System.Globalization;
using System.Text;

namespace Box2D;

public abstract partial class DebugDraw
{
    // The old arrows use impulses directly. Native force drawing uses different
    // factors for normal and friction forces, so one forceScale cannot preserve both.
    internal void DrawLegacyImpulses(World world)
    {
        ref var draw = ref Internal;
        bool normal = draw.DrawContactImpulses != 0 && draw.DrawContactNormals == 0;
        bool friction = draw.DrawFrictionImpulses != 0;
        if (draw.DrawContacts == 0 || (!normal && !friction)) return;
        bool bounded = draw.UseDrawingBounds != 0;
        foreach (Body body in world.Bodies)
        {
            if (body.Type != BodyType.Dynamic || (!bounded && !body.Awake)) continue;
            foreach (ContactData contact in body.Contacts)
            {
                Body a = contact.ShapeA.Body;
                // Each contact is visited through one dynamic body only.
                bool aOwnsContact = a.Type == BodyType.Dynamic && (bounded || a.Awake);
                if (body != (aOwnsContact ? a : contact.ShapeB.Body)) continue;
                if (bounded && !contact.ShapeA.Bounds.Overlaps(draw.DrawingBounds) && !contact.ShapeB.Bounds.Overlaps(draw.DrawingBounds)) continue;
                foreach (ManifoldPoint point in contact.Manifold.Points)
                {
                    Pos2 position = point.GetWorldPoint(a);
                    if (normal)
                    {
                        float impulse = bounded ? point.NormalImpulse : point.TotalNormalImpulse;
                        draw.DrawSegment?.Invoke(position, position + impulse * contact.Manifold.Normal, HexColor.Magenta, draw.context);
                        DrawLegacyImpulseText(position, (1000 * impulse).ToString(bounded ? "F1" : "F2", CultureInfo.InvariantCulture));
                    }
                    if (friction)
                    {
                        Vec2 tangent = new(contact.Manifold.Normal.Y, -contact.Manifold.Normal.X);
                        draw.DrawSegment?.Invoke(position, position + point.TangentImpulse * tangent, HexColor.Yellow, draw.context);
                        float label = bounded ? 1000 * point.TangentImpulse : point.TangentImpulse;
                        DrawLegacyImpulseText(position, label.ToString(bounded ? "F1" : "F2", CultureInfo.InvariantCulture));
                    }
                }
            }
        }
    }

    private void DrawLegacyImpulseText(Pos2 position, string text)
    {
        if (@internal.DrawString == null) return;
        Span<byte> utf8 = stackalloc byte[64];
        int count = Encoding.UTF8.GetBytes(text.AsSpan(), utf8);
        utf8[count] = 0;
        fixed (byte* pointer = utf8) @internal.DrawString(position, (nint)pointer, HexColor.White, @internal.context);
    }
}
