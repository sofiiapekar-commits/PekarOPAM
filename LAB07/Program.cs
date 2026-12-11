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
                Console.WriteLine("=== Бібліотека комп’ютерних ігор ===");
                Console.WriteLine("1. Довідка");
                Console.WriteLine("2. Таблиця вартості ігрового часу");
                Console.WriteLine("3. Звіт за жанрами та днями");
                Console.WriteLine("0. Вихід");
                Console.Write("Вибір: ");
                string choice = Console.ReadLine() ?? "";
                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowCostTable(); Pause(); break;
                    case "3": Console.WriteLine("Ще не готово."); Pause(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Невідомий пункт."); Pause(); break;
                }
            }
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема: Бібліотека комп’ютерних ігор. Варіант 17.");
            Console.WriteLine("Сутність: гра.");
            Console.WriteLine("Поля: код int, назва string, студія string, жанр int,");
            Console.WriteLine("рік виходу int, ціна double, години double, оцінка int.");
            Console.WriteLine("Підсумки: витрати та години за жанрами.");
        }

        static void ShowCostTable()
        {
            Console.WriteLine($"{"Годин",10}{"Вартість",14}");
            for (double h = 1; h <= 8.001; h += 0.5)
                Console.WriteLine($"{h,10:F1}{h * 12.5,14:F2}");
        }

        static void Pause()
        {
            Console.WriteLine("Натисніть Enter...");
            Console.ReadLine();
            Console.Clear();
        }
    }
}
