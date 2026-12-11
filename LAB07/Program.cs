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
            double[] values = new double[100];
            int count = 0;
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
                    case "4": if (count < values.Length) { double value = ReadDouble("Ціна гри: ", 0, 100000); AddValue(values, ref count, value); Console.WriteLine("Додано. Кількість: " + count); } else Console.WriteLine("Масив заповнений."); Pause(); break;
                    case "5": PrintValues(values, count); Pause(); break;
                    case "6": FindMax(values, count, out double max, out int index); if (index < 0) Console.WriteLine("Немає значень."); else Console.WriteLine($"Максимум {max:F2} грн, номер {index + 1}"); Pause(); break;
                    case "8": CompareParameters(); Pause(); break;
                    case "7": int number = ReadInt("Номер для видалення: ", 1, 100); RemoveAt(values, ref count, number - 1); Pause(); break;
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
            Console.WriteLine("4. Додати ціну гри");
            Console.WriteLine("5. Показати ціни");
            Console.WriteLine("6. Максимальна ціна");
            Console.WriteLine("8. Дослід із параметрами");
            Console.WriteLine("7. Видалити ціну");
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
            int rows = ReadInt("Кількість жанрів (1-8): ", 1, 8);
            int columns = ReadInt("Кількість днів (1-7): ", 1, 7);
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

        static void AddValue(double[] values, ref int count, double value)
        {
            if (count >= values.Length) { Console.WriteLine("Масив заповнено."); return; }
            values[count] = value;
            count++;
        }
        static void PrintValues(double[] values, int count)
        {
            if (count == 0) { Console.WriteLine("Значень немає."); return; }
            for (int i = 0; i < count; i++) Console.WriteLine($"{i + 1,4} {values[i],10:F2}");
        }

        static void FindMax(double[] values, int count, out double max, out int index)
        {
            max = 0;
            index = -1;
            if (count == 0) return;
            max = values[0];
            index = 0;
            for (int i = 1; i < count; i++)
                if (values[i] > max) { max = values[i]; index = i; }
        }
        static void ChangeNumber(int n) { n = 999; }
        static void ChangeFirst(double[] values) { values[0] += 100; }
        static void CompareParameters()
        {
            int number = 5;
            double[] values = { 10, 20 };
            Console.WriteLine("Число до: " + number);
            ChangeNumber(number);
            Console.WriteLine("Число після: " + number);
            Console.WriteLine("Масив до: " + values[0]);
            ChangeFirst(values);
            Console.WriteLine("Масив після: " + values[0]);
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count) { Console.WriteLine("Такого номера немає."); return; }
            for (int i = index; i < count - 1; i++) values[i] = values[i + 1];
            count--;
            Console.WriteLine("Значення видалено.");
        }
    }
}
