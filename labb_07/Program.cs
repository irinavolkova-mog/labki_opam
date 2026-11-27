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
                Console.Clear();
                Console.WriteLine("=== ФОТОСТУДІЯ: ГОЛОВНЕ МЕНЮ ===");
                Console.WriteLine("1. Довідка");
                Console.WriteLine("2. Табулювання вартості");
                Console.WriteLine("3. Таблиця завантаженості");
                Console.WriteLine("0. Вихід");
                Console.Write("\nОберіть пункт меню: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("\nПомилка: введіть коректне число!");
                    Pause();
                    continue;
                }

                Console.Clear();

                switch (choice)
                {
                    case 1:
                        ShowAbout();
                        Pause();
                        break;
                    case 2:
                        Console.WriteLine("Пункт «Табулювання вартості» ще не реалізовано.");
                        Pause();
                        break;
                    case 3:
                        Console.WriteLine("Пункт «Таблиця завантаженості» ще не реалізовано.");
                        Pause();
                        break;
                    case 0:
                        isRunning = false;
                        Console.WriteLine("Роботу завершено.");
                        break;
                    default:
                        Console.WriteLine("Невідомий пункт меню.");
                        Pause();
                        break;
                }
            }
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
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey();
        }
    }
}