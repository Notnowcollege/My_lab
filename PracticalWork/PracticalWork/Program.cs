using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Practice12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            string baseDir = AppContext.BaseDirectory;
            Console.WriteLine($"Робоча папка: {baseDir}\n");

            // --- ЗАВДАННЯ 1: Температури ---
            Console.WriteLine("=== ЗАВДАННЯ 1: Температури ===");
            string tempPath = Path.Combine(baseDir, "temperatures.txt");
            double[] temps = { -4.5, -3.2, 1.8, 9.4, 15.6, 19.2, 21.5, 20.8, 15.1, 8.7, 2.3, -2.1 };

            SaveTemperatures(tempPath, temps);
            double[] loadedTemps = LoadTemperatures(tempPath);

            Console.WriteLine("Записаний масив:   " + string.Join("; ", temps));
            Console.WriteLine("Прочитаний масив:  " + string.Join("; ", loadedTemps));

            // --- ЗАВДАННЯ 2: Нотатки ---
            Console.WriteLine("\n=== ЗАВДАННЯ 2: Нотатки ===");
            string notesPath = Path.Combine(baseDir, "notes.txt");
            AppendNote(notesPath, "Почала виконувати практичну роботу №6");
            AppendNote(notesPath, "Розібралася з StreamReader та StreamWriter");
            AppendNote(notesPath, "Підготувала звіт до здачі");

            if (File.Exists(notesPath))
            {
                Console.WriteLine("Вміст файлу нотаток:");
                Console.WriteLine(File.ReadAllText(notesPath, Encoding.UTF8));
            }

            // --- ЗАВДАННЯ 3: Підрахунок непорожніх рядків ---
            Console.WriteLine("=== ЗАВДАННЯ 3: Кількість рядків ===");
            int linesCount = CountLines(notesPath);
            if (linesCount == -1)
                Console.WriteLine("Файл не знайдено!");
            else
                Console.WriteLine($"Кількість непорожніх рядків у notes.txt: {linesCount}");

            // --- ЗАВДАННЯ 4: Копія з нумерацією ---
            Console.WriteLine("\n=== ЗАВДАННЯ 4: Копія з нумерацією ===");
            string numberedPath = Path.Combine(baseDir, "notes_numbered.txt");
            CopyWithNumbers(notesPath, numberedPath);
            if (File.Exists(numberedPath))
            {
                Console.WriteLine("Вміст пронумерованого файлу:");
                Console.WriteLine(File.ReadAllText(numberedPath, Encoding.UTF8));
            }

            // --- ЗАВДАННЯ 5 (Рівень Б): Облік витрат ---
            Console.WriteLine("=== ЗАВДАННЯ 5: Облік витрат ===");
            string expensesPath = Path.Combine(baseDir, "expenses.txt");

            // Якщо файлу ще немає — заповнюємо 10 тестовими записами у 4 категоріях
            if (!File.Exists(expensesPath))
            {
                AddExpense(expensesPath, "01.10", "Продукти", 345.50);
                AddExpense(expensesPath, "02.10", "Транспорт", 60.00);
                AddExpense(expensesPath, "03.10", "Продукти", 247.80);
                AddExpense(expensesPath, "04.10", "Кафе", 185.00);
                AddExpense(expensesPath, "05.10", "Навчання", 420.00);
                AddExpense(expensesPath, "06.10", "Транспорт", 120.50);
                AddExpense(expensesPath, "07.10", "Продукти", 512.30);
                AddExpense(expensesPath, "08.10", "Кафе", 210.00);
                AddExpense(expensesPath, "09.10", "Навчання", 150.00);
                AddExpense(expensesPath, "10.10", "Продукти", 198.40);
                // Додамо один зіпсований рядок для перевірки захисту від падіння
                File.AppendAllText(expensesPath, "зіпсований_рядок_без_роздільників\n", Encoding.UTF8);
            }

            double foodTotal = TotalByCategory(expensesPath, "Продукти");
            Console.WriteLine($"Витрати на категорію 'Продукти': {foodTotal:F2} грн");
            MonthlyReport(expensesPath);

            // САМОСТІЙНЕ ОПРАЦЮВАННЯ 
            Console.WriteLine("\n=== САМОСТІЙНЕ ОПРАЦЮВАННЯ ===");

            // 1. Найдовший рядок
            var longest = LongestLine(notesPath);
            if (longest.lineNumber != -1)
                Console.WriteLine($"Найдовший рядок (№{longest.lineNumber}): {longest.text}");

            // 2. Злиття файлів (один з файлів спеціально не існує)
            string mergedPath = Path.Combine(baseDir, "merged.txt");
            string[] filesToMerge = { tempPath, Path.Combine(baseDir, "missing.txt"), notesPath };
            MergeFiles(filesToMerge, mergedPath);

            // 3. Частота слів
            Console.WriteLine("\nТоп-10 найчастіших слів у notes.txt:");
            WordFrequency(notesPath);
        }

        // АУДИТОРНА РОБОТА

        // Завдання 1: Запис температур у файл по одному числу в рядку
        static void SaveTemperatures(string path, double[] values)
        {
            string[] lines = new string[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                lines[i] = values[i].ToString(CultureInfo.InvariantCulture);
            }
            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        // Завдання 1: Читання температур назад у масив double[]
        static double[] LoadTemperatures(string path)
        {
            if (!File.Exists(path))
                return new double[0];

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            List<double> result = new List<double>();

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                double val = double.Parse(lines[i].Trim(), CultureInfo.InvariantCulture);
                result.Add(val);
            }
            return result.ToArray();
        }

        // Завдання 2: Додавання нотатки з поточною датою і часом
        static void AppendNote(string path, string text)
        {
            string timestamp = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            string record = $"{timestamp} {text}";

            try
            {
                using (StreamWriter writer = new StreamWriter(path, append: true, Encoding.UTF8))
                {
                    writer.WriteLine(record);
                }
            }
            catch (IOException e)
            {
                Console.WriteLine($"Помилка запису у файл нотаток: {e.Message}");
            }
        }

        // Завдання 3: Підрахунок непорожніх рядків (повертає -1, якщо файлу немає)
        static int CountLines(string path)
        {
            if (!File.Exists(path))
                return -1;

            int count = 0;
            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                        count++;
                }
            }
            return count;
        }

        // Завдання 4: Копіювання з нумерацією (порожні рядки переносяться без номера)
        static void CopyWithNumbers(string source, string target)
        {
            if (!File.Exists(source))
            {
                Console.WriteLine("Вихідний файл для копіювання не знайдено.");
                return;
            }

            string[] lines = File.ReadAllLines(source, Encoding.UTF8);
            string[] numberedLines = new string[lines.Length];
            int number = 1;

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    numberedLines[i] = "";
                }
                else
                {
                    numberedLines[i] = $"{number}. {lines[i]}";
                    number++;
                }
            }

            File.WriteAllLines(target, numberedLines, Encoding.UTF8);
        }

        // Завдання 5: Додавання запису про витрату
        static void AddExpense(string path, string date, string category, double amount)
        {
            string record = $"{date}; {category}; {amount:F2}";
            try
            {
                using (StreamWriter writer = new StreamWriter(path, append: true, Encoding.UTF8))
                {
                    writer.WriteLine(record);
                }
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося дописати витрату: {e.Message}");
            }
        }

        // Завдання 5: Сума витрат за однією категорією
        static double TotalByCategory(string path, string category)
        {
            if (!File.Exists(path)) return 0;

            double sum = 0;
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3)
                {
                    Console.WriteLine($"[Увага] Зіпсований рядок пропущено: {lines[i]}");
                    continue;
                }

                string rowCategory = parts[1].Trim();
                // Замінюємо кому на крапку, щоб однаково працювало і з "247,80", і з "247.80"
                string amountStr = parts[2].Trim().Replace(',', '.');

                if (rowCategory.Equals(category, StringComparison.OrdinalIgnoreCase))
                {
                    if (double.TryParse(amountStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double amount))
                    {
                        sum += amount;
                    }
                    else
                    {
                        Console.WriteLine($"[Увага] Некоректна сума в рядку: {lines[i]}");
                    }
                }
            }
            return sum;
        }

        // Завдання 5: Місячний звіт у вигляді таблиці з частками у відсотках
        static void MonthlyReport(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл витрат не знайдено.");
                return;
            }

            Dictionary<string, double> totals = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            double grandTotal = 0;

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3) continue;

                string category = parts[1].Trim();
                string amountStr = parts[2].Trim().Replace(',', '.');

                if (double.TryParse(amountStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double amount))
                {
                    if (!totals.ContainsKey(category))
                        totals[category] = 0;

                    totals[category] += amount;
                    grandTotal += amount;
                }
            }

            Console.WriteLine("\n------------------------------------------------");
            Console.WriteLine($"{"Категорія",-20} | {"Сума, грн",12} | {"Частка, %",10}");
            Console.WriteLine("------------------------------------------------");

            foreach (var item in totals)
            {
                double percent = grandTotal == 0 ? 0 : (item.Value / grandTotal) * 100.0;
                Console.WriteLine($"{item.Key,-20} | {item.Value,12:F2} | {percent,9:F1}%");
            }

            Console.WriteLine("------------------------------------------------");
            Console.WriteLine($"{"ЗАГАЛЬНИЙ ПІДСУМОК",-20} | {grandTotal,12:F2} | {100.0,9:F1}%");
            Console.WriteLine("------------------------------------------------");
        }

        // САМОСТІЙНЕ ОПРАЦЮВАННЯ 

        // Самостійне 1: Найдовший рядок через StreamReader (без завантаження всього файлу в ОЗП)
        static (int lineNumber, string text) LongestLine(string path)
        {
            if (!File.Exists(path))
                return (-1, string.Empty);

            int currentLineNum = 0;
            int maxLineNum = 0;
            string longestText = "";

            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    currentLineNum++;
                    if (line.Length > longestText.Length)
                    {
                        longestText = line;
                        maxLineNum = currentLineNum;
                    }
                }
            }
            return (maxLineNum, longestText);
        }

        // Самостійне 2: Злиття кількох файлів в один з обробкою відсутніх файлів
        static void MergeFiles(string[] sources, string target)
        {
            List<string> missingFiles = new List<string>();

            using (StreamWriter writer = new StreamWriter(target, append: false, Encoding.UTF8))
            {
                for (int i = 0; i < sources.Length; i++)
                {
                    if (!File.Exists(sources[i]))
                    {
                        missingFiles.Add(Path.GetFileName(sources[i]));
                        continue;
                    }

                    writer.WriteLine($"=== Джерело: {Path.GetFileName(sources[i])} ===");
                    using (StreamReader reader = new StreamReader(sources[i], Encoding.UTF8))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            writer.WriteLine(line);
                        }
                    }
                    writer.WriteLine();
                }
            }

            Console.WriteLine($"Файли успішно об'єднано у {Path.GetFileName(target)}.");
            if (missingFiles.Count > 0)
            {
                Console.WriteLine("Пропущені (відсутні) файли: " + string.Join(", ", missingFiles));
            }
        }

        // Самостійне 3: Підрахунок частоти слів (Топ-10)
        static void WordFrequency(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл для аналізу слів не знайдено.");
                return;
            }

            Dictionary<string, int> freq = new Dictionary<string, int>();
            char[] separators = { ' ', ',', '.', '!', '?', ':', ';', '-', '(', ')', '"', '\'', '\t', '\r', '\n' };

            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] words = line.ToLower().Split(separators, StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i < words.Length; i++)
                    {
                        string w = words[i];
                        if (!freq.ContainsKey(w))
                            freq[w] = 0;
                        freq[w]++;
                    }
                }
            }

            // Перетворюємо словник у список пар для простого сортування
            List<KeyValuePair<string, int>> sortedList = new List<KeyValuePair<string, int>>(freq);
            sortedList.Sort((a, b) => b.Value.CompareTo(a.Value));

            int limit = Math.Min(10, sortedList.Count);
            for (int i = 0; i < limit; i++)
            {
                Console.WriteLine($"{i + 1}. {sortedList[i].Key} — {sortedList[i].Value} раз(ів)");
            }
        }
    }
}