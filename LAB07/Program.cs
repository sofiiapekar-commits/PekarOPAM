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
                    case "1": ShowAbout(); break;
                    case "2": Console.WriteLine("Таблицю додамо наступним кроком."); break;
                    case "3": Console.WriteLine("Звіт додамо наступним кроком."); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Невідомий пункт меню."); break;
                }
                if (running) { Console.WriteLine("Натисніть Enter..."); Console.ReadLine(); Console.Clear(); }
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
    }
}
