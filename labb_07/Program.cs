using System;
using System.Globalization;
using System.Text;

namespace PhotoStudio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            double[] sessionPrices = new double[100];
            int sessionCount = 0;

            bool isRunning = true;

            while (isRunning)
            {
                ShowMenu();
                int choice = ReadInt("\nОберіть пункт меню: ", 0, 8);

                Console.Clear();

                switch (choice)
                {
                    case 1: ShowAbout(); break;
                    case 2: RunPriceCalculation(); break;
                    case 3: RunTabulation(); break;
                    case 4: ShowTwoWayTable(); break;
                    case 5: RunFillPrices(sessionPrices, ref sessionCount); break;
                    case 6: RunPrintPrices(sessionPrices, sessionCount); break;
                    case 7: RunFindMaxPrice(sessionPrices, sessionCount); break;
                    case 8: RunValueVsReferenceDemo(sessionPrices, sessionCount); break;
                    case 0: isRunning = false; break;
                }
            }

            Console.WriteLine("Роботу завершено.");
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("=== ФОТОСТУДІЯ: ГОЛОВНЕ МЕНЮ ===");
            Console.WriteLine("1. Довідка");
            Console.WriteLine("2. Розрахунок вартості замовлення");
            Console.WriteLine("3. Табулювання вартості");
            Console.WriteLine("4. Таблиця завантаженості");
            Console.WriteLine("5. Заповнити масив вартостей фотосесій");
            Console.WriteLine("6. Показати список вартостей фотосесій");
            Console.WriteLine("7. Знайти найдорожчу фотосесію (out)");
            Console.WriteLine("8. Демонстрація: значимий vs посилальний тип");
            Console.WriteLine("0. Вихід");
        }

        static void RunFillPrices(double[] values, ref int count)
        {
            Console.WriteLine($"Поточний лічильник у Main до виклику: {count}");
            FillSessionPrices(values, ref count);
            Console.WriteLine($"Лічильник у Main після виклику змінився: {count}");
            Pause();
        }

        static void FillSessionPrices(double[] values, ref int count)
        {
            Console.WriteLine("=== ЗАПОВНЕННЯ МАСИВУ ВАРТОСТЕЙ ФОТОСЕСІЙ ===");
            int available = values.Length - count;
            if (available <= 0)
            {
                Console.WriteLine("Масив уже повністю заповнений (100 елементів).");
                return;
            }

            int toAdd = ReadInt($"Скільки значень додати (1 - {available}): ", 1, available);

            for (int i = 0; i < toAdd; i++)
            {
                double price = ReadDouble($"Введіть вартість фотосесії #{count + 1} (грн, 100 - 100000): ", 100.0, 100000.0);
                values[count] = price;
                count++;
            }
        }

        static void RunPrintPrices(double[] values, int count)
        {
            PrintSessionPrices(values, count);
            Pause();
        }

        static void PrintSessionPrices(double[] values, int count)
        {
            Console.WriteLine("=== ТАБЛИЦЯ ВАРТОСТЕЙ ФОТОСЕСІЙ ===");
            if (count == 0)
            {
                Console.WriteLine("Список порожній. Немає збережених замовлень.");
                return;
            }

            Console.WriteLine("+-------+------------------+");
            Console.WriteLine("| № з/п | Вартість (грн)   |");
            Console.WriteLine("+-------+------------------+");

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"| {i + 1,5} | {values[i],16:F2} |");
            }

            Console.WriteLine("+-------+------------------+");
        }

        static bool FindMaxSessionPrice(double[] values, int count, out double maxPrice, out int maxNumber)
        {
            if (count <= 0)
            {
                maxPrice = 0;
                maxNumber = -1;
                return false;
            }

            maxPrice = values[0];
            maxNumber = 1;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxPrice)
                {
                    maxPrice = values[i];
                    maxNumber = i + 1;
                }
            }

            return true;
        }

        static void RunFindMaxPrice(double[] values, int count)
        {
            Console.WriteLine("=== ПОШУК НАЙДОРОЖЧОЇ ФОТОСЕСІЇ ===");
            if (FindMaxSessionPrice(values, count, out double maxPrice, out int maxNumber))
            {
                Console.WriteLine($"Максимальна вартість: {maxPrice:F2} грн");
                Console.WriteLine($"Номер у списку: №{maxNumber}");
            }
            else
            {
                Console.WriteLine("Помилка: масив порожній, обчислення неможливе.");
            }
            Pause();
        }

        // Значимий тип передається за значенням — копія змінюється, оригінал залишається без змін
        static void TryModifyValueType(int countCopy)
        {
            countCopy += 10;
        }

        // Посилальний тип (масив) — передається копія посилання, тому зміна елемента змінює оригінал
        static void ModifyReferenceType(double[] values, int count)
        {
            if (count > 0)
            {
                values[0] += 100.0; // Додаємо бонус 100 грн до першого замовлення
            }
        }

        static void RunValueVsReferenceDemo(double[] values, int count)
        {
            Console.WriteLine("=== ЗВІТ: ЗНАЧИМИЙ (int) VS ПОСИЛАЛЬНИЙ (double[]) ТИП ===\n");

            int demoCount = count;
            Console.WriteLine($"1. Значимий тип (int без ref):");
            Console.WriteLine($"   До виклику методу: demoCount = {demoCount}");
            TryModifyValueType(demoCount);
            Console.WriteLine($"   Після виклику методу (+10 усередині): demoCount = {demoCount} (не змінився!)\n");

            Console.WriteLine($"2. Посилальний тип (масив double[]):");
            if (count > 0)
            {
                Console.WriteLine($"   До виклику методу: values[0] = {values[0]:F2} грн");
                ModifyReferenceType(values, count);
                Console.WriteLine($"   Після виклику методу (+100 грн усередині): values[0] = {values[0]:F2} грн (змінився в оригіналі!)");
                values[0] -= 100.0; // Повертаємо початкове значення після демонстрації
            }
            else
            {
                Console.WriteLine("   Спочатку додайте хоча б 1 елемент у масив (пункт 5), щоб побачити зміну елемента.");
            }

            Pause();
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== ДОВІДКА ===");
            Console.WriteLine("Тема: Фотостудія");
            Console.WriteLine("Сутності: Користувач, Фотосесія, Тип зйомки (довідник).");
            Console.WriteLine("Головна сутність: Фотосесія");
            Console.WriteLine("Поля сутності «Фотосесія»:");
            Console.WriteLine("  - int номер");
            Console.WriteLine("  - string клієнт");
            Console.WriteLine("  - int код (тип зйомки з довідника)");
            Console.WriteLine("  - DateTime дата");
            Console.WriteLine("  - int тривалість у годинах");
            Console.WriteLine("  - int кількість оброблених фото");
            Console.WriteLine("  - double ціна");
            Console.WriteLine("  - bool чи віддано замовлення");
            Console.WriteLine("Підсумкова величина: скільки замовлень у роботі та скільки завершено.");
            Pause();
        }

        static double CalculateSessionCost(double hours, int extraPhotos = 0)
        {
            const double basePrice = 800.0;
            const double hourlyRate = 650.0;
            const double photoRate = 25.0;

            return basePrice + (hours * hourlyRate) + (extraPhotos * photoRate);
        }
        static void RunPriceCalculation()
        {
            Console.WriteLine("=== РОЗРАХУНОК ВАРТОСТІ ФОТОСЕСІЇ ===");
            double hours = ReadDouble("Введіть тривалість зйомки у годинах (0.5 - 12): ", 0.5, 12.0);
            int extraPhotos = ReadInt("Введіть кількість додаткових оброблених фото (0 - 500): ", 0, 500);

            double totalCost = CalculateSessionCost(hours, extraPhotos);

            Console.WriteLine($"\nТривалість зйомки: {hours:F1} год");
            Console.WriteLine($"Додаткові оброблені фото: {extraPhotos} шт.");
            Console.WriteLine($"Загальна вартість замовлення: {totalCost:F2} грн");
            Pause();
        }

        static void RunTabulation()
        {
            Console.WriteLine("=== НАЛАШТУВАННЯ ТАБУЛЮВАННЯ ===");
            double start = ReadDouble("Введіть початкову тривалість (год, 0.5 - 10): ", 0.5, 10.0);
            double end = ReadDouble($"Введіть кінцеву тривалість (год, {start} - 24): ", start, 24.0);
            double step = ReadDouble("Введіть крок зміни тривалості (0.1 - 5): ", 0.1, 5.0);

            Console.WriteLine();
            TabulatePrice(start, end, step);
            Pause();
        }

        static void TabulatePrice(double start, double end, double step)
        {
            Console.WriteLine("=== ТАБУЛЮВАННЯ ВАРТОСТІ ФОТОСЕСІЇ ===");
            Console.WriteLine("Формула: 800 грн (база) + 650 грн/год\n");

            Console.WriteLine("+------------------+------------------+");
            Console.WriteLine("| Тривалість (год) | Вартість (грн)   |");
            Console.WriteLine("+------------------+------------------+");

            for (double hours = start; hours <= end + 0.0001; hours += step)
            {
                double price = CalculateSessionCost(hours);
                Console.WriteLine($"| {hours,16:F1} | {price,16:F2} |");
            }

            Console.WriteLine("+------------------+------------------+");
        }

        static void ShowTwoWayTable()
        {
            Console.WriteLine("=== ТАБЛИЦЯ ЗАВАНТАЖЕНОСТІ ФОТОСТУДІЇ ===");
            int rows = ReadInt("Введіть кількість типів зйомки (рядків, 1 - 20): ", 1, 20);
            int cols = ReadInt("Введіть кількість днів (стовпців, 1 - 31): ", 1, 31);

            string[] types = { "Портретна", "Сімейна", "Весільна", "Предметна", "LoveStory", "Репортаж" };
            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };

            int[] colSums = new int[cols];
            int totalSum = 0;

            Console.WriteLine();
            Console.Write($"{"Тип зйомки",-14} |");
            for (int j = 0; j < cols; j++)
            {
                string header = j < days.Length ? days[j] : $"Д{j + 1}";
                Console.Write($" {header,6} |");
            }
            Console.WriteLine($" {"Разом",7} |");

            PrintDivider(cols);

            for (int i = 0; i < rows; i++)
            {
                string rowTitle = i < types.Length ? types[i] : $"Тип {i + 1}";
                Console.Write($"{rowTitle,-14} |");

                int rowSum = 0;
                for (int j = 0; j < cols; j++)
                {
                    int value = ((i + 1) * (j + 2)) % 7 + 1;
                    rowSum += value;
                    colSums[j] += value;
                    totalSum += value;
                    Console.Write($" {value,6} |");
                }

                Console.WriteLine($" {rowSum,7} |");
            }

            PrintDivider(cols);

            Console.Write($"{"Підсумок",-14} |");
            for (int j = 0; j < cols; j++)
            {
                Console.Write($" {colSums[j],6} |");
            }
            Console.WriteLine($" {totalSum,7} |");
            Pause();
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                string normalized = input?.Replace(',', '.') ?? "";

                if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                {
                    Console.WriteLine("Помилка: введено не число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введено не ціле число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static void PrintDivider(int cols)
        {
            Console.Write(new string('-', 15) + "+");
            for (int j = 0; j < cols; j++)
            {
                Console.Write(new string('-', 8) + "+");
            }
            Console.WriteLine(new string('-', 9) + "+");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey();
        }
    }
}