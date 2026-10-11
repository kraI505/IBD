namespace Task1_3
{

    {
        internal static class Program
        {
            /// <summary>
            /// Точка входа в программу.
            /// </summary>
            /// <param name="args">Аргументы командной строки.</param>
            static void Main(string[] args)
            {
                double r1 = GetNumber("Введите сопротивление первого резистора R1: ");
                double r2 = GetNumber("Введите сопротивление второго резистора R2: ");
                double r3 = GetNumber("Введите сопротивление третьего резистора R3: ");

                double result = GetResult(r1, r2, r3);

                Console.WriteLine();
                Console.WriteLine($"Общее сопротивление: {result:F2} Ом");
            }

            /// <summary>
            /// Получает число от пользователя.
            /// Проверяет, что введённое значение является положительным числом.
            /// </summary>
            /// <param name="message">Сообщение для пользователя.</param>
            /// <returns>Введённое положительное число.</returns>
            static double GetNumber(string message)
            {
                double number;

                while (true)
                {
                    Console.Write(message);

                    if (double.TryParse(Console.ReadLine(), out number) && number > 0)
                    {
                        return number;
                    }

                    Console.WriteLine("Введите положительное число.");
                }
            }

            /// <summary>
            /// Вычисляет общее сопротивление трёх параллельно соединённых резисторов.
            /// </summary>
            /// <param name="r1">Сопротивление первого резистора.</param>
            /// <param name="r2">Сопротивление второго резистора.</param>
            /// <param name="r3">Сопротивление третьего резистора.</param>
            /// <returns>Общее сопротивление соединения в Омах.</returns>
            static double GetResult(double r1, double r2, double r3)
            {
                return 1.0 / (1.0 / r1 + 1.0 / r2 + 1.0 / r3);
            }
        }
    }
