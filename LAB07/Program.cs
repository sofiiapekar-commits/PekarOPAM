using System;
using System.Text;
using System.Globalization;
using System.IO;

namespace GameLibrary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? "";
                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowCostTable(); Pause(); break;
                    case "3": ShowWeekTable(); Pause(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Невідомий пункт."); Pause(); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Бібліотека комп’ютерних ігор ===");
            Console.WriteLine("1. Довідка");
            Console.WriteLine("2. Таблиця вартості ігрового часу");
            Console.WriteLine("3. Звіт за жанрами та днями");
            Console.WriteLine("0. Вихід");
            Console.Write("Вибір: ");
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема: Бібліотека комп’ютерних ігор. Варіант 17.");
            Console.WriteLine("Сутність: гра.");
            Console.WriteLine("Поля: код int, назва string, студія string, жанр int,");
            Console.WriteLine("рік виходу int, ціна double, години double, оцінка int.");
            Console.WriteLine("Підсумки: витрати та години за жанрами.");
        }

        static double CalculateCost(double hours, double rate)
        {
            return hours * rate;
        }
        static void ShowCostTable()
        {
            double start = ReadDouble("Початок (год): ", 0.5, 20);
            double finish = ReadDouble("Кінець (год): ", start, 30);
            double step = ReadDouble("Крок (год): ", 0.1, 10);
            PrintCostTable(start, finish, step);
        }
        static void PrintCostTable(double start, double finish, double step)
        {
            Console.WriteLine($"{"Годин",10}{"Вартість",14}");
            for (double h = start; h <= finish + 0.00001; h += step)
                Console.WriteLine($"{h,10:F1}{CalculateCost(h, 12.5),14:F2}");
        }

        static void ShowWeekTable()
        {
            Console.Write("Кількість жанрів (1-8): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows < 1 || rows > 8) { Console.WriteLine("Неправильна кількість."); return; }
            Console.Write("Кількість днів (1-7): ");
            if (!int.TryParse(Console.ReadLine(), out int columns) || columns < 1 || columns > 7) { Console.WriteLine("Неправильна кількість."); return; }
            int[] totals = new int[columns];
            int all = 0;
            Console.Write($"{"Жанр",12}");
            for (int day = 0; day < columns; day++) Console.Write($"{day + 1,7}");
            Console.WriteLine($"{"Разом",9}");
            for (int i = 0; i < rows; i++)
            {
                int rowSum = 0;
                Console.Write($"{i + 1,12}");
                for (int j = 0; j < columns; j++)
                {
                    int value = (i + 2) * (j + 1);
                    Console.Write($"{value,7}");
                    rowSum += value;
                    totals[j] += value;
                }
                all += rowSum;
                Console.WriteLine($"{rowSum,9}");
            }
            Console.Write($"{"Разом",12}");
            for (int i = 0; i < columns; i++) Console.Write($"{totals[i],7}");
            Console.WriteLine($"{all,9}");
        }

        static void Pause()
        {
            Console.WriteLine("Натисніть Enter...");
            Console.ReadLine();
            Console.Clear();
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max) return value;
                Console.WriteLine($"Введіть число від {min} до {max}.");
            }
        }
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Replace(',', '.');
                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                    && value >= min && value <= max) return value;
                Console.WriteLine($"Введіть число від {min} до {max}.");
            }
        }
    }
}
