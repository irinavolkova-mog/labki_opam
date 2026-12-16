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

            const int Capacity = 100;

            int[] ids = new int[Capacity];
            string[] clients = new string[Capacity];
            int[] typeCodes = new int[Capacity];
            DateTime[] dates = new DateTime[Capacity];
            int[] durations = new int[Capacity];
            int[] processedPhotos = new int[Capacity];
            double[] prices = new double[Capacity];
            bool[] isDelivered = new bool[Capacity];

            int count = 0;
            int nextId = 1;

            double[] sessionPrices = new double[Capacity];
            int sessionCount = 0;

            bool isRunning = true;

            while (isRunning)
            {
                ShowMenu();
                int choice = ReadInt("\nОберіть пункт меню: ", 0, 18);

                Console.Clear();

                switch (choice)
                {
                    case 1: ShowAbout(); break;
                    case 2: RunPriceCalculation(); break;
                    case 3: RunTabulation(); break;
                    case 4: ShowTwoWayTable(); break;
                    case 5:
                        Console.WriteLine($"Лічильник у Main до заповнення: {sessionCount}");
                        int available = sessionPrices.Length - sessionCount;
                        if (available > 0)
                        {
                            int n = ReadInt($"Скільки значень додати (1 - {available}): ", 1, available);
                            double[] batch = new double[n];
                            for (int i = 0; i < n; i++)
                            {
                                batch[i] = ReadDouble($"Вартість фотосесії #{sessionCount + i + 1} (грн, 100 - 100000): ", 100.0, 100000.0);
                            }
                            FillSessionPrices(sessionPrices, ref sessionCount, batch);
                        }
                        else
                        {
                            Console.WriteLine("Масив уже повністю заповнений.");
                        }
                        Console.WriteLine($"Лічильник у Main після виклику: {sessionCount}");
                        Pause();
                        break;
                    case 6:
                        if (sessionCount < sessionPrices.Length)
                        {
                            double newValue = ReadDouble("Введіть вартість нової фотосесії (грн, 100 - 100000): ", 100.0, 100000.0);
                            AddSessionPrice(sessionPrices, ref sessionCount, newValue);
                        }
                        else
                        {
                            Console.WriteLine("Помилка: масив заповнений (максимум 100 елементів).");
                        }
                        Pause();
                        break;
                    case 7:
                        PrintSessionPrices(sessionPrices, sessionCount);
                        if (sessionCount > 0)
                        {
                            int numberToRemove = ReadInt($"Введіть номер елемента для видалення (1 - {sessionCount}): ", -100, 200);
                            RemoveAt(sessionPrices, ref sessionCount, numberToRemove - 1);
                        }
                        Pause();
                        break;
                    case 8:
                        PrintSessionPrices(sessionPrices, sessionCount);
                        Pause();
                        break;
                    case 9:
                        ShowStatistics(sessionPrices, sessionCount);
                        Pause();
                        break;
                    case 10:
                        RunValueVsReferenceDemo(sessionPrices, sessionCount);
                        Pause();
                        break;
                    case 11:
                        AddPhotoSession(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, ref count, ref nextId);
                        Pause();
                        break;
                    case 12:
                        PrintPhotoSessions(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, count);
                        Pause();
                        break;
                    case 13:
                        SeedDemoSessions(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, ref count, ref nextId);
                        Pause();
                        break;
                    case 14:
                        SearchSessionsByClient(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, count);
                        Pause();
                        break;
                    case 15:
                        SearchSessionsByPriceRange(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, count);
                        Pause();
                        break;
                    case 16:
                        EditPhotoSession(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, count);
                        Pause();
                        break;
                    case 17:
                        DeletePhotoSession(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, ref count);
                        Pause();
                        break;
                    case 18:
                        ShowStorageSummary(ids, prices, isDelivered, count);
                        Pause();
                        break;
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
            Console.WriteLine("5. Заповнити масив вартостей (кілька значень)");
            Console.WriteLine("6. Додати значення вартості");
            Console.WriteLine("7. Видалити вартість за номером");
            Console.WriteLine("8. Показати список вартостей");
            Console.WriteLine("9. Показати статистику вартостей");
            Console.WriteLine("10. Демонстрація: значимий vs посилальний тип");
            Console.WriteLine("11. Додати фотосесію (новий запис у сховище)");
            Console.WriteLine("12. Показати всі фотосесії (таблиця та підсумок)");
            Console.WriteLine("13. Заповнити сховище тестовими записами (6 шт.)");
            Console.WriteLine("14. Пошук фотосесій за клієнтом");
            Console.WriteLine("15. Пошук фотосесій за діапазоном ціни");
            Console.WriteLine("16. Змінити запис фотосесії за номером");
            Console.WriteLine("17. Видалити фотосесію за номером");
            Console.WriteLine("18. Підсумки");
            Console.WriteLine("0. Вихід");
        }

        // Усе рахується в одному циклі за один прохід масиву та віддається через out-параметри
        static bool CalculateStorageSummary(
            int[] ids,
            double[] prices,
            bool[] isDelivered,
            int count,
            out int completedCount,
            out int inProgressCount,
            out double maxPrice,
            out int maxId,
            out double minPrice,
            out int minId,
            out double averagePrice)
        {
            if (count <= 0)
            {
                completedCount = 0;
                inProgressCount = 0;
                maxPrice = 0;
                maxId = -1;
                minPrice = 0;
                minId = -1;
                averagePrice = 0;
                return false;
            }

            completedCount = 0;
            maxPrice = prices[0];
            maxId = ids[0];
            minPrice = prices[0];
            minId = ids[0];
            double totalSum = 0;

            for (int i = 0; i < count; i++)
            {
                if (isDelivered[i])
                {
                    completedCount++;
                }

                double currentPrice = prices[i];
                totalSum += currentPrice;

                if (currentPrice > maxPrice)
                {
                    maxPrice = currentPrice;
                    maxId = ids[i];
                }

                if (currentPrice < minPrice)
                {
                    minPrice = currentPrice;
                    minId = ids[i];
                }
            }

            inProgressCount = count - completedCount;
            averagePrice = totalSum / count;
            return true;
        }

        static void ShowStorageSummary(int[] ids, double[] prices, bool[] isDelivered, int count)
        {
            Console.WriteLine("=== ПІДСУМКИ ПО СХОВИЩУ ФОТОСТУДІЇ ===");

            if (!CalculateStorageSummary(
                ids,
                prices,
                isDelivered,
                count,
                out int completedCount,
                out int inProgressCount,
                out double maxPrice,
                out int maxId,
                out double minPrice,
                out int minId,
                out double averagePrice))
            {
                Console.WriteLine("Сховище порожнє (0 записів). Підсумки неможливо обчислити.");
                return;
            }

            Console.WriteLine($"Кількість записів: {count}");
            Console.WriteLine($"Підсумкова величина (статус замовлень): у роботі — {inProgressCount}, завершено (віддано) — {completedCount}");
            Console.WriteLine($"Найбільша ціна замовлення: {maxPrice:F2} грн (запис №{maxId})");
            Console.WriteLine($"Найменша ціна замовлення: {minPrice:F2} грн (запис №{minId})");
            Console.WriteLine($"Середня ціна замовлення: {averagePrice:F2} грн");
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        static void EditPhotoSession(
            int[] ids,
            string[] clients,
            int[] typeCodes,
            DateTime[] dates,
            int[] durations,
            int[] processedPhotos,
            double[] prices,
            bool[] isDelivered,
            int count)
        {
            Console.WriteLine("=== РЕДАГУВАННЯ ФОТОСЕСІЇ ===");
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає записів для редагування.");
                return;
            }

            int id = ReadInt("Введіть номер замовлення (№) для редагування: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Замовлення №{id} не знайдено.");
                return;
            }

            Console.WriteLine($"\nРедагування замовлення №{ids[index]} (натисніть Enter, щоб залишити поле без змін):\n");

            string newClient = ReadOptionalString($"Клієнт [{clients[index]}]: ", clients[index]);

            Console.WriteLine("Типи зйомки: 1 - Портретна, 2 - Сімейна, 3 - Весільна, 4 - Предметна, 5 - LoveStory, 6 - Репортаж");
            int newTypeCode = ReadOptionalInt($"Код типу зйомки [{typeCodes[index]} ({GetShootTypeName(typeCodes[index])})]: ", 1, 6, typeCodes[index]);

            DateTime newDate = ReadOptionalDate($"Дата зйомки [{dates[index]:dd.MM.yyyy}]: ", dates[index]);
            int newDuration = ReadOptionalInt($"Тривалість у годинах [{durations[index]}]: ", 1, 24, durations[index]);
            int newPhotos = ReadOptionalInt($"Кількість оброблених фото [{processedPhotos[index]}]: ", 0, 2000, processedPhotos[index]);
            double newPrice = ReadOptionalDouble($"Ціна замовлення (грн) [{prices[index]:F2}]: ", 100.0, 200000.0, prices[index]);
            bool newDelivered = ReadOptionalBool($"Чи віддано замовлення (1 - так, 0 - ні) [{(isDelivered[index] ? "1 - так" : "0 - ні")}]: ", isDelivered[index]);

            clients[index] = newClient;
            typeCodes[index] = newTypeCode;
            dates[index] = newDate;
            durations[index] = newDuration;
            processedPhotos[index] = newPhotos;
            prices[index] = newPrice;
            isDelivered[index] = newDelivered;

            Console.WriteLine($"\nЗамовлення №{ids[index]} успішно оновлено.");
        }

        static void DeletePhotoSession(
            int[] ids,
            string[] clients,
            int[] typeCodes,
            DateTime[] dates,
            int[] durations,
            int[] processedPhotos,
            double[] prices,
            bool[] isDelivered,
            ref int count)
        {
            Console.WriteLine("=== ВИДАЛЕННЯ ФОТОСЕСІЇ ===");
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Введіть номер замовлення (№) для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Замовлення №{id} немає.");
                return;
            }

            Console.Write($"Видалити замовлення №{id} ({clients[index]}, {prices[index]:F2} грн)? (так/ні): ");
            string answer = Console.ReadLine()?.Trim().ToLower() ?? "";
            if (answer != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                clients[i] = clients[i + 1];
                typeCodes[i] = typeCodes[i + 1];
                dates[i] = dates[i + 1];
                durations[i] = durations[i + 1];
                processedPhotos[i] = processedPhotos[i + 1];
                prices[i] = prices[i + 1];
                isDelivered[i] = isDelivered[i + 1];
            }

            int last = count - 1;
            ids[last] = 0;
            clients[last] = null;
            typeCodes[last] = 0;
            dates[last] = default;
            durations[last] = 0;
            processedPhotos[last] = 0;
            prices[last] = 0;
            isDelivered[last] = false;

            count--;
            Console.WriteLine($"Замовлення №{id} видалено. Лишилося записів: {count}.");
        }

        static string ReadOptionalString(string prompt, string currentValue)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Trim() ?? "";
            return input.Length == 0 ? currentValue : input;
        }

        static int ReadOptionalInt(string prompt, int min, int max, int currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim() ?? "";
                if (input.Length == 0)
                {
                    return currentValue;
                }

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введено не ціле число. Спробуйте ще раз або натисніть Enter.");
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

        static double ReadOptionalDouble(string prompt, double min, double max, double currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim() ?? "";
                if (input.Length == 0)
                {
                    return currentValue;
                }

                string normalized = input.Replace(',', '.');
                if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                {
                    Console.WriteLine("Помилка: введено не число. Спробуйте ще раз або натисніть Enter.");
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

        static DateTime ReadOptionalDate(string prompt, DateTime currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim() ?? "";
                if (input.Length == 0)
                {
                    return currentValue;
                }

                if (DateTime.TryParse(input, CultureInfo.GetCultureInfo("uk-UA"), DateTimeStyles.None, out DateTime date) ||
                    DateTime.TryParse(input, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                {
                    return date.Date;
                }

                Console.WriteLine("Помилка: некоректний формат дати. Спробуйте ще раз або натисніть Enter.");
            }
        }

        static bool ReadOptionalBool(string prompt, bool currentValue)
        {
            int currentInt = currentValue ? 1 : 0;
            int res = ReadOptionalInt(prompt, 0, 1, currentInt);
            return res == 1;
        }

        static string GetShootTypeName(int code)
        {
            switch (code)
            {
                case 1: return "Портретна";
                case 2: return "Сімейна";
                case 3: return "Весільна";
                case 4: return "Предметна";
                case 5: return "LoveStory";
                case 6: return "Репортаж";
                default: return "Невідомо";
            }
        }

        static void PrintTableHeader()
        {
            string divider = "+------+----------------------+--------------+------------+-------+-------+------------+-------------+";
            Console.WriteLine(divider);
            Console.WriteLine($"| {"№",4} | {"Клієнт",-20} | {"Тип зйомки",-12} | {"Дата",-10} | {"Год.",5} | {"Фото",5} | {"Ціна (грн)",10} | {"Статус",-11} |");
            Console.WriteLine(divider);
        }

        static void PrintTableRow(int id, string client, int typeCode, DateTime date, int duration, int photos, double price, bool delivered)
        {
            string clientDisplay = client.Length > 20 ? client.Substring(0, 17) + "..." : client;
            string typeName = $"{typeCode}-{GetShootTypeName(typeCode)}";
            if (typeName.Length > 12) typeName = typeName.Substring(0, 12);
            string statusText = delivered ? "Віддано" : "У роботі";

            Console.WriteLine($"| {id,4} | {clientDisplay,-20} | {typeName,-12} | {date:dd.MM.yyyy} | {duration,5} | {photos,5} | {price,10:F2} | {statusText,-11} |");
        }

        static void PrintTableFooter()
        {
            Console.WriteLine("+------+----------------------+--------------+------------+-------+-------+------------+-------------+");
        }

        static void SearchSessionsByClient(
            int[] ids,
            string[] clients,
            int[] typeCodes,
            DateTime[] dates,
            int[] durations,
            int[] processedPhotos,
            double[] prices,
            bool[] isDelivered,
            int count)
        {
            Console.WriteLine("=== ПОШУК ФОТОСЕСІЙ ЗА КЛІЄНТОМ ===");
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає записів для пошуку.");
                return;
            }

            string query = ReadNonEmptyString("Введіть частину імені або прізвища клієнта: ");
            int foundCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (clients[i].IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (foundCount == 0)
                    {
                        Console.WriteLine();
                        PrintTableHeader();
                    }

                    PrintTableRow(ids[i], clients[i], typeCodes[i], dates[i], durations[i], processedPhotos[i], prices[i], isDelivered[i]);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"\nЗа запитом «{query}» нічого не знайдено.");
            }
            else
            {
                PrintTableFooter();
                Console.WriteLine($"Знайдено записів: {foundCount}");
            }
        }

        static void SearchSessionsByPriceRange(
            int[] ids,
            string[] clients,
            int[] typeCodes,
            DateTime[] dates,
            int[] durations,
            int[] processedPhotos,
            double[] prices,
            bool[] isDelivered,
            int count)
        {
            Console.WriteLine("=== ПОШУК ФОТОСЕСІЙ ЗА ДІАПАЗОНОМ ЦІНИ ===");
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає записів для пошуку.");
                return;
            }

            double minPrice = ReadDouble("Введіть нижню межу ціни (грн, від 0): ", 0.0, 200000.0);
            double maxPrice = ReadDouble($"Введіть верхню межу ціни (грн, від {minPrice} до 200000): ", minPrice, 200000.0);

            int foundCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (prices[i] >= minPrice && prices[i] <= maxPrice)
                {
                    if (foundCount == 0)
                    {
                        Console.WriteLine();
                        PrintTableHeader();
                    }

                    PrintTableRow(ids[i], clients[i], typeCodes[i], dates[i], durations[i], processedPhotos[i], prices[i], isDelivered[i]);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"\nФотосесій із ціною від {minPrice:F2} до {maxPrice:F2} грн не знайдено.");
            }
            else
            {
                PrintTableFooter();
                Console.WriteLine($"Знайдено записів у діапазоні [{minPrice:F2}; {maxPrice:F2}] грн: {foundCount}");
            }
        }

        static void AddPhotoSession(
            int[] ids,
            string[] clients,
            int[] typeCodes,
            DateTime[] dates,
            int[] durations,
            int[] processedPhotos,
            double[] prices,
            bool[] isDelivered,
            ref int count,
            ref int nextId)
        {
            Console.WriteLine("=== ДОДАВАННЯ НОВОЇ ФОТОСЕСІЇ ===");

            if (count >= ids.Length)
            {
                Console.WriteLine("Помилка: сховище переповнене (максимум 100 записів). Додавання неможливе.");
                return;
            }

            string client = ReadNonEmptyString("Введіть ім'я та прізвище клієнта: ");

            Console.WriteLine("Довідник типів зйомки: 1 - Портретна, 2 - Сімейна, 3 - Весільна, 4 - Предметна, 5 - LoveStory, 6 - Репортаж");
            int typeCode = ReadInt("Введіть код типу зйомки (1 - 6): ", 1, 6);
            DateTime date = ReadDate("Введіть дату зйомки (рррр-мм-дд або дд.мм.рррр): ");
            int duration = ReadInt("Введіть тривалість у годинах (1 - 24): ", 1, 24);
            int photos = ReadInt("Введіть кількість оброблених фото (0 - 2000): ", 0, 2000);
            double price = ReadDouble("Введіть ціну замовлення (грн, 100 - 200000): ", 100.0, 200000.0);
            bool delivered = ReadBool("Чи віддано замовлення клієнту? (1 - так, 0 - ні): ");

            ids[count] = nextId;
            clients[count] = client;
            typeCodes[count] = typeCode;
            dates[count] = date;
            durations[count] = duration;
            processedPhotos[count] = photos;
            prices[count] = price;
            isDelivered[count] = delivered;

            count++;
            nextId++;

            Console.WriteLine($"\nЗапис успішно додано! Призначений номер замовлення: №{ids[count - 1]}");
        }

        static int CountCompletedOrders(bool[] isDelivered, int count)
        {
            if (count <= 0)
            {
                return 0;
            }

            int completed = 0;
            for (int i = 0; i < count; i++)
            {
                if (isDelivered[i])
                {
                    completed++;
                }
            }

            return completed;
        }

        static void PrintPhotoSessions(
            int[] ids,
            string[] clients,
            int[] typeCodes,
            DateTime[] dates,
            int[] durations,
            int[] processedPhotos,
            double[] prices,
            bool[] isDelivered,
            int count)
        {
            Console.WriteLine("=== СПИСОК ФОТОСЕСІЙ СТУДІЇ ===");

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Замовлень у роботі: 0, завершено: 0.");
                return;
            }

            PrintTableHeader();

            for (int i = 0; i < count; i++)
            {
                PrintTableRow(ids[i], clients[i], typeCodes[i], dates[i], durations[i], processedPhotos[i], prices[i], isDelivered[i]);
            }

            PrintTableFooter();
            Console.WriteLine($"Усього записів у сховищі: {count}");

            int completedCount = CountCompletedOrders(isDelivered, count);
            int inProgressCount = count - completedCount;
            Console.WriteLine($"Підсумок за темою: замовлень у роботі — {inProgressCount}, завершено (віддано) — {completedCount}.");
        }

        static void SeedDemoSessions(
            int[] ids,
            string[] clients,
            int[] typeCodes,
            DateTime[] dates,
            int[] durations,
            int[] processedPhotos,
            double[] prices,
            bool[] isDelivered,
            ref int count,
            ref int nextId)
        {
            Console.WriteLine("=== ЗАПОВНЕННЯ ТЕСТОВИМИ ДАНИМИ ===");

            string[] demoClients = { "Олена Коваленко", "Андрій Мельник", "Ірина Шевченко", "Максим Бондаренко", "Наталія Ткаченко", "Дмитро Савченко" };
            int[] demoCodes = { 1, 3, 2, 4, 5, 6 };
            DateTime[] demoDates =
            {
                new DateTime(2026, 12, 10),
                new DateTime(2026, 12, 12),
                new DateTime(2026, 12, 14),
                new DateTime(2026, 12, 15),
                new DateTime(2026, 12, 16),
                new DateTime(2026, 12, 18)
            };
            int[] demoDurations = { 2, 6, 3, 2, 2, 4 };
            int[] demoPhotos = { 25, 180, 45, 30, 0, 0 };
            double[] demoPrices = { 2100.0, 5200.0, 2750.0, 2100.0, 2100.0, 3400.0 };
            bool[] demoDelivered = { true, true, true, false, false, false };

            int added = 0;
            for (int i = 0; i < demoClients.Length; i++)
            {
                if (count >= ids.Length)
                {
                    Console.WriteLine("Досягнуто максимальної місткості сховища (100 записів).");
                    break;
                }

                ids[count] = nextId;
                clients[count] = demoClients[i];
                typeCodes[count] = demoCodes[i];
                dates[count] = demoDates[i];
                durations[count] = demoDurations[i];
                processedPhotos[count] = demoPhotos[i];
                prices[count] = demoPrices[i];
                isDelivered[count] = demoDelivered[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Успішно додано {added} тестових записів. Поточна кількість у сховищі: {count}.");
        }

        static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim() ?? "";
                if (input.Length > 0)
                {
                    return input;
                }
                Console.WriteLine("Помилка: рядок не може бути порожнім. Спробуйте ще раз.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim() ?? "";
                if (DateTime.TryParse(input, CultureInfo.GetCultureInfo("uk-UA"), DateTimeStyles.None, out DateTime date) ||
                    DateTime.TryParse(input, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                {
                    return date.Date;
                }
                Console.WriteLine("Помилка: некоректний формат дати. Введіть, наприклад, 25.12.2026 або 2026-12-25.");
            }
        }

        static bool ReadBool(string prompt)
        {
            int val = ReadInt(prompt, 0, 1);
            return val == 1;
        }

        static void FillSessionPrices(double[] values, ref int count, double[] newValues)
        {
            for (int i = 0; i < newValues.Length && count < values.Length; i++)
            {
                values[count] = newValues[i];
                count++;
            }
        }

        static void AddSessionPrice(double[] values, ref int count, double newValue)
        {
            if (count >= values.Length)
            {
                Console.WriteLine("Помилка: масив переповнений.");
                return;
            }

            values[count] = newValue;
            count++;
            Console.WriteLine($"Замовлення вартістю {newValue:F2} грн додано під №{count}.");
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine($"Помилка: неправильний номер елемента ({index + 1}). Видалення скасовано.");
                return;
            }

            double removedValue = values[index];

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            values[count - 1] = 0;
            count--;

            Console.WriteLine($"Елемент №{index + 1} ({removedValue:F2} грн) успішно видалено.");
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

        static void ShowStatistics(double[] values, int count)
        {
            Console.WriteLine("=== СТАТИСТИКА ЗАМОВЛЕНЬ ФОТОСТУДІЇ ===");
            if (count == 0)
            {
                Console.WriteLine("Список порожній. Немає даних для розрахунку статистики.");
                return;
            }

            double sum = 0;
            double minPrice = values[0];
            int minNumber = 1;

            for (int i = 0; i < count; i++)
            {
                sum += values[i];
                if (values[i] < minPrice)
                {
                    minPrice = values[i];
                    minNumber = i + 1;
                }
            }

            FindMaxSessionPrice(values, count, out double maxPrice, out int maxNumber);
            double average = sum / count;

            Console.WriteLine($"Кількість збережених замовлень: {count}");
            Console.WriteLine($"Загальна сума: {sum:F2} грн");
            Console.WriteLine($"Середня вартість фотосесії: {average:F2} грн");
            Console.WriteLine($"Мінімальна вартість: {minPrice:F2} грн (№{minNumber})");
            Console.WriteLine($"Максимальна вартість: {maxPrice:F2} грн (№{maxNumber})");
        }

        static void TryModifyValueType(int countCopy)
        {
            countCopy += 10;
        }

        static void ModifyReferenceType(double[] values, int count)
        {
            if (count > 0)
            {
                values[0] += 100.0;
            }
        }

        static void RunValueVsReferenceDemo(double[] values, int count)
        {
            Console.WriteLine("=== ЗВІТ: ЗНАЧИМИЙ (int) VS ПОСИЛАЛЬНИЙ (double[]) ТИП ===\n");

            int demoCount = count;
            Console.WriteLine("1. Значимий тип (int без ref):");
            Console.WriteLine($"   До виклику методу: demoCount = {demoCount}");
            TryModifyValueType(demoCount);
            Console.WriteLine($"   Після виклику методу (+10 усередині): demoCount = {demoCount} (не змінився!)\n");

            Console.WriteLine("2. Посилальний тип (масив double[]):");
            if (count > 0)
            {
                Console.WriteLine($"   До виклику методу: values[0] = {values[0]:F2} грн");
                ModifyReferenceType(values, count);
                Console.WriteLine($"   Після виклику методу (+100 грн усередині): values[0] = {values[0]:F2} грн (змінився в оригіналі!)");
                values[0] -= 100.0;
            }
            else
            {
                Console.WriteLine("   Спочатку додайте хоча б 1 елемент у масив, щоб побачити зміну елемента.");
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