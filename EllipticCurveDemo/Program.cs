namespace EllipticCurveDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            ArgumentNullException.ThrowIfNull(args);
            Console.WriteLine("=== Генерация точек эллиптической кривой Вейерштрасса над GF(p) ===\n");

            while (true)
            {
                try
                {
                    Console.Write("Введите простое число p: ");
                    if (!long.TryParse(Console.ReadLine(), out long p) || p <= 1)
                    {
                        Console.WriteLine("p должно быть простым числом > 1.\n");
                        continue;
                    }

                    Console.Write("Введите коэффициент a: ");
                    if (!long.TryParse(Console.ReadLine(), out long a))
                    {
                        Console.WriteLine("Некорректное значение a.\n");
                        continue;
                    }

                    Console.Write("Введите коэффициент b: ");
                    if (!long.TryParse(Console.ReadLine(), out long b))
                    {
                        Console.WriteLine("Некорректное значение b.\n");
                        continue;
                    }

                    var curve = new WeierstrassCurve(a, b, p);
                    var points = curve.GenerateAllPoints();

                    Console.WriteLine($"\n--- Кривая: y² = x³ + {a}·x + {b} (mod {p}) ---");
                    Console.WriteLine($"Всего точек (включая 𝒪): {points.Count}\n");

                    foreach (var pt in points.Take(50)) // ограничим вывод для больших p
                    {
                        Console.WriteLine(pt);
                    }

                    if (points.Count > 50)
                        Console.WriteLine($"... и ещё {points.Count - 50} точек.");

                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}\n");
                }

                Console.Write("Повторить? (y/n): ");
                if (Console.ReadLine()?.Trim().ToLower() != "y")
                    break;
            }

            Console.WriteLine("Выход.");
        }
    }
}