using System;
using System.Text;

namespace PhotoStudio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool isRunning = true;

            while (isRunning)
            {
                ShowMenu();

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("\nПомилка: введіть коректне число!");
                    Pause();
                    continue;
                }

                Console.Clear();

                switch (choice)
                {
                    case 1: ShowAbout(); break;
                    case 2: RunPriceCalculation(); break;
                    case 3: RunTabulation(); break;
                    case 4: ShowTwoWayTable(); break;
                    case 0: isRunning = false; break;
                    default: ShowUnknownCommand(); break;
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
            Console.WriteLine("0. Вихід");
            Console.Write("\nОберіть пункт меню: ");
        }

        static void ShowUnknownCommand()
        {
            Console.WriteLine("Невідомий пункт меню.");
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

        // Метод тільки рахує та повертає значення (виведення — у місці виклику)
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
            double hours = 2.5;
            int extraPhotos = 15;

            double totalCost = CalculateSessionCost(hours, extraPhotos);

            Console.WriteLine($"Тривалість зйомки: {hours:F1} год");
            Console.WriteLine($"Додаткові оброблені фото: {extraPhotos} шт.");
            Console.WriteLine($"Загальна вартість замовлення: {totalCost:F2} грн");
            Pause();
        }

        static void RunTabulation()
        {
            TabulatePrice(1.0, 5.0, 0.5);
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
            Console.Write("Введіть кількість типів зйомки (рядків): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("\nПомилка: введіть додатне ціле число.");
                Pause();
                return;
            }

            Console.Write("Введіть кількість днів (стовпців): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0)
            {
                Console.WriteLine("\nПомилка: введіть додатне ціле число.");
                Pause();
                return;
            }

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