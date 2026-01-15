namespace EllipticCurveDemo
{
    /// <summary>
    /// Эллиптическая кривая в форме Вейерштрасса: y² = x³ + a·x + b (mod p)
    /// </summary>
    public class WeierstrassCurve
    {
        public long A { get; }
        public long B { get; }
        public long Modulus { get; }

        /// <summary>
        /// Создаёт кривую над GF(p).
        /// </summary>
        /// <param name="a">Коэффициент a.</param>
        /// <param name="b">Коэффициент b.</param>
        /// <param name="modulus">Простое число p.</param>
        /// <exception cref="ArgumentException">Если p не простое или кривая сингулярна.</exception>
        public WeierstrassCurve(long a, long b, long modulus)
        {
            if (modulus <= 1 || !IsPrime(modulus))
                throw new ArgumentException("Модуль должен быть простым числом > 1.", nameof(modulus));

            // Нормализуем a и b
            a = ((a % modulus) + modulus) % modulus;
            b = ((b % modulus) + modulus) % modulus;

            // Проверка несингулярности: 4a³ + 27b² ≠ 0 (mod p)
            long fourA3 = (4 * ModPow(a, 3, modulus)) % modulus;
            long twentySevenB2 = (27 * ModPow(b, 2, modulus)) % modulus;
            if ((fourA3 + twentySevenB2) % modulus == 0)
                throw new ArgumentException("Кривая сингулярна: 4a³ + 27b² ≡ 0 (mod p).");

            A = a;
            B = b;
            Modulus = modulus;
        }

        /// <summary>
        /// Генерирует все точки кривой, включая точку на бесконечности.
        /// </summary>
        public List<EllipticCurvePoint> GenerateAllPoints()
        {
            var points = new List<EllipticCurvePoint> { EllipticCurvePoint.Infinity(Modulus) };

            for (long x = 0; x < Modulus; x++)
            {
                // Вычисляем правую часть: x³ + a·x + b (mod p)
                long rhs = (ModPow(x, 3, Modulus) + A * x % Modulus + B) % Modulus;
                rhs = (rhs + Modulus) % Modulus;

                // Находим все y такие, что y² ≡ rhs (mod p)
                var yValues = FindSquareRoots(rhs, Modulus);
                foreach (long y in yValues)
                {
                    points.Add(new EllipticCurvePoint(x, y, Modulus));
                }
            }

            return [.. points.OrderBy(p => p.IsInfinity ? 1 : 0)
                         .ThenBy(p => p.X)
                         .ThenBy(p => p.Y)];
        }

        /// <summary>
        /// Находит все квадратные корни из n по модулю p (простое).
        /// Возвращает 0, 1 или 2 значения.
        /// </summary>
        private static List<long> FindSquareRoots(long n, long p)
        {
            if (n == 0) return [0];
            if (!IsQuadraticResidue(n, p)) return [];

            // Для малых p — перебор
            if (p < 1000)
            {
                var roots = new List<long>();
                for (long y = 0; y < p; y++)
                {
                    if ((y * y) % p == n)
                        roots.Add(y);
                }
                return roots;
            }

            // Для больших p можно реализовать Tonelli-Shanks, но для учебного проекта перебор достаточен
            throw new NotImplementedException("Поддержка больших простых чисел требует Tonelli-Shanks.");
        }

        /// <summary>
        /// Проверяет, является ли n квадратичным вычетом по модулю p (простое).
        /// Использует критерий Эйлера: n^((p-1)/2) ≡ 1 (mod p)?
        /// </summary>
        private static bool IsQuadraticResidue(long n, long p)
        {
            if (n % p == 0) return true;
            return ModPow(n, (p - 1) / 2, p) == 1;
        }

        /// <summary>
        /// Быстрое возведение в степень по модулю.
        /// </summary>
        private static long ModPow(long baseValue, long exponent, long modulus)
        {
            if (modulus == 1) return 0;
            long result = 1;
            baseValue %= modulus;
            while (exponent > 0)
            {
                if ((exponent & 1) == 1)
                    result = (result * baseValue) % modulus;
                exponent >>= 1;
                baseValue = (baseValue * baseValue) % modulus;
            }
            return result;
        }

        /// <summary>
        /// Простая проверка на простоту (для небольших чисел).
        /// </summary>
        private static bool IsPrime(long n)
        {
            if (n < 2) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;
            for (long i = 3; i * i <= n; i += 2)
                if (n % i == 0) return false;
            return true;
        }
    }
}