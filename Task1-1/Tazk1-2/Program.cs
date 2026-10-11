namespace Tazk1_2
{

    using System;

    namespace Task_1
    {
        internal static class Program
        {
            /// <summary>
            /// Точка входа в программу.
            /// </summary>
            /// <param name="args">Массив аргументов командной строки.</param>
            static void Main(string[] args)
            {
                double r = GetNumber("Введите радиус шара R = ");

                if (r <= 0)
                {
                    Console.WriteLine("Радиус должен быть больше нуля.");
                    return;
                }

                double v = GetVolume(r);
                double s = GetSurfaceArea(r);

                Console.WriteLine($"Радиус шара: {r}");
                Console.WriteLine($"Объём шара: {v:F2}");
                Console.WriteLine($"Площадь поверхности шара: {s:F2}");
            }

            /// <summary>
            /// Получает число, введённое пользователем с клавиатуры.
            /// </summary>
            /// <param name="message">Сообщение, отображаемое перед вводом числа.</param>
            /// <returns>Число, введённое пользователем.</returns>
            static double GetNumber(string message = "")
            {
                Console.Write(message);
                return double.Parse(Console.ReadLine());
            }

            /// <summary>
            /// Вычисляет объём шара по заданному радиусу.
            /// </summary>
            /// <param name="r">Радиус шара.</param>
            /// <returns>Объём шара, вычисленный по формуле V = 4/3 * PI * R^3.</returns>
            static double GetVolume(double r)
            {
                return (4.0 / 3.0) * Math.PI * Math.Pow(r, 3);
            }

            /// <summary>
            /// Вычисляет площадь поверхности шара по заданному радиусу.
            /// </summary>
            /// <param name="r">Радиус шара.</param>
            /// <returns>Площадь поверхности шара, вычисленная по формуле S = 4 * PI * R^2.</returns>
            static double GetSurfaceArea(double r)
            {
                return 4 * Math.PI * Math.Pow(r, 2);
            }
        }
    }
