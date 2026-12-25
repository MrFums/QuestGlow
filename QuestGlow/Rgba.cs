using System;

namespace QuestGlow
{
    // A colour in plain C#. On SPT 5.0 every UnityEngine.Color call goes through the IL2CPP bridge,
    // which is slow when the beam blends colours for every point of every row each frame.
    internal readonly struct Rgba : IEquatable<Rgba>
    {
        public readonly float R, G, B, A;

        public static readonly Rgba White = new Rgba(1f, 1f, 1f, 1f);

        public Rgba(float r, float g, float b, float a)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }

        // like Color.Lerp: t is clamped to 0..1
        public static Rgba Lerp(Rgba from, Rgba to, float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            return new Rgba(
                from.R + (to.R - from.R) * t,
                from.G + (to.G - from.G) * t,
                from.B + (to.B - from.B) * t,
                from.A + (to.A - from.A) * t);
        }

        public bool Equals(Rgba other) => R == other.R && G == other.G && B == other.B && A == other.A;
        public override bool Equals(object obj) => obj is Rgba other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(R, G, B, A);
        public static bool operator ==(Rgba a, Rgba b) => a.Equals(b);
        public static bool operator !=(Rgba a, Rgba b) => !a.Equals(b);
    }
}
