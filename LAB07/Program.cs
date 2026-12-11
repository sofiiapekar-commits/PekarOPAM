using System;
using System.IO;
using System.Text;
using System.Globalization;

namespace GameLibrary
{
    internal class Program
    {
        const int Capacity = 100;
        const int GenreCapacity = 20;
        const int UserCapacity = 20;
        static int[] ids = new int[Capacity];
        static string[] titles = new string[Capacity];
        static string[] studios = new string[Capacity];
        static int[] genreIds = new int[Capacity];
        static int[] years = new int[Capacity];
        static double[] prices = new double[Capacity];
        static double[] hours = new double[Capacity];
        static int[] ratings = new int[Capacity];
        static int count = 0;
        static int nextId = 1;
        static double[] oldPrices = new double[Capacity];
        static int oldCount = 0;
        static bool dirty = false;

        static int[] genreCodes = new int[GenreCapacity];
        static string[] genreNames = new string[GenreCapacity];
        static bool[] genreActive = new bool[GenreCapacity];
        static int genreCount = 0;
        static int nextGenreId = 1;

        static int[] userIds = new int[UserCapacity];
        static string[] logins = new string[UserCapacity];
        static int[] passHashes = new int[UserCapacity];
        static string[] fullNames = new string[UserCapacity];
        static int[] userRoles = new int[UserCapacity];
        static bool[] userActive = new bool[UserCapacity];
        static int userCount = 0;
        static int nextUserId = 1;
        static int currentUser = -1;

        const string Separator = ";";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.WriteLine("Каталог файлів: " + AppContext.BaseDirectory);
            LoadAll(true);
            if (genreCount == 0) SeedGenres();
            if (userCount == 0) CreateFirstAdmin();
            currentUser = Authenticate();
            if (currentUser == -1) return;
            CheckLimits();
            bool running = true;
            while (running)
            {
                Console.WriteLine("=== Бібліотека комп’ютерних ігор ===");
                Console.WriteLine("Користувач: " + logins[currentUser] + (IsAdmin() ? " (адміністратор)" : " (користувач)"));
                Console.WriteLine("1. Показати всі ігри");
                if (IsAdmin()) Console.WriteLine("2. Додати гру");
                Console.WriteLine("3. Знайти гру");
                if (IsAdmin()) Console.WriteLine("4. Змінити гру");
                if (IsAdmin()) Console.WriteLine("5. Видалити гру");
                Console.WriteLine("6. Підсумки");
                Console.WriteLine("10. Зведена таблиця за жанрами");
                if (IsAdmin()) Console.WriteLine("11. Довідник жанрів");
                if (IsAdmin()) Console.WriteLine("12. Додати приклади ігор");
                Console.WriteLine("13. Попередні лабораторні №7–9");
                Console.WriteLine("14. Коди символів і UTF-8");
                Console.WriteLine("15. Змінити пароль");
                if (IsAdmin()) Console.WriteLine("7. Зберегти дані");
                if (IsAdmin()) Console.WriteLine("8. Завантажити дані");
                Console.WriteLine("9. Обмін CSV");
                Console.WriteLine("16. Самоперевірка сховища");
                Console.WriteLine("17. План тестування");
                Console.WriteLine("0. Вихід");
                Console.Write("Вибір: ");
                string choice = Console.ReadLine() ?? "";
                switch (choice)
                {
                    case "1": ShowGames(); Pause(); break;
                    case "2": AddGame(); Pause(); break;
                    case "3": SearchGames(); Pause(); break;
                    case "4": EditGame(); Pause(); break;
                    case "5": DeleteGame(); Pause(); break;
                    case "6": ShowStatistics(); Pause(); break;
                    case "10": ShowPivotMenu(); Pause(); break;
                    case "11": GenreMenu(); Pause(); break;
                    case "12": SeedGames(); Pause(); break;
                    case "13": OldMenu(); Pause(); break;
                    case "14": ShowUnicode(); Pause(); break;
                    case "15": ChangePassword(); Pause(); break;
                    case "7": SaveAll(); Pause(); break;
                    case "8": LoadAll(); Pause(); break;
                    case "9": CsvMenu(); Pause(); break;
                    case "16": SelfCheck(); Pause(); break;
                    case "17": ShowTestPlan(); Pause(); break;
                    case "0": if (dirty && ReadYesNo("Є незбережені зміни. Зберегти? (так/ні): ")) SaveAllIfAvailable(); running = false; break;
                    default: Console.WriteLine("Такого пункту немає."); Pause(); break;
                }
            }
            Console.WriteLine("Роботу завершено.");
        }

        static void Pause()
        {
            Console.WriteLine("Натисніть Enter...");
            Console.ReadLine();
            Console.Clear();
        }
        static void SaveAllIfAvailable()
        {
            SaveAll();
        }
        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string answer = (Console.ReadLine() ?? "").Trim().ToLower();
                if (answer == "так") return true;
                if (answer == "ні") return false;
                Console.WriteLine("Введіть так або ні.");
            }
        }
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int number) && number >= min && number <= max) return number;
                Console.WriteLine($"Введіть ціле число від {min} до {max}.");
            }
        }
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Replace(',', '.');
                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double number)
                    && !double.IsNaN(number) && !double.IsInfinity(number) && number >= min && number <= max) return number;
                Console.WriteLine($"Введіть число від {min} до {max}.");
            }
        }
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = (Console.ReadLine() ?? "").Trim();
                value = Normalize(value);
                if (value.Length >= 2 && value.Length <= 70 && ValidName(value)) return value;
                Console.WriteLine("Назва повинна містити 2–70 символів. Використовуйте літери, пробіл, дефіс або апостроф.");
            }
        }
        static bool RequireAdmin()
        {
            if (IsAdmin()) return true;
            Console.WriteLine("Дію дозволено лише адміністратору.");
            return false;
        }
        static void MarkDirty()
        {
            dirty = true;
        }
        static int FindIndexById(int id)
        {
            for (int i = 0; i < count; i++) if (ids[i] == id) return i;
            return -1;
        }
        static void PrintHeader()
        {
            Console.WriteLine($"{"Код",4} {"Назва",-24} {"Студія",-18} {"Жанр",-16} {"Рік",5} {"Ціна",9} {"Години",9} {"Оцінка",7}");
            Console.WriteLine(new string('-', 104));
        }
        static void PrintRow(int i)
        {
            string genre = GenreName(genreIds[i]);
            Console.WriteLine($"{ids[i],4} {Fit(titles[i],24)} {Fit(studios[i],18)} {Fit(genre,16)} {years[i],5} {prices[i],9:F2} {hours[i],9:F1} {ratings[i],7}");
        }
        static void ShowGames()
        {
            if (count == 0) { Console.WriteLine("Записів поки немає."); return; }
            PrintHeader();
            for (int i = 0; i < count; i++) PrintRow(i);
            Console.WriteLine("Кількість ігор: " + count);
            Console.WriteLine("Витрачено грошей: " + TotalSpent(prices, count).ToString("F2"));
            Console.WriteLine("Награно годин: " + TotalHours(hours, count).ToString("F1"));
        }

        static void AddRaw(int code, string title, string studio, int genre, int year, double price, double played, int rating)
        {
            if (count >= Capacity) return;
            ids[count] = code;
            titles[count] = title;
            studios[count] = studio;
            genreIds[count] = genre;
            years[count] = year;
            prices[count] = price;
            hours[count] = played;
            ratings[count] = rating;
            count++;
            if (code >= nextId) nextId = code + 1;
            MarkDirty();
        }
        static void AddGame()
        {
            if (!RequireAdmin()) return;
            if (count >= Capacity) { Console.WriteLine("Сховище заповнене."); return; }
            if (ActiveGenreCount() == 0) { Console.WriteLine("Немає активних жанрів."); return; }
            string name = ReadText("Назва гри: ");
            string studio = ReadText("Студія: ");
            int genre = SelectGenre();
            int year = ReadInt("Рік виходу: ", 1970, DateTime.Today.Year);
            double price = ReadDouble("Ціна у гривнях: ", 0, 100000);
            double played = ReadDouble("Награно годин: ", 0, 100000);
            int rating = ReadInt("Оцінка (1–10): ", 1, 10);
            AddRaw(nextId, name, studio, genre, year, price, played, rating);
            Console.WriteLine("Додано гру №" + ids[count - 1]);
        }

        static double TotalSpent(double[] values, int length)
        {
            double total = 0;
            for (int i = 0; i < length; i++) total += values[i];
            return total;
        }
        static double TotalHours(double[] values, int length)
        {
            double total = 0;
            for (int i = 0; i < length; i++) total += values[i];
            return total;
        }
        static void SeedGames()
        {
            if (!RequireAdmin()) return;
            string[] demoTitles = { "Майнкрафт", "Дота", "Терарія", "Відьмак", "Портал", "Стелларіс", "Стардью Веллі" };
            string[] demoStudios = { "Моджанг", "Валв", "Релоджик", "Ред Проджект", "Валв", "Парадокс", "Консернд Ейп" };
            int[] demoGenres = { 1, 2, 1, 4, 3, 2, 5 };
            int[] demoYears = { 2011, 2013, 2011, 2015, 2007, 2016, 2016 };
            double[] demoPrices = { 750, 0, 300, 900, 200, 600, 390 };
            double[] demoHours = { 120, 410, 66, 95, 24, 56, 135 };
            int[] demoRatings = { 9, 8, 9, 10, 9, 8, 10 };
            int added = 0;
            for (int i = 0; i < demoTitles.Length && count < Capacity; i++)
            {
                AddRaw(nextId, demoTitles[i], demoStudios[i], demoGenres[i], demoYears[i],
                    demoPrices[i], demoHours[i], demoRatings[i]);
                added++;
            }
            Console.WriteLine("Додано демонстраційних ігор: " + added);
        }

        static void OldMenu()
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("1. Таблиця вартості ігрового часу");
                Console.WriteLine("2. Таблиця жанрів та днів");
                Console.WriteLine("3. Додати ціну до масиву");
                Console.WriteLine("4. Показати ціни");
                Console.WriteLine("5. Найбільша ціна");
                Console.WriteLine("6. Видалити ціну");
                Console.WriteLine("7. Порівняння параметрів");
                Console.WriteLine("0. Повернутися");
                string answer = Console.ReadLine() ?? "";
                switch (answer)
                {
                    case "1": ShowCostTable(); Pause(); break;
                    case "2": ShowWeekTable(); Pause(); break;
                    case "3": if (oldCount < oldPrices.Length) AddValue(oldPrices, ref oldCount, ReadDouble("Ціна: ", 0, 100000)); else Console.WriteLine("Масив заповнено."); Pause(); break;
                    case "4": for (int i = 0; i < oldCount; i++) Console.WriteLine($"{i + 1} — {oldPrices[i]:F2}"); Pause(); break;
                    case "5": FindMax(oldPrices, oldCount, out double max, out int idx); Console.WriteLine(idx == -1 ? "Значень немає." : $"Максимум: {max:F2}, номер {idx + 1}"); Pause(); break;
                    case "6": RemoveAt(oldPrices, ref oldCount, ReadInt("Номер: ", 1, 100) - 1); Pause(); break;
                    case "7": CompareParameters(); Pause(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Такого пункту немає."); Pause(); break;
                }
            }
        }
        static void ShowCostTable()
        {
            double start = ReadDouble("Початок (год): ", 0.1, 50);
            double finish = ReadDouble("Кінець (год): ", start, 100);
            double step = ReadDouble("Крок (год): ", 0.1, 20);
            Console.WriteLine($"{"Годин",10}{"Вартість",14}");
            for (double h = start; h <= finish + 0.000001; h += step)
                Console.WriteLine($"{h,10:F1}{h * 12.5,14:F2}");
        }
        static void ShowWeekTable()
        {
            int rows = ReadInt("Кількість жанрів: ", 1, 8);
            int cols = ReadInt("Кількість днів: ", 1, 7);
            int[] totals = new int[cols];
            int all = 0;
            Console.Write($"{"Жанр",10}");
            for (int j = 0; j < cols; j++) Console.Write($"{j + 1,8}");
            Console.WriteLine($"{"Разом",8}");
            for (int i = 0; i < rows; i++)
            {
                int sum = 0;
                Console.Write($"{i + 1,10}");
                for (int j = 0; j < cols; j++)
                {
                    int value = (i + 1) * (j + 2);
                    Console.Write($"{value,8}");
                    totals[j] += value;
                    sum += value;
                }
                all += sum;
                Console.WriteLine($"{sum,8}");
            }
            Console.Write($"{"Разом",10}");
            for (int j = 0; j < cols; j++) Console.Write($"{totals[j],8}");
            Console.WriteLine($"{all,8}");
        }
        static void AddValue(double[] array, ref int length, double value)
        {
            if (length == array.Length) return;
            array[length] = value;
            length++;
        }
        static void FindMax(double[] array, int length, out double max, out int index)
        {
            max = 0;
            index = -1;
            if (length == 0) return;
            max = array[0];
            index = 0;
            for (int i = 1; i < length; i++) if (array[i] > max) { max = array[i]; index = i; }
        }
        static void RemoveAt(double[] array, ref int length, int index)
        {
            if (index < 0 || index >= length) { Console.WriteLine("Невідомий номер."); return; }
            for (int i = index; i < length - 1; i++) array[i] = array[i + 1];
            length--;
        }
        static void ChangeNumber(int number) { number = 999; }
        static void ChangeFirst(double[] array) { array[0] += 10; }
        static void CompareParameters()
        {
            int number = 5;
            double[] array = { 10, 20 };
            Console.WriteLine("Число до: " + number);
            ChangeNumber(number);
            Console.WriteLine("Число після: " + number);
            Console.WriteLine("Масив до: " + array[0]);
            ChangeFirst(array);
            Console.WriteLine("Масив після: " + array[0]);
        }

        static void SearchGames()
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            Console.WriteLine("1. За частиною назви");
            Console.WriteLine("2. За діапазоном цін");
            Console.WriteLine("3. За назвою, студією або жанром");
            string choice = Console.ReadLine() ?? "";
            int found = 0;
            if (choice == "1")
            {
                string query = ReadText("Частина назви: ");
                query = Normalize(query);

                for (int i = 0; i < count; i++)
                {
                    bool match = titles[i].IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
                    if (match) { if (found == 0) PrintHeader(); PrintRow(i); found++; }
                }
            }
            else if (choice == "2")
            {
                double from = ReadDouble("Ціна від: ", 0, 100000);
                double to = ReadDouble("Ціна до: ", from, 100000);
                for (int i = 0; i < count; i++)
                    if (prices[i] >= from && prices[i] <= to)
                    { if (found == 0) PrintHeader(); PrintRow(i); found++; }
            }
            else if (choice == "3")
            {
                Console.Write("Пошуковий запит: ");
                string query = Normalize(Console.ReadLine() ?? "");
                if (query.Length == 0) { Console.WriteLine("Запит порожній."); return; }
                Console.WriteLine("1. Будь-де у тексті; 2. Лише з початку");
                int mode = ReadInt("Режим: ", 1, 2);
                for (int i = 0; i < count; i++)
                {
                    string field = "";
                    if (TextMatches(titles[i], query, mode)) field = "назва";
                    else if (TextMatches(studios[i], query, mode)) field = "студія";
                    else if (TextMatches(GenreName(genreIds[i]), query, mode)) field = "жанр";
                    if (field.Length > 0)
                    {
                        if (found == 0) PrintHeader();
                        PrintRow(i);
                        Console.WriteLine("Збіг у полі: " + field);
                        found++;
                    }
                }
            }
            else { Console.WriteLine("Невідомий режим пошуку."); return; }
            Console.WriteLine(found == 0 ? "Нічого не знайдено." : "Знайдено ігор: " + found);
        }

        static string ReadEditText(string prompt, string current)
        {
            while (true)
            {
                Console.Write(prompt + " [" + current + "]: ");
                string input = (Console.ReadLine() ?? "").Trim();
                if (input.Length == 0) return current;
                input = Normalize(input);
                if (input.Length >= 2 && input.Length <= 70 && ValidName(input)) return input;
                Console.WriteLine("Некоректний текст.");
            }
        }
        static int ReadEditInt(string title, int current, int min, int max)
        {
            while (true)
            {
                Console.Write($"{title} [{current}]: ");
                string input = (Console.ReadLine() ?? "").Trim();
                if (input.Length == 0) return current;
                if (int.TryParse(input, out int value) && value >= min && value <= max) return value;
                Console.WriteLine("Значення поза межами.");
            }
        }
        static double ReadEditDouble(string title, double current, double min, double max)
        {
            while (true)
            {
                Console.Write($"{title} [{current:F2}]: ");
                string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (input.Length == 0) return current;
                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                    && !double.IsInfinity(value) && !double.IsNaN(value) && value >= min && value <= max) return value;
                Console.WriteLine("Значення поза межами.");
            }
        }
        static void EditGame()
        {
            if (!RequireAdmin()) return;
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("Код гри: ", 1, int.MaxValue);
            int i = FindIndexById(id);
            if (i < 0) { Console.WriteLine("Гру не знайдено."); return; }
            PrintHeader();
            PrintRow(i);
            titles[i] = ReadEditText("Назва", titles[i]);
            studios[i] = ReadEditText("Студія", studios[i]);
            Console.WriteLine("Поточний жанр: " + GenreName(genreIds[i]));
            Console.WriteLine("Enter — залишити жанр без змін, або введіть код активного жанру.");
            string newGenre = (Console.ReadLine() ?? "").Trim();
            if (newGenre.Length > 0)
            {
                if (int.TryParse(newGenre, out int genre) && IsActiveGenre(genre)) genreIds[i] = genre;
                else Console.WriteLine("Жанр не змінено: невідомий або вимкнений код.");
            }
            years[i] = ReadEditInt("Рік", years[i], 1970, DateTime.Today.Year);
            prices[i] = ReadEditDouble("Ціна", prices[i], 0, 100000);
            hours[i] = ReadEditDouble("Години", hours[i], 0, 100000);
            ratings[i] = ReadEditInt("Оцінка", ratings[i], 1, 10);
            MarkDirty();
            Console.WriteLine("Запис оновлено.");
        }
        static void DeleteGame()
        {
            if (!RequireAdmin()) return;
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("Код для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(id);
            if (index < 0) { Console.WriteLine("Гру не знайдено."); return; }
            if (!ReadYesNo("Видалити гру " + titles[index] + " (так/ні): ")) { Console.WriteLine("Скасовано."); return; }
            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                titles[i] = titles[i + 1];
                studios[i] = studios[i + 1];
                genreIds[i] = genreIds[i + 1];
                years[i] = years[i + 1];
                prices[i] = prices[i + 1];
                hours[i] = hours[i + 1];
                ratings[i] = ratings[i + 1];
            }
            count--;
            MarkDirty();
            Console.WriteLine("Видалено гру №" + id + ". Залишилося: " + count);
        }

        static void CalculateStatistics(out int amount, out double spent, out double played,
            out double lowest, out int lowestId, out double highest, out int highestId, out double average)
        {
            amount = count;
            spent = 0;
            played = 0;
            lowest = 0;
            highest = 0;
            lowestId = -1;
            highestId = -1;
            average = 0;
            if (count == 0) return;
            lowest = prices[0];
            highest = prices[0];
            lowestId = ids[0];
            highestId = ids[0];
            for (int i = 0; i < count; i++)
            {
                spent += prices[i];
                played += hours[i];
                if (prices[i] < lowest) { lowest = prices[i]; lowestId = ids[i]; }
                if (prices[i] > highest) { highest = prices[i]; highestId = ids[i]; }
            }
            average = spent / count;
        }
        static void ShowStatistics()
        {
            if (count == 0) { Console.WriteLine("Записів немає, підсумки не обчислюються."); return; }
            CalculateStatistics(out int amount, out double spent, out double played,
                out double min, out int minId, out double max, out int maxId, out double average);
            Console.WriteLine("Кількість ігор: " + amount);
            Console.WriteLine($"Витрачено: {spent:F2} грн. Награно: {played:F1} год.");
            Console.WriteLine($"Найменша ціна: {min:F2} грн, код {minId}");
            Console.WriteLine($"Найбільша ціна: {max:F2} грн, код {maxId}");
            Console.WriteLine($"Середня ціна: {average:F2} грн");
            Console.WriteLine("За жанрами:");
            bool[] shown = new bool[GenreCapacity + 1];
            for (int i = 0; i < count; i++)
            {
                int genre = genreIds[i];
                if (genre < 1 || genre > GenreCapacity || shown[genre]) continue;
                shown[genre] = true;
                double genreSpent = 0;
                double genreHours = 0;
                for (int j = 0; j < count; j++)
                    if (genreIds[j] == genre) { genreSpent += prices[j]; genreHours += hours[j]; }
                Console.WriteLine($"{GenreName(genre)}: {genreSpent:F2} грн, {genreHours:F1} год");
            }
        }

        static void SeedGenres()
        {
            string[] defaults = { "Пригоди", "Стратегії", "Головоломки", "Рольові", "Симулятори" };
            for (int i = 0; i < defaults.Length && genreCount < GenreCapacity; i++)
            {
                genreCodes[genreCount] = nextGenreId++;
                genreNames[genreCount] = defaults[i];
                genreActive[genreCount] = true;
                genreCount++;
            }
        }
        static int FindGenre(int code)
        {
            for (int i = 0; i < genreCount; i++) if (genreCodes[i] == code) return i;
            return -1;
        }
        static string GenreName(int code)
        {
            int i = FindGenre(code);
            return i < 0 ? "(невідомий)" : genreNames[i];
        }
        static bool IsActiveGenre(int code)
        {
            int i = FindGenre(code);
            return i >= 0 && genreActive[i];
        }
        static int ActiveGenreCount()
        {
            int total = 0;
            for (int i = 0; i < genreCount; i++) if (genreActive[i]) total++;
            return total;
        }
        static void PrintGenres()
        {
            if (genreCount == 0) { Console.WriteLine("Довідник порожній."); return; }
            Console.WriteLine($"{"Код",5} {"Жанр",-22} {"Активний",10}");
            for (int i = 0; i < genreCount; i++)
                Console.WriteLine($"{genreCodes[i],5} {genreNames[i],-22} {(genreActive[i] ? "так" : "ні"),10}");
        }
        static void AddGenre()
        {
            if (!RequireAdmin()) return;
            if (genreCount == GenreCapacity) { Console.WriteLine("Довідник заповнено."); return; }
            string name = ReadText("Назва жанру: ");
            for (int i = 0; i < genreCount; i++)
                if (string.Equals(genreNames[i], name, StringComparison.OrdinalIgnoreCase))
                { Console.WriteLine("Такий жанр уже існує."); return; }
            genreCodes[genreCount] = nextGenreId++;
            genreNames[genreCount] = name;
            genreActive[genreCount] = true;
            genreCount++;
            MarkDirty();
            Console.WriteLine("Жанр додано.");
        }
        static void GenreMenu()
        {
            if (!RequireAdmin()) return;
            PrintGenres();
            Console.WriteLine("1. Додати жанр");
            Console.WriteLine("2. Вимкнути жанр");
            string choice = Console.ReadLine() ?? "";
            if (choice == "1") AddGenre();
            else if (choice == "2")
            {
                int code = ReadInt("Код жанру: ", 1, int.MaxValue);
                int index = FindGenre(code);
                if (index < 0) Console.WriteLine("Такого жанру немає.");
                else if (!genreActive[index]) Console.WriteLine("Жанр уже вимкнено.");
                else { genreActive[index] = false; MarkDirty(); Console.WriteLine("Жанр вимкнено."); }
            }
        }

        static int SelectGenre()
        {
            while (true)
            {
                Console.WriteLine("Активні жанри:");
                for (int i = 0; i < genreCount; i++)
                    if (genreActive[i]) Console.WriteLine(genreCodes[i] + " — " + genreNames[i]);
                int code = ReadInt("Код жанру: ", 1, int.MaxValue);
                if (IsActiveGenre(code)) return code;
                Console.WriteLine("Невідомий або вимкнений жанр.");
            }
        }

        static void ShowPivotMenu()
        {
            Console.WriteLine("1. Кількість ігор; 2. Сума витрат");
            int mode = ReadInt("Режим: ", 1, 2);
            PrintPivot(mode);
        }
        static void PrintPivot(int mode)
        {
            double[,] grid = new double[GenreCapacity, 5];
            for (int i = 0; i < count; i++)
            {
                int genre = FindGenre(genreIds[i]);
                int col = (ratings[i] - 1) / 2;
                if (genre >= 0 && col >= 0 && col < 5)
                    grid[genre, col] += mode == 1 ? 1 : prices[i];
            }
            double[] colTotals = new double[5];
            double all = 0;
            Console.Write($"{"Жанр",-20}");
            for (int j = 0; j < 5; j++) Console.Write($"{(j * 2 + 1) + "-" + (j * 2 + 2),10}");
            Console.WriteLine($"{"Разом",12}");
            for (int i = 0; i < genreCount; i++)
            {
                double rowTotal = 0;
                Console.Write($"{genreNames[i],-20}");
                for (int j = 0; j < 5; j++)
                {
                    Console.Write($"{grid[i, j],10:F0}");
                    rowTotal += grid[i, j];
                    colTotals[j] += grid[i, j];
                }
                all += rowTotal;
                Console.WriteLine($"{rowTotal,12:F2}");
            }
            Console.Write($"{"Разом",-20}");
            double check = 0;
            for (int j = 0; j < 5; j++) { Console.Write($"{colTotals[j],10:F0}"); check += colTotals[j]; }
            Console.WriteLine($"{all,12:F2}");
            Console.WriteLine($"Перевірка: підсумок рядків {all:F2}, стовпців {check:F2}.");
        }

        static string Normalize(string input)
        {
            if (input == null) return "";
            string result = input.Trim();
            while (result.Contains("  ")) result = result.Replace("  ", " ");
            return result;
        }
        static bool ValidName(string value)
        {
            int letters = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c)) letters++;
                else if (c != ' ' && c != '-' && c != (char)39) return false;
            }
            return letters >= 2;
        }

        static string Fit(string value, int width)
        {
            if (value == null) value = "";
            if (value.Length <= width) return value.PadRight(width);
            return value.Substring(0, width - 1) + "…";
        }

        static bool TextMatches(string value, string query, int mode)
        {
            value = Normalize(value);
            if (mode == 2) return value.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            return value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static void ShowUnicode()
        {
            Console.Write("Введіть текст для аналізу: ");
            string text = Console.ReadLine() ?? "";
            Console.WriteLine($"{"Символ",12} {"Код",10} {"UTF-8",10}");
            int symbols = 0;
            for (int i = 0; i < text.Length; i++)
            {
                string symbol = text[i].ToString();
                int code = text[i];
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    symbol = text.Substring(i, 2);
                    code = char.ConvertToUtf32(text[i], text[i + 1]);
                    i++;
                }
                Console.WriteLine($"{symbol,12} {code,10} {Encoding.UTF8.GetByteCount(symbol),10}");
                symbols++;
            }
            Console.WriteLine($"Символів: {symbols}, байтів UTF-8: {Encoding.UTF8.GetByteCount(text)}");
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
                unchecked { hash = hash * 31 + (int)password[i]; }
            return hash;
        }
        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string value = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return value; }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (value.Length > 0)
                    {
                        value = value.Substring(0, value.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }
                if (!char.IsControl(key.KeyChar) && value.Length < 40)
                {
                    value += key.KeyChar;
                    Console.Write("*");
                }
            }
        }
        static void CreateFirstAdmin()
        {
            userIds[0] = nextUserId++;
            logins[0] = "admin";
            passHashes[0] = PasswordHash("admin123");
            fullNames[0] = "Адміністратор";
            userRoles[0] = 1;
            userActive[0] = true;
            userCount = 1;
            MarkDirty();
            Console.WriteLine("Перший вхід: логін admin, пароль admin123. Після входу змініть пароль.");
        }
        static int FindUser(string login)
        {
            for (int i = 0; i < userCount; i++)
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }
        static void RegisterUser()
        {
            if (userCount == UserCapacity) { Console.WriteLine("Місце для користувачів закінчилося."); return; }
            string login;
            while (true)
            {
                Console.Write("Новий логін (3–20 символів): ");
                login = (Console.ReadLine() ?? "").Trim();
                if (login.Length < 3 || login.Length > 20) { Console.WriteLine("Недопустима довжина."); continue; }
                if (FindUser(login) >= 0) { Console.WriteLine("Такий логін уже існує."); continue; }
                break;
            }
            string name = ReadText("Прізвище та ім'я: ");
            string password;
            while (true)
            {
                password = ReadPassword("Пароль (від 4 символів): ");
                if (password.Length >= 4) break;
                Console.WriteLine("Пароль закороткий.");
            }
            userIds[userCount] = nextUserId++;
            logins[userCount] = login;
            passHashes[userCount] = PasswordHash(password);
            fullNames[userCount] = name;
            userRoles[userCount] = 2;
            userActive[userCount] = true;
            userCount++;
            MarkDirty();
            try { SaveUsers(); }
            catch (IOException error) { Console.WriteLine("Не вдалося записати користувача: " + error.Message); }
            catch (UnauthorizedAccessException) { Console.WriteLine("Немає прав на збереження користувача."); }
            Console.WriteLine("Реєстрацію завершено. Тепер увійдіть.");
        }
        static int Authenticate()
        {
            while (true)
            {
                Console.WriteLine("1. Увійти  2. Зареєструватися  0. Вихід");
                string choice = Console.ReadLine() ?? "";
                if (choice == "0") return -1;
                if (choice == "2") { RegisterUser(); continue; }
                if (choice != "1") { Console.WriteLine("Невідомий пункт."); continue; }
                Console.Write("Логін: ");
                string login = (Console.ReadLine() ?? "").Trim();
                string password = ReadPassword("Пароль: ");
                int index = FindUser(login);
                if (index >= 0 && userActive[index] && passHashes[index] == PasswordHash(password))
                {
                    Console.WriteLine("Вхід виконано.");
                    return index;
                }
                Console.WriteLine("Неправильний логін або пароль.");
            }
        }

        static bool IsAdmin()
        {
            return currentUser >= 0 && currentUser < userCount && userRoles[currentUser] == 1;
        }
        static void ChangePassword()
        {
            if (currentUser < 0) return;
            string oldPassword = ReadPassword("Поточний пароль: ");
            if (passHashes[currentUser] != PasswordHash(oldPassword))
            {
                Console.WriteLine("Неправильний пароль.");
                return;
            }
            string newPassword = ReadPassword("Новий пароль: ");
            if (newPassword.Length < 4) { Console.WriteLine("Пароль занадто короткий."); return; }
            string repeat = ReadPassword("Повторіть пароль: ");
            if (newPassword != repeat) { Console.WriteLine("Паролі не збігаються."); return; }
            passHashes[currentUser] = PasswordHash(newPassword);
            MarkDirty();
            Console.WriteLine("Пароль змінено.");
        }

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }
        static string GameToLine(int i)
        {
            return ids[i] + "|" + titles[i] + "|" + studios[i] + "|" + genreIds[i] + "|" +
                years[i] + "|" + prices[i].ToString(CultureInfo.InvariantCulture) + "|" +
                hours[i].ToString(CultureInfo.InvariantCulture) + "|" + ratings[i];
        }
        static void SaveGames()
        {
            string[] lines = new string[count];
            for (int i = 0; i < count; i++) lines[i] = GameToLine(i);
            File.WriteAllLines(PathTo("games.txt"), lines, Encoding.UTF8);
        }

        static void SaveGenres()
        {
            string[] lines = new string[genreCount];
            for (int i = 0; i < genreCount; i++)
                lines[i] = genreCodes[i] + "|" + genreNames[i] + "|" + genreActive[i];
            File.WriteAllLines(PathTo("genres.txt"), lines, Encoding.UTF8);
        }
        static void SaveUsers()
        {
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++)
                lines[i] = userIds[i] + "|" + logins[i] + "|" + passHashes[i] + "|" +
                    fullNames[i] + "|" + userRoles[i] + "|" + userActive[i];
            File.WriteAllLines(PathTo("users.txt"), lines, Encoding.UTF8);
        }
        static void LoadGenres()
        {
            if (!File.Exists(PathTo("genres.txt"))) { Console.WriteLine("genres.txt не знайдено."); return; }
            string[] lines = File.ReadAllLines(PathTo("genres.txt"), Encoding.UTF8);
            genreCount = 0;
            nextGenreId = 1;
            for (int i = 0; i < lines.Length && genreCount < GenreCapacity; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                string[] parts = lines[i].Split('|');
                if (parts.Length != 3 || !int.TryParse(parts[0], out int code) || code < 1 ||
                    parts[1].Trim().Length == 0 || !bool.TryParse(parts[2], out bool active)) continue;
                genreCodes[genreCount] = code;
                genreNames[genreCount] = parts[1];
                genreActive[genreCount] = active;
                genreCount++;
                if (code >= nextGenreId) nextGenreId = code + 1;
            }
        }
        static void LoadUsers()
        {
            if (!File.Exists(PathTo("users.txt"))) { Console.WriteLine("users.txt не знайдено."); return; }
            string[] lines = File.ReadAllLines(PathTo("users.txt"), Encoding.UTF8);
            userCount = 0;
            nextUserId = 1;
            for (int i = 0; i < lines.Length && userCount < UserCapacity; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                string[] v = lines[i].Split('|');
                if (v.Length != 6 || !int.TryParse(v[0], out int code) || code < 1 ||
                    !int.TryParse(v[2], out int hash) || !int.TryParse(v[4], out int role) ||
                    (role != 1 && role != 2) || !bool.TryParse(v[5], out bool active) ||
                    v[1].Length == 0 || v[3].Length == 0) continue;
                userIds[userCount] = code;
                logins[userCount] = v[1];
                passHashes[userCount] = hash;
                fullNames[userCount] = v[3];
                userRoles[userCount] = role;
                userActive[userCount] = active;
                userCount++;
                if (code >= nextUserId) nextUserId = code + 1;
            }
        }
        static void LoadGames()
        {
            if (!File.Exists(PathTo("games.txt"))) { Console.WriteLine("games.txt не знайдено."); return; }
            string[] lines = File.ReadAllLines(PathTo("games.txt"), Encoding.UTF8);
            count = 0;
            nextId = 1;
            int rejected = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (count >= Capacity) { rejected++; continue; }
                string[] v = lines[i].Split('|');
                if (v.Length != 8 || !int.TryParse(v[0], out int code) || code < 1 ||
                    v[1].Length == 0 || v[2].Length == 0 ||
                    !int.TryParse(v[3], out int genre) || genre < 1 ||
                    !int.TryParse(v[4], out int year) || year < 1970 || year > DateTime.Today.Year ||
                    !double.TryParse(v[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double price) ||
                    !double.TryParse(v[6], NumberStyles.Float, CultureInfo.InvariantCulture, out double played) ||
                    !int.TryParse(v[7], out int rating) || rating < 1 || rating > 10 ||
                    price < 0 || played < 0 || double.IsInfinity(price) || double.IsNaN(price) ||
                    double.IsInfinity(played) || double.IsNaN(played)) { rejected++; continue; }
                bool duplicate = false;
                for (int j = 0; j < count; j++) if (ids[j] == code) duplicate = true;
                if (duplicate) { rejected++; continue; }
                AddRaw(code, v[1], v[2], genre, year, price, played, rating);
            }
            Console.WriteLine($"Завантажено ігор: {count}. Відхилено рядків: {rejected}.");
        }

        static void SaveAll()
        {
            if (!RequireAdmin()) return;
            try
            {
                SaveGenres();
                SaveGames();
                SaveUsers();
                dirty = false;
                Console.WriteLine("Три сховища успішно збережено.");
            }
            catch (UnauthorizedAccessException) { Console.WriteLine("Немає прав на запис."); }
            catch (DirectoryNotFoundException) { Console.WriteLine("Папку не знайдено."); }
            catch (IOException error) { Console.WriteLine("Помилка збереження: " + error.Message); }
        }

        static void LoadAll(bool startup = false)
        {
            if (!startup && !RequireAdmin()) return;
            try
            {
                LoadGenres();
                LoadUsers();
                LoadGames();
                dirty = false;
            }
            catch (UnauthorizedAccessException) { Console.WriteLine("Немає прав на читання файлів."); }
            catch (DirectoryNotFoundException) { Console.WriteLine("Папку з даними не знайдено."); }
            catch (IOException error) { Console.WriteLine("Помилка читання: " + error.Message); }
        }

        static string Escape(string value)
        {
            if (value == null) return "";
            bool quote = value.Contains(Separator) || value.Contains("\"") || value.Contains("\n") || value.Contains("\r");
            if (!quote) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        static void ExportCsv()
        {
            string[] lines = new string[count + 1];
            lines[0] = "Код;Назва;Студія;Жанр;Рік;Ціна;Години;Оцінка";
            for (int i = 0; i < count; i++)
                lines[i + 1] = ids[i] + Separator + Escape(titles[i]) + Separator +
                    Escape(studios[i]) + Separator + genreIds[i] + Separator + years[i] + Separator +
                    prices[i].ToString("F2", CultureInfo.InvariantCulture) + Separator +
                    hours[i].ToString("F1", CultureInfo.InvariantCulture) + Separator + ratings[i];
            try
            {
                File.WriteAllLines(PathTo("games.csv"), lines, Encoding.UTF8);
                Console.WriteLine("Експортовано ігор: " + count);
                Console.WriteLine("Приклад значення з роздільником: " + Escape("Гра; Додаток"));
                Console.WriteLine("Файл: " + PathTo("games.csv"));
            }
            catch (UnauthorizedAccessException) { Console.WriteLine("Немає прав на запис CSV."); }
            catch (DirectoryNotFoundException) { Console.WriteLine("Папку для CSV не знайдено."); }
            catch (IOException error) { Console.WriteLine("Не вдалося записати CSV: " + error.Message); }
        }
        static void CsvMenu()
        {
            Console.WriteLine("1. Експорт CSV");
            Console.WriteLine("2. Імпорт CSV");
            Console.WriteLine("3. Перевірка CSV-лапок");
            string choice = Console.ReadLine() ?? "";
            if (choice == "1") ExportCsv();
            else if (choice == "2") ImportCsv();
            else if (choice == "3") CheckCsvSample();
        }

        static string[] SplitCsv(string line)
        {
            string[] result = new string[8];
            int field = 0;
            bool quoted = false;
            string value = "";
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '\"')
                {
                    if (quoted && i + 1 < line.Length && line[i + 1] == '\"') { value += '\"'; i++; }
                    else quoted = !quoted;
                }
                else if (c == ';' && !quoted)
                {
                    if (field >= 7) return null;
                    result[field++] = value;
                    value = "";
                }
                else value += c;
            }
            if (quoted || field != 7) return null;
            result[7] = value;
            return result;
        }
        static void ImportCsv()
        {
            if (!RequireAdmin()) return;
            Console.WriteLine("1. Додати до наявних; 2. Замінити сховище");
            int mode = ReadInt("Режим: ", 1, 2);
            Console.Write("Шлях CSV (Enter — games.csv): ");
            string path = (Console.ReadLine() ?? "").Trim();
            if (path.Length == 0) path = PathTo("games.csv");
            try
            {
                if (!File.Exists(path)) { Console.WriteLine("CSV-файл не знайдено."); return; }
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                if (mode == 2) { count = 0; nextId = 1; }
                int read = 0, accepted = 0, rejected = 0;
                for (int line = 0; line < lines.Length; line++)
                {
                    if (lines[line].Trim().Length == 0) continue;
                    string[] v = SplitCsv(lines[line]);
                    if (line == 0 && (v == null || !int.TryParse(v[0], out int headerId))) continue;
                    read++;
                    if (v == null) { Console.WriteLine($"Рядок {line + 1}: неправильна кількість полів або лапки."); rejected++; continue; }
                    if (!int.TryParse(v[0], out int id) || id < 1 ||
                        v[1].Trim().Length < 2 || v[2].Trim().Length < 2 ||
                        !int.TryParse(v[3], out int genre) || genre < 1 ||
                        !int.TryParse(v[4], out int year) || year < 1970 || year > DateTime.Today.Year ||
                        !double.TryParse(v[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double price) ||
                        !double.TryParse(v[6], NumberStyles.Float, CultureInfo.InvariantCulture, out double played) ||
                        !int.TryParse(v[7], out int rating) || rating < 1 || rating > 10 ||
                        price < 0 || played < 0 || double.IsNaN(price) || double.IsInfinity(price) ||
                        double.IsNaN(played) || double.IsInfinity(played))
                    { Console.WriteLine($"Рядок {line + 1}: некоректні поля."); rejected++; continue; }
                    if (count >= Capacity) { Console.WriteLine($"Рядок {line + 1}: сховище заповнене."); rejected++; continue; }
                    if (FindIndexById(id) >= 0) { Console.WriteLine($"Рядок {line + 1}: код уже існує."); rejected++; continue; }
                    AddRaw(id, v[1], v[2], genre, year, price, played, rating);
                    accepted++;
                }
                Console.WriteLine($"Прочитано: {read}, прийнято: {accepted}, відхилено: {rejected}.");
                MarkDirty();
            }
            catch (FileNotFoundException) { Console.WriteLine("CSV-файл не знайдено."); }
            catch (DirectoryNotFoundException) { Console.WriteLine("Папку файлу не знайдено."); }
            catch (UnauthorizedAccessException) { Console.WriteLine("Немає доступу до CSV."); }
            catch (IOException error) { Console.WriteLine("Помилка читання CSV: " + error.Message); }
        }

        static void CheckCsvSample()
        {
            string[] examples = { "Проста гра", "Гра; Додаток", "Студія \"Нова\"" };
            for (int i = 0; i < examples.Length; i++) Console.WriteLine(Escape(examples[i]));
        }

        static void CheckLimits()
        {
            if (count < 0 || count > Capacity) count = 0;
            if (genreCount < 0 || genreCount > GenreCapacity) genreCount = 0;
            if (userCount < 0 || userCount > UserCapacity) userCount = 0;
        }

        static void SelfCheck()
        {
            int errors = 0;
            if (count < 0 || count > Capacity) { Console.WriteLine("Некоректна кількість ігор."); errors++; }
            for (int i = 0; i < count; i++)
            {
                if (ids[i] < 1 || titles[i] == null || studios[i] == null ||
                    prices[i] < 0 || double.IsNaN(prices[i]) ||
                    hours[i] < 0 || double.IsNaN(hours[i]) || ratings[i] < 1 || ratings[i] > 10)
                { Console.WriteLine("Некоректна гра за індексом " + i); errors++; }
                if (FindGenre(genreIds[i]) < 0) { Console.WriteLine("Невідомий жанр у грі №" + ids[i]); errors++; }
                for (int j = 0; j < i; j++)
                    if (ids[i] == ids[j]) { Console.WriteLine("Повторний код гри: " + ids[i]); errors++; }
            }
            Console.WriteLine($"Перевірено записів: {count}, помилок: {errors}.");
        }

        static void ShowTestPlan()
        {
            string[] steps = {
                "1. Порожнє сховище та відсутні файли",
                "2. Реєстрація, вхід, неправильний пароль",
                "3. Створити й вимкнути жанр",
                "4. Додати сім ігор із різними даними",
                "5. Пошук із різним регістром і невідомим текстом",
                "6. Пошук у діапазоні та з перевернутими межами",
                "7. Редагувати назву, залишити інші поля через Enter",
                "8. Видалити перший, останній і єдиний записи",
                "9. Перевірити суму цін і годин за жанрами",
                "10. Переглянути зведену таблицю у двох режимах",
                "11. Зберегти дані й перезапустити програму",
                "12. Експортувати CSV і відкрити у табличній програмі",
                "13. Імпортувати CSV з пошкодженими рядками",
                "14. Перевірити сховище при Capacity = 3",
                "15. Поставити точку зупину і переглянути Locals"
            };
            for (int i = 0; i < steps.Length; i++) Console.WriteLine(steps[i]);
            Console.WriteLine("Занотуйте фактичні результати перевірок для звіту.");
        }
    }
}
