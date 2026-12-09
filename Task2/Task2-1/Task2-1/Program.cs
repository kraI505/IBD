namespace Task2_1
{
    /// <summary>
    /// Перечисление вариантов вычислений.
    /// </summary>
    enum CalculationType
    {
        Cube = 1,
        Parallelepiped = 2
    }

    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу. 
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            Console.WriteLine("Выберите, для какой фигуры выполнить вычисления:");
            Console.WriteLine("1 — куб");
            Console.WriteLine("2 — прямоугольный параллелепипед");

            CalculationType choice = ReadCalculationType();

            switch (choice)
            {
                case CalculationType.Cube:
                    double a = ReadPositiveNumber("Введите длину ребра куба a: ");

                    double faceArea = a * a;
                    double totalArea = 6 * a * a;
                    double cubeVolume = a * a * a;

                    if (AreFinite(faceArea, totalArea, cubeVolume))
                    {
                        Console.WriteLine("\nРезультаты для куба:");
                        Console.WriteLine($"Площадь одной грани: {faceArea:F3}");
                        Console.WriteLine($"Площадь полной поверхности: {totalArea:F3}");
                        Console.WriteLine($"Объём: {cubeVolume:F3}");
                    }
                    else
                    {
                        Console.WriteLine("Слишком большое значение ребра.");
                    }
                    break;

                case CalculationType.Parallelepiped:
                    double x = ReadPositiveNumber("Введите длину первого ребра a: ");
                    double y = ReadPositiveNumber("Введите длину второго ребра b: ");
                    double z = ReadPositiveNumber("Введите длину третьего ребра c: ");

                    double parallelepipedArea = GetSurfaceArea(x, y, z);
                    double parallelepipedVolume = GetVolume(x, y, z);

                    if (AreFinite(parallelepipedArea, parallelepipedVolume))
                    {
                        Console.WriteLine("\nРезультаты для прямоугольного параллелепипеда:");
                        Console.WriteLine($"Площадь полной поверхности: {parallelepipedArea:F3}");
                        Console.WriteLine($"Объём: {parallelepipedVolume:F3}");
                    }
                    else
                    {
                        Console.WriteLine("Слишком большие значения рёбер.");
                    }
                    break;
            }
        }

        /// <summary>
        /// Считывает и проверяет выбор пользователя.
        /// Принимаются только значения 1 и 2, соответствующие элементам перечисления.
        /// </summary>
        /// <returns>Выбранный тип геометрической фигуры.</returns>
        static CalculationType ReadCalculationType()
        {
            while (true)
            {
                Console.Write("Ваш выбор (1 или 2): ");
                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out int value) &&
                    Enum.IsDefined(typeof(CalculationType), value))
                {
                    return (CalculationType)value;
                }

                Console.WriteLine("Необходимо ввести целое число 1 или 2. Повторите ввод.");
            }
        }

        /// <summary>
        /// Считывает число и проверяет, что оно корректно, конечно и больше нуля.
        /// При ошибке запрашивает значение повторно.
        /// </summary>
        /// <param name="message">Приглашение для ввода значения.</param>
        /// <returns>Проверенное положительное число.</returns>
        static double ReadPositiveNumber(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (double.TryParse(input, out double value) &&
                    double.IsFinite(value) &&
                    value > 0)
                {
                    return value;
                }

                Console.WriteLine("Некорректног введено число");
            }
        }

        /// <summary>
        /// Вычисляет площадь полной поверхности прямоугольного параллелепипеда.
        /// </summary>
        /// <param name="a">Длина первого ребра.</param>
        /// <param name="b">Длина второго ребра.</param>
        /// <param name="c">Длина третьего ребра.</param>
        /// <returns>Площадь полной поверхности параллелепипеда.</returns>
        static double GetSurfaceArea(double a, double b, double c)
        {
            return 2 * (a * b + a * c + b * c);
        }

        /// <summary>
        /// Вычисляет объём прямоугольного параллелепипеда.
        /// </summary>
        /// <param name="a">Длина первого ребра.</param>
        /// <param name="b">Длина второго ребра.</param>
        /// <param name="c">Длина третьего ребра.</param>
        /// <returns>Объём параллелепипеда.</returns>
        static double GetVolume(double a, double b, double c)
        {
            return a * b * c;
        }

        /// <summary>
        /// Проверяет, что все вычисленные результаты являются конечными числами.
        /// Это позволяет обнаружить переполнение типа double.
        /// </summary>
        /// <param name="values">Массив вычисленных значений.</param>
        /// <returns>True, если все значения конечны; иначе False.</returns>
        static bool AreFinite(params double[] values)
        {
            foreach (double value in values)
            {
                if (!double.IsFinite(value))
                {
                    return false;
                }
            }

            return true;
        }
    }
