namespace EllipticCurveDemo
{
    /// <summary>
    /// Представляет точку на эллиптической кривой над GF(p).
    /// </summary>
    public readonly struct EllipticCurvePoint : IEquatable<EllipticCurvePoint>
    {
        /// <summary>
        /// Координата X. null означает точку на бесконечности.
        /// </summary>
        public long? X { get; }

        /// <summary>
        /// Координата Y. null означает точку на бесконечности.
        /// </summary>
        public long? Y { get; }

        /// <summary>
        /// Модуль (простое число p).
        /// </summary>
        public long Modulus { get; }

        /// <summary>
        /// Создаёт точку на бесконечности.
        /// </summary>
        public static EllipticCurvePoint Infinity(long modulus) =>
            new(null, null, modulus);

        /// <summary>
        /// Создаёт аффинную точку (x, y).
        /// </summary>
        public EllipticCurvePoint(long x, long y, long modulus)
            : this((long?)x, (long?)y, modulus) { }

        private EllipticCurvePoint(long? x, long? y, long modulus)
        {
            if (modulus <= 1)
                throw new ArgumentException("Модуль должен быть > 1.", nameof(modulus));
            if (x == null && y == null)
            {
                X = null;
                Y = null;
            }
            else if (x == null || y == null)
            {
                throw new ArgumentException("X и Y должны быть либо оба заданы, либо оба null.");
            }
            else
            {
                X = ((x.Value % modulus) + modulus) % modulus;
                Y = ((y.Value % modulus) + modulus) % modulus;
            }
            Modulus = modulus;
        }

        public bool IsInfinity => X == null;

        public override string ToString() =>
            IsInfinity ? "𝒪" : $"({X}, {Y})";

        public bool Equals(EllipticCurvePoint other) =>
            Modulus == other.Modulus &&
            ((IsInfinity && other.IsInfinity) ||
             (!IsInfinity && !other.IsInfinity && X == other.X && Y == other.Y));

        public override bool Equals(object? obj) => obj is EllipticCurvePoint other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(X, Y, Modulus);
        public static bool operator ==(EllipticCurvePoint left, EllipticCurvePoint right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(EllipticCurvePoint left, EllipticCurvePoint right)
        {
            return !(left == right);
        }
    }
}