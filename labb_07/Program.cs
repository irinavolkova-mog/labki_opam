using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PhotoStudio
{
    internal class Program
    {
        const string RoleAdmin = "адміністратор";
        const string RoleUser = "користувач";

        const string ShootTypesFile = "shoot_types.txt";
        const string UsersFile = "users.txt";
        const string SessionsFile = "sessions.txt";

        const string CsvSep = ";";
        const string SessionsCsvFile = "sessions.csv";

        static string PathTo(string fileName)
        {
            string folder = Path.Combine(AppContext.BaseDirectory, "data");
            return Path.Combine(folder, fileName);
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int Capacity = 100;
            const int TypeCapacity = 50;
            const int UserCapacity = 50;

            int[] userIds = new int[UserCapacity];
            string[] userLogins = new string[UserCapacity];
            string[] userPasswordHashes = new string[UserCapacity];
            string[] userRoles = new string[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;

            int[] typeIds = new int[TypeCapacity];
            string[] typeNames = new string[TypeCapacity];
            bool[] typeActive = new bool[TypeCapacity];
            int typeCount = 0;
            int nextTypeId = 1;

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

            Console.WriteLine("=== ШЛЯХИ ДО ФАЙЛІВ ДАНИХ ===");
            Console.WriteLine($"Довідник:    {PathTo(ShootTypesFile)}");
            Console.WriteLine($"Користувачі: {PathTo(UsersFile)}");
            Console.WriteLine($"Фотосесії:   {PathTo(SessionsFile)}");
            Console.WriteLine($"CSV файл:    {PathTo(SessionsCsvFile)}\n");

            LoadAll(
                typeIds, typeNames, typeActive, ref typeCount, ref nextTypeId,
                userIds, userLogins, userPasswordHashes, userRoles, ref userCount, ref nextUserId,
                ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, ref count, ref nextId);

            if (typeCount == 0)
            {
                InitDefaultShootTypes(typeIds, typeNames, typeActive, ref typeCount, ref nextTypeId);
            }
            if (userCount == 0)
            {
                InitDefaultAdmin(userIds, userLogins, userPasswordHashes, userRoles, ref userCount, ref nextUserId);
            }

            Pause();

            bool isAppRunning = true;

            while (isAppRunning)
            {
                int currentUserIndex = AuthenticateLoop(userIds, userLogins, userPasswordHashes, userRoles, ref userCount, ref nextUserId);
                if (currentUserIndex == -1)
                {
                    break;
                }

                bool isLoggedIn = true;
                while (isLoggedIn)
                {
                    string currentLogin = userLogins[currentUserIndex];
                    string currentRole = userRoles[currentUserIndex];

                    ShowMenu(currentLogin, currentRole);
                    int choice = ReadInt("\nОберіть пункт меню: ", 0, 30);

                    Console.Clear();

                    switch (choice)
                    {
                        case 1: ShowAbout(); break;
                        case 2: RunPriceCalculation(currentRole); break;
                        case 3: RunTabulation(currentRole); break;
                        case 4: ShowTwoWayTable(currentRole); break;
                        case 5:
                            if (!RequireAdmin(currentRole)) { Pause(); break; }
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
                            if (!RequireAdmin(currentRole)) { Pause(); break; }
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
                            if (!RequireAdmin(currentRole)) { Pause(); break; }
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
                            if (!RequireAdmin(currentRole)) { Pause(); break; }
                            RunValueVsReferenceDemo(sessionPrices, sessionCount);
                            Pause();
                            break;
                        case 11:
                            AddPhotoSession(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, ref count, ref nextId, typeIds, typeNames, typeActive, typeCount, currentRole);
                            Pause();
                            break;
                        case 12:
                            PrintPhotoSessions(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, count, typeIds, typeNames, typeCount);
                            Pause();
                            break;
                        case 13:
                            SeedDemoSessions(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, ref count, ref nextId, currentRole);
                            Pause();
                            break;
                        case 14:
                            SearchSessionsByClient(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, count, typeIds, typeNames, typeCount);
                            Pause();
                            break;
                        case 15:
                            SearchSessionsByPriceRange(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, count, typeIds, typeNames, typeCount);
                            Pause();
                            break;
                        case 16:
                            EditPhotoSession(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, count, typeIds, typeNames, typeActive, typeCount, currentRole);
                            Pause();
                            break;
                        case 17:
                            DeletePhotoSession(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, ref count, currentRole);
                            Pause();
                            break;
                        case 18:
                            ShowStorageSummary(ids, prices, isDelivered, count);
                            Pause();
                            break;
                        case 19:
                            PrintShootTypes(typeIds, typeNames, typeActive, typeCount);
                            Pause();
                            break;
                        case 20:
                            AddShootType(typeIds, typeNames, typeActive, ref typeCount, ref nextTypeId, currentRole);
                            Pause();
                            break;
                        case 21:
                            ToggleShootTypeActive(typeIds, typeNames, typeActive, typeCount, currentRole);
                            Pause();
                            break;
                        case 22:
                            RunPivotTable(typeIds, typeNames, typeCount, typeCodes, dates, prices, count);
                            Pause();
                            break;
                        case 23:
                            SearchSessionsMultiField(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, count, typeIds, typeNames, typeCount);
                            Pause();
                            break;
                        case 24:
                            RunEncodingExperiment();
                            Pause();
                            break;
                        case 25:
                            ChangePassword(userLogins, userPasswordHashes, currentUserIndex);
                            Pause();
                            break;
                        case 26:
                            isLoggedIn = false;
                            break;
                        case 27:
                            SaveAll(
                                typeIds, typeNames, typeActive, typeCount,
                                userIds, userLogins, userPasswordHashes, userRoles, userCount,
                                ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, count);
                            Pause();
                            break;
                        case 28:
                            LoadAll(
                                typeIds, typeNames, typeActive, ref typeCount, ref nextTypeId,
                                userIds, userLogins, userPasswordHashes, userRoles, ref userCount, ref nextUserId,
                                ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, ref count, ref nextId);
                            Pause();
                            break;
                        case 29:
                            ExportSessionsCsv(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, count);
                            Pause();
                            break;
                        case 30:
                            if (!RequireAdmin(currentRole)) { Pause(); break; }
                            ImportSessionsCsv(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, ref count, ref nextId);
                            Pause();
                            break;
                        case 0:
                            isLoggedIn = false;
                            isAppRunning = false;
                            break;
                    }
                }
            }

            Console.WriteLine("Роботу завершено.");
        }

        // --- Експорт та імпорт CSV ---

        static string CsvEscape(string value)
        {
            string s = value ?? string.Empty;
            if (s.Contains(CsvSep) || s.Contains('"') || s.Contains('\n') || s.Contains('\r'))
            {
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            }
            return s;
        }

        static string[] SplitCsvLine(string line, char separator)
        {
            List<string> result = new List<string>();
            StringBuilder current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            current.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == separator)
                    {
                        result.Add(current.ToString());
                        current.Clear();
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
            }

            result.Add(current.ToString());
            return result.ToArray();
        }

        static bool ExportSessionsCsv(
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, int count)
        {
            Console.WriteLine("=== ЕКСПОРТ ФОТОСЕСІЙ У CSV ===");
            string path = PathTo(SessionsCsvFile);

            try
            {
                string? dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                string[] lines = new string[count + 1];
                lines[0] = string.Join(CsvSep, "Id", "Client", "TypeCode", "Date", "Duration", "ProcessedPhotos", "Price", "IsDelivered");

                for (int i = 0; i < count; i++)
                {
                    lines[i + 1] = string.Join(
                        CsvSep,
                        ids[i].ToString(CultureInfo.InvariantCulture),
                        CsvEscape(clients[i]),
                        typeCodes[i].ToString(CultureInfo.InvariantCulture),
                        dates[i].ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                        durations[i].ToString(CultureInfo.InvariantCulture),
                        processedPhotos[i].ToString(CultureInfo.InvariantCulture),
                        prices[i].ToString("F2", CultureInfo.InvariantCulture),
                        isDelivered[i].ToString());
                }

                File.WriteAllLines(path, lines, new UTF8Encoding(true));
                Console.WriteLine($"Успішно експортовано {count} запис(ів) у файл:\n{path}");
                return true;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Помилка: не знайдено папку для збереження файлу {path}.");
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Помилка: немає прав на запис у файл {path}.");
                return false;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка вводу-виводу під час запису {SessionsCsvFile}. Можливо, файл відкрито в Excel або іншій програмі. Деталі: {ex.Message}");
                return false;
            }
        }

        static void ImportSessionsCsv(
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered,
            ref int count, ref int nextId)
        {
            Console.WriteLine("=== ІМПОРТ ФОТОСЕСІЙ З CSV ===");
            string path = PathTo(SessionsCsvFile);

            Console.WriteLine("Оберіть режим імпорту:");
            Console.WriteLine("  1. Додати прочитані записи до наявних");
            Console.WriteLine("  2. Замінити наявне сховище даними з файлу");
            bool replaceAll = ReadInt("Ваш вибір (1 - 2): ", 1, 2) == 2;

            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);

                if (lines.Length <= 1)
                {
                    Console.WriteLine("Файл CSV порожній або містить лише заголовок.");
                    return;
                }

                if (replaceAll)
                {
                    count = 0;
                    nextId = 1;
                }

                int maxId = 0;
                for (int i = 0; i < count; i++)
                {
                    if (ids[i] > maxId) maxId = ids[i];
                }

                int readCount = 0;
                int acceptedCount = 0;
                int rejectedCount = 0;
                int overflowCount = 0;
                List<string> rejectedDetails = new List<string>();

                char sepChar = CsvSep[0];

                for (int i = 1; i < lines.Length; i++)
                {
                    string rawLine = lines[i];
                    int lineNumber = i + 1;

                    if (string.IsNullOrWhiteSpace(rawLine))
                    {
                        continue;
                    }

                    readCount++;

                    if (count >= ids.Length)
                    {
                        overflowCount++;
                        continue;
                    }

                    string[] parts = SplitCsvLine(rawLine, sepChar);
                    if (parts.Length != 8)
                    {
                        rejectedCount++;
                        rejectedDetails.Add($"Рядок {lineNumber}: очікувалося 8 полів, отримано {parts.Length}.");
                        continue;
                    }

                    bool okId = int.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id);
                    string client = Normalize(parts[1]);
                    bool okType = int.TryParse(parts[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int typeCode);
                    bool okDate = DateTime.TryParseExact(parts[3].Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date);
                    bool okDur = int.TryParse(parts[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int duration);
                    bool okPhotos = int.TryParse(parts[5].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int photos);
                    bool okPrice = double.TryParse(parts[6].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double price);
                    bool okDeliv = bool.TryParse(parts[7].Trim(), out bool delivered);

                    if (!okId || id <= 0)
                    {
                        rejectedCount++;
                        rejectedDetails.Add($"Рядок {lineNumber}: некоректний Id «{parts[0]}».");
                        continue;
                    }
                    if (client.Length == 0)
                    {
                        rejectedCount++;
                        rejectedDetails.Add($"Рядок {lineNumber}: порожнє ім'я клієнта.");
                        continue;
                    }
                    if (!okType || typeCode <= 0)
                    {
                        rejectedCount++;
                        rejectedDetails.Add($"Рядок {lineNumber}: некоректний код типу зйомки «{parts[2]}».");
                        continue;
                    }
                    if (!okDate)
                    {
                        rejectedCount++;
                        rejectedDetails.Add($"Рядок {lineNumber}: некоректна дата «{parts[3]}» (очікується yyyy-MM-dd).");
                        continue;
                    }
                    if (!okDur || duration < 1 || duration > 24)
                    {
                        rejectedCount++;
                        rejectedDetails.Add($"Рядок {lineNumber}: некоректна тривалість «{parts[4]}».");
                        continue;
                    }
                    if (!okPhotos || photos < 0 || photos > 2000)
                    {
                        rejectedCount++;
                        rejectedDetails.Add($"Рядок {lineNumber}: некоректна кількість фото «{parts[5]}».");
                        continue;
                    }
                    if (!okPrice || price < 100.0 || price > 200000.0)
                    {
                        rejectedCount++;
                        rejectedDetails.Add($"Рядок {lineNumber}: некоректна ціна «{parts[6]}».");
                        continue;
                    }
                    if (!okDeliv)
                    {
                        rejectedCount++;
                        rejectedDetails.Add($"Рядок {lineNumber}: некоректний статус «{parts[7]}».");
                        continue;
                    }

                    ids[count] = id;
                    clients[count] = client;
                    typeCodes[count] = typeCode;
                    dates[count] = date;
                    durations[count] = duration;
                    processedPhotos[count] = photos;
                    prices[count] = price;
                    isDelivered[count] = delivered;

                    if (id > maxId) maxId = id;
                    count++;
                    acceptedCount++;
                }

                nextId = maxId + 1;

                Console.WriteLine("\n=== ЗВІТ ПРО ІМПОРТ ===");
                Console.WriteLine($"Прочитано рядків даних: {readCount}");
                Console.WriteLine($"Прийнято записів:       {acceptedCount}");
                Console.WriteLine($"Відкинуто (биті):       {rejectedCount}");
                if (overflowCount > 0)
                {
                    Console.WriteLine($"Поза межами сховища:    {overflowCount} (максимальна місткість: {ids.Length})");
                }

                if (rejectedDetails.Count > 0)
                {
                    Console.WriteLine("\nПерелік відкинутих рядків:");
                    foreach (string detail in rejectedDetails)
                    {
                        Console.WriteLine($"  - {detail}");
                    }
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Помилка: файл {SessionsCsvFile} не знайдено за шляхом {path}.");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Помилка: папку з даними не знайдено за шляхом {path}.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Помилка: немає прав на читання файлу {path}.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка читання файлу {SessionsCsvFile}. Можливо, файл відкрито в Excel або іншій програмі. Деталі: {ex.Message}");
            }
        }

        // --- Збереження та завантаження файлів ---

        static bool SaveAll(
            int[] typeIds, string[] typeNames, bool[] typeActive, int typeCount,
            int[] userIds, string[] userLogins, string[] userPasswordHashes, string[] userRoles, int userCount,
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, int count)
        {
            Console.WriteLine("=== ЗБЕРЕЖЕННЯ ВСІХ ДАНИХ ===");
            bool okTypes = SaveShootTypes(typeIds, typeNames, typeActive, typeCount);
            bool okUsers = SaveUsers(userIds, userLogins, userPasswordHashes, userRoles, userCount);
            bool okSessions = SaveSessions(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, count);
            return okTypes && okUsers && okSessions;
        }

        static void LoadAll(
            int[] typeIds, string[] typeNames, bool[] typeActive, ref int typeCount, ref int nextTypeId,
            int[] userIds, string[] userLogins, string[] userPasswordHashes, string[] userRoles, ref int userCount, ref int nextUserId,
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, ref int count, ref int nextId)
        {
            Console.WriteLine("=== ЗАВАНТАЖЕННЯ ВСІХ ДАНИХ ===");
            LoadShootTypes(typeIds, typeNames, typeActive, ref typeCount, ref nextTypeId);
            LoadUsers(userIds, userLogins, userPasswordHashes, userRoles, ref userCount, ref nextUserId);
            LoadSessions(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, ref count, ref nextId);
        }

        static bool SaveShootTypes(int[] typeIds, string[] typeNames, bool[] typeActive, int typeCount)
        {
            string path = PathTo(ShootTypesFile);
            try
            {
                string? dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                string[] lines = new string[typeCount];
                for (int i = 0; i < typeCount; i++)
                {
                    string safeName = (typeNames[i] ?? string.Empty).Replace(";", ",");
                    lines[i] = $"{typeIds[i]};{safeName};{typeActive[i]}";
                }

                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Довідник типів зйомки: збережено {typeCount} позицій.");
                return true;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Помилка: не знайдено папку для збереження {ShootTypesFile}.");
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Помилка: немає прав на запис у файл {ShootTypesFile}.");
                return false;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка збереження файлу {ShootTypesFile}: {ex.Message}");
                return false;
            }
        }

        static bool LoadShootTypes(int[] typeIds, string[] typeNames, bool[] typeActive, ref int typeCount, ref int nextTypeId)
        {
            string path = PathTo(ShootTypesFile);
            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл {ShootTypesFile} ще не створено. Завантаження пропущено.");
                return false;
            }

            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                typeCount = 0;
                int maxId = 0;
                int skipped = 0;

                foreach (string rawLine in lines)
                {
                    if (string.IsNullOrWhiteSpace(rawLine)) continue;
                    if (typeCount >= typeIds.Length)
                    {
                        Console.WriteLine($"Увага: досягнуто межі довідника ({typeIds.Length}). Завантаження зупинено.");
                        break;
                    }

                    string[] parts = rawLine.Split(';');
                    if (parts.Length != 3) { skipped++; continue; }

                    bool okId = int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id);
                    string name = Normalize(parts[1]);
                    bool okActive = bool.TryParse(parts[2], out bool active);

                    if (!okId || name.Length == 0 || !okActive) { skipped++; continue; }

                    typeIds[typeCount] = id;
                    typeNames[typeCount] = name;
                    typeActive[typeCount] = active;
                    if (id > maxId) maxId = id;
                    typeCount++;
                }

                nextTypeId = maxId + 1;
                Console.WriteLine($"Довідник типів зйомки: завантажено {typeCount} позицій (пропущено некоректних: {skipped}).");
                return true;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Файл {ShootTypesFile} не знайдено.");
                return false;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Не знайдено папку з файлом {ShootTypesFile}.");
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Немає прав на читання файлу {ShootTypesFile}.");
                return false;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка читання файлу {ShootTypesFile}: {ex.Message}");
                return false;
            }
        }

        static bool SaveUsers(int[] userIds, string[] userLogins, string[] userPasswordHashes, string[] userRoles, int userCount)
        {
            string path = PathTo(UsersFile);
            try
            {
                string? dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                string[] lines = new string[userCount];
                for (int i = 0; i < userCount; i++)
                {
                    string safeLogin = (userLogins[i] ?? string.Empty).Replace(";", ",");
                    lines[i] = $"{userIds[i]};{safeLogin};{userPasswordHashes[i]};{userRoles[i]}";
                }

                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Користувачі: збережено {userCount} запис(ів).");
                return true;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Помилка: не знайдено папку для збереження {UsersFile}.");
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Помилка: немає прав на запис у файл {UsersFile}.");
                return false;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка збереження файлу {UsersFile}: {ex.Message}");
                return false;
            }
        }

        static bool LoadUsers(int[] userIds, string[] userLogins, string[] userPasswordHashes, string[] userRoles, ref int userCount, ref int nextUserId)
        {
            string path = PathTo(UsersFile);
            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл {UsersFile} ще не створено. Завантаження пропущено.");
                return false;
            }

            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                userCount = 0;
                int maxId = 0;
                int skipped = 0;

                foreach (string rawLine in lines)
                {
                    if (string.IsNullOrWhiteSpace(rawLine)) continue;
                    if (userCount >= userIds.Length)
                    {
                        Console.WriteLine($"Увага: досягнуто межі сховища користувачів ({userIds.Length}). Завантаження зупинено.");
                        break;
                    }

                    string[] parts = rawLine.Split(';');
                    if (parts.Length != 4) { skipped++; continue; }

                    bool okId = int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id);
                    string login = Normalize(parts[1]);
                    string hash = parts[2];
                    string role = parts[3];

                    if (!okId || login.Length == 0 || string.IsNullOrWhiteSpace(hash) || string.IsNullOrWhiteSpace(role)) { skipped++; continue; }

                    userIds[userCount] = id;
                    userLogins[userCount] = login;
                    userPasswordHashes[userCount] = hash;
                    userRoles[userCount] = role;
                    if (id > maxId) maxId = id;
                    userCount++;
                }

                nextUserId = maxId + 1;
                Console.WriteLine($"Користувачі: завантажено {userCount} запис(ів) (пропущено некоректних: {skipped}).");
                return true;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Файл {UsersFile} не знайдено.");
                return false;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Не знайдено папку з файлом {UsersFile}.");
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Немає прав на читання файлу {UsersFile}.");
                return false;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка читання файлу {UsersFile}: {ex.Message}");
                return false;
            }
        }

        static bool SaveSessions(
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, int count)
        {
            string path = PathTo(SessionsFile);
            try
            {
                string? dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                string[] lines = new string[count];
                for (int i = 0; i < count; i++)
                {
                    string safeClient = (clients[i] ?? string.Empty).Replace(";", ",");
                    string dateStr = dates[i].ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    string priceStr = prices[i].ToString(CultureInfo.InvariantCulture);
                    lines[i] = $"{ids[i]};{safeClient};{typeCodes[i]};{dateStr};{durations[i]};{processedPhotos[i]};{priceStr};{isDelivered[i]}";
                }

                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Фотосесії: збережено {count} запис(ів).");
                return true;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Помилка: не знайдено папку для збереження {SessionsFile}.");
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Помилка: немає прав на запис у файл {SessionsFile}.");
                return false;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка збереження файлу {SessionsFile}: {ex.Message}");
                return false;
            }
        }

        static bool LoadSessions(
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered,
            ref int count, ref int nextId)
        {
            string path = PathTo(SessionsFile);
            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл {SessionsFile} ще не створено. Завантаження пропущено.");
                return false;
            }

            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                count = 0;
                int maxId = 0;
                int skipped = 0;

                foreach (string rawLine in lines)
                {
                    if (string.IsNullOrWhiteSpace(rawLine)) continue;
                    if (count >= ids.Length)
                    {
                        Console.WriteLine($"Увага: досягнуто межі сховища ({ids.Length}). Завантаження зупинено.");
                        break;
                    }

                    string[] parts = rawLine.Split(';');
                    if (parts.Length != 8) { skipped++; continue; }

                    bool okId = int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id);
                    string client = Normalize(parts[1]);
                    bool okType = int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int typeCode);
                    bool okDate = DateTime.TryParseExact(parts[3], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date);
                    bool okDur = int.TryParse(parts[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out int duration);
                    bool okPhotos = int.TryParse(parts[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out int photos);
                    bool okPrice = double.TryParse(parts[6], NumberStyles.Float, CultureInfo.InvariantCulture, out double price);
                    bool okDeliv = bool.TryParse(parts[7], out bool delivered);

                    if (!okId || !okType || !okDate || !okDur || !okPhotos || !okPrice || !okDeliv) { skipped++; continue; }

                    ids[count] = id;
                    clients[count] = client;
                    typeCodes[count] = typeCode;
                    dates[count] = date;
                    durations[count] = duration;
                    processedPhotos[count] = photos;
                    prices[count] = price;
                    isDelivered[count] = delivered;

                    if (id > maxId) maxId = id;
                    count++;
                }

                nextId = maxId + 1;
                Console.WriteLine($"Фотосесії: завантажено {count} запис(ів) (пропущено некоректних: {skipped}).");
                return true;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Файл {SessionsFile} не знайдено.");
                return false;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Не знайдено папку з файлом {SessionsFile}.");
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Немає прав на читання файлу {SessionsFile}.");
                return false;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка читання файлу {SessionsFile}: {ex.Message}");
                return false;
            }
        }

        // --- Методи безпеки, ролей, хешування та досліду з кодами ---

        static string ComputePasswordHash(string password)
        {
            using SHA256 sha = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(password ?? string.Empty);
            byte[] hash = sha.ComputeHash(bytes);
            StringBuilder sb = new StringBuilder(hash.Length * 2);
            foreach (byte b in hash) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            StringBuilder sb = new StringBuilder();
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); break; }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (sb.Length > 0) { sb.Length--; Console.Write("\b \b"); }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    sb.Append(key.KeyChar);
                    Console.Write("*");
                }
            }
            return sb.ToString();
        }

        static bool RequireAdmin(string currentRole)
        {
            if (currentRole == RoleAdmin) return true;
            Console.WriteLine("Відмовлено: ця дія доступна лише для ролі «адміністратор».");
            return false;
        }

        static void InitDefaultAdmin(int[] userIds, string[] userLogins, string[] userPasswordHashes, string[] userRoles, ref int userCount, ref int nextUserId)
        {
            if (userCount == 0 && userIds.Length > 0)
            {
                userIds[0] = nextUserId++;
                userLogins[0] = "admin";
                userPasswordHashes[0] = ComputePasswordHash("admin");
                userRoles[0] = RoleAdmin;
                userCount = 1;
            }
        }

        static int FindUserIndexByLogin(string[] userLogins, int userCount, string login)
        {
            string normalized = Normalize(login);
            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(userLogins[i], normalized, StringComparison.OrdinalIgnoreCase)) return i;
            }
            return -1;
        }

        static int AuthenticateLoop(int[] userIds, string[] userLogins, string[] userPasswordHashes, string[] userRoles, ref int userCount, ref int nextUserId)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ФОТОСТУДІЯ: АВТОРИЗАЦІЯ ===");
                Console.WriteLine("1. Увійти");
                Console.WriteLine("2. Зареєструватися");
                Console.WriteLine("0. Вихід");
                Console.WriteLine("\n(Типовий адміністратор при порожньому сховищі: admin / admin)");

                int choice = ReadInt("\nОберіть дію (0 - 2): ", 0, 2);
                Console.Clear();

                if (choice == 0) return -1;
                if (choice == 1)
                {
                    int idx = Login(userLogins, userPasswordHashes, userCount);
                    if (idx >= 0) return idx;
                    Pause();
                }
                else if (choice == 2)
                {
                    RegisterUser(userIds, userLogins, userPasswordHashes, userRoles, ref userCount, ref nextUserId);
                    Pause();
                }
            }
        }

        static int Login(string[] userLogins, string[] userPasswordHashes, int userCount)
        {
            Console.WriteLine("=== ВХІД У СИСТЕМУ ===");
            string login = ReadNormalizedNonEmpty("Логін: ");
            string password = ReadPassword("Пароль: ");

            int idx = FindUserIndexByLogin(userLogins, userCount, login);
            string hash = ComputePasswordHash(password);

            if (idx == -1 || userPasswordHashes[idx] != hash)
            {
                Console.WriteLine("\nПомилка: невірний логін або пароль.");
                return -1;
            }

            Console.WriteLine($"\nУспішний вхід! Вітаємо, {userLogins[idx]}.");
            return idx;
        }

        static void RegisterUser(int[] userIds, string[] userLogins, string[] userPasswordHashes, string[] userRoles, ref int userCount, ref int nextUserId)
        {
            Console.WriteLine("=== РЕЄСТРАЦІЯ НОВОГО КОРИСТУВАЧА ===");
            if (userCount >= userIds.Length)
            {
                Console.WriteLine("Помилка: сховище користувачів переповнене.");
                return;
            }

            string login = ReadNormalizedNonEmpty("Введіть логін: ");
            if (FindUserIndexByLogin(userLogins, userCount, login) != -1)
            {
                Console.WriteLine("Помилка: користувач із таким логіном уже існує (без урахування регістру).");
                return;
            }

            string password = ReadPassword("Введіть пароль (не коротший за 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Помилка: пароль має бути не коротшим за 4 символи.");
                return;
            }

            userIds[userCount] = nextUserId++;
            userLogins[userCount] = login;
            userPasswordHashes[userCount] = ComputePasswordHash(password);
            userRoles[userCount] = RoleUser;
            userCount++;

            Console.WriteLine($"\nКористувача «{login}» успішно зареєстровано з роллю «{RoleUser}». Тепер можна увійти.");
        }

        static void ChangePassword(string[] userLogins, string[] userPasswordHashes, int currentUserIndex)
        {
            Console.WriteLine($"=== ЗМІНА ПАРОЛЯ ({userLogins[currentUserIndex]}) ===");
            string currentPassword = ReadPassword("Введіть поточний пароль: ");
            if (ComputePasswordHash(currentPassword) != userPasswordHashes[currentUserIndex])
            {
                Console.WriteLine("Помилка: поточний пароль невірний.");
                return;
            }

            string newPassword1 = ReadPassword("Введіть новий пароль (не коротший за 4 символи): ");
            if (newPassword1.Length < 4)
            {
                Console.WriteLine("Помилка: новий пароль має бути не коротшим за 4 символи.");
                return;
            }

            string newPassword2 = ReadPassword("Повторіть новий пароль: ");
            if (newPassword1 != newPassword2)
            {
                Console.WriteLine("Помилка: нові паролі не збігаються.");
                return;
            }

            userPasswordHashes[currentUserIndex] = ComputePasswordHash(newPassword1);
            Console.WriteLine("\nПароль успішно змінено!");
        }

        static void RunEncodingExperiment()
        {
            Console.WriteLine("=== ДОСЛІД ІЗ КОДАМИ (UTF-8) ===");
            Console.Write("Введіть рядок (латиниця, кирилиця або емодзі): ");
            string input = Console.ReadLine() ?? string.Empty;

            if (input.Length == 0) { Console.WriteLine("Рядок порожній."); return; }

            string divider = "+--------+------------+----------------+";
            Console.WriteLine();
            Console.WriteLine(divider);
            Console.WriteLine($"| {"Символ",6} | {"Код",10} | {"Байтів UTF-8",14} |");
            Console.WriteLine(divider);

            int runeCount = 0;
            int totalBytes = 0;

            foreach (Rune rune in input.EnumerateRunes())
            {
                string symbol = rune.ToString();
                int code = rune.Value;
                int bytesCount = Encoding.UTF8.GetByteCount(symbol);
                totalBytes += bytesCount;
                runeCount++;
                Console.WriteLine($"| {symbol,6} | U+{code:X4} ({code,6}) | {bytesCount,14} |");
            }

            Console.WriteLine(divider);
            Console.WriteLine($"Підсумок: символів (Runes) — {runeCount}, UTF-16 одиниць (Length) — {input.Length}, байтів UTF-8 — {totalBytes}.");
        }

        static string Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            string trimmed = text.Trim();
            StringBuilder sb = new StringBuilder();
            bool prevSpace = false;

            foreach (char c in trimmed)
            {
                if (char.IsWhiteSpace(c))
                {
                    if (!prevSpace) { sb.Append(' '); prevSpace = true; }
                }
                else
                {
                    sb.Append(c);
                    prevSpace = false;
                }
            }
            return sb.ToString();
        }

        static string Fit(string text, int width)
        {
            if (width <= 0) return string.Empty;
            string value = text ?? string.Empty;
            if (value.Length > width)
            {
                return width <= 3 ? value.Substring(0, width) : value.Substring(0, width - 3) + "...";
            }
            return value.PadRight(width);
        }

        static bool IsValidTextField(string text, out string error)
        {
            string normalized = Normalize(text);
            if (normalized.Length == 0) { error = "рядок не може бути порожнім."; return false; }

            int letterCount = 0;
            foreach (char c in normalized)
            {
                bool isAllowed = char.IsLetter(c) || c == ' ' || c == '-' || c == '\'' || c == '’' || c == '`';
                if (!isAllowed)
                {
                    error = $"недопустимий символ «{c}». Дозволені лише літери, пробіли, дефіси та апострофи.";
                    return false;
                }
                if (char.IsLetter(c)) letterCount++;
            }

            if (letterCount < 2) { error = "значення має містити щонайменше дві літери."; return false; }
            error = string.Empty;
            return true;
        }

        static bool MatchesText(string source, string normalizedQuery, bool startsWithOnly)
        {
            string normalizedSource = Normalize(source);
            if (startsWithOnly) return normalizedSource.StartsWith(normalizedQuery, StringComparison.OrdinalIgnoreCase);
            return normalizedSource.IndexOf(normalizedQuery, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static bool ReadSearchModeStartsWith()
        {
            Console.WriteLine("Режим пошуку:");
            Console.WriteLine("  1. Будь-де в рядку");
            Console.WriteLine("  2. Тільки з початку значення");
            return ReadInt("Оберіть режим (1 - 2): ", 1, 2) == 2;
        }

        static void ShowMenu(string currentLogin, string currentRole)
        {
            bool isAdmin = currentRole == RoleAdmin;
            Console.Clear();
            Console.WriteLine($"=== ФОТОСТУДІЯ: ГОЛОВНЕ МЕНЮ [{currentLogin} | роль: {currentRole}] ===");
            Console.WriteLine("1. Довідка");
            if (isAdmin)
            {
                Console.WriteLine("2. Розрахунок вартості замовлення");
                Console.WriteLine("3. Табулювання вартості");
                Console.WriteLine("4. Таблиця завантаженості");
                Console.WriteLine("5. Заповнити масив вартостей (кілька значень)");
                Console.WriteLine("6. Додати значення вартості");
                Console.WriteLine("7. Видалити вартість за номером");
            }
            Console.WriteLine("8. Показати список вартостей");
            Console.WriteLine("9. Показати статистику вартостей");
            if (isAdmin)
            {
                Console.WriteLine("10. Демонстрація: значимий vs посилальний тип");
                Console.WriteLine("11. Додати фотосесію (новий запис у сховище)");
            }
            Console.WriteLine("12. Показати всі фотосесії (таблиця та підсумок)");
            if (isAdmin)
            {
                Console.WriteLine("13. Заповнити сховище тестовими записами (6 шт.)");
            }
            Console.WriteLine("14. Пошук фотосесій за клієнтом");
            Console.WriteLine("15. Пошук фотосесій за діапазоном ціни");
            if (isAdmin)
            {
                Console.WriteLine("16. Змінити запис фотосесії за номером");
                Console.WriteLine("17. Видалити фотосесію за номером");
            }
            Console.WriteLine("18. Підсумки");
            Console.WriteLine("--- Довідник типів зйомки та зведена таблиця ---");
            Console.WriteLine("19. Переглянути всі типи зйомки");
            if (isAdmin)
            {
                Console.WriteLine("20. Додати тип зйомки");
                Console.WriteLine("21. Вимкнути / увімкнути тип зйомки");
            }
            Console.WriteLine("22. Зведена таблиця (типи зйомки × місяці)");
            Console.WriteLine("23. Пошук за всіма текстовими полями (клієнт, тип)");
            Console.WriteLine("--- Додатково, файли, CSV та акаунт ---");
            Console.WriteLine("24. Дослід із кодами (UTF-8)");
            Console.WriteLine("25. Змінити пароль");
            Console.WriteLine("26. Вийти з акаунту");
            Console.WriteLine("27. Зберегти всі дані (довідник, користувачі, записи)");
            Console.WriteLine("28. Завантажити всі дані (довідник, користувачі, записи)");
            Console.WriteLine("29. Експортувати фотосесії у CSV");
            if (isAdmin)
            {
                Console.WriteLine("30. Імпортувати фотосесії з CSV");
            }
            Console.WriteLine("0. Вихід");
        }

        static void InitDefaultShootTypes(int[] typeIds, string[] typeNames, bool[] typeActive, ref int typeCount, ref int nextTypeId)
        {
            string[] defaults = { "Портретна", "Сімейна", "Весільна", "Предметна", "LoveStory", "Репортаж" };
            for (int i = 0; i < defaults.Length && typeCount < typeIds.Length; i++)
            {
                typeIds[typeCount] = nextTypeId;
                typeNames[typeCount] = Normalize(defaults[i]);
                typeActive[typeCount] = true;
                typeCount++;
                nextTypeId++;
            }
        }

        static int FindTypeIndexById(int[] typeIds, int typeCount, int id)
        {
            for (int i = 0; i < typeCount; i++) if (typeIds[i] == id) return i;
            return -1;
        }

        static string GetShootTypeNameById(int[] typeIds, string[] typeNames, int typeCount, int id)
        {
            int idx = FindTypeIndexById(typeIds, typeCount, id);
            return idx >= 0 ? typeNames[idx] : "Невідомо";
        }

        static void PrintShootTypes(int[] typeIds, string[] typeNames, bool[] typeActive, int typeCount)
        {
            Console.WriteLine("=== ДОВІДНИК ТИПІВ ЗЙОМКИ ===");
            if (typeCount == 0) { Console.WriteLine("Довідник порожній."); return; }

            string divider = "+------+----------------------+-------------+";
            Console.WriteLine(divider);
            Console.WriteLine($"| {"Код",4} | {Fit("Назва", 20)} | {Fit("Стан", 11)} |");
            Console.WriteLine(divider);

            for (int i = 0; i < typeCount; i++)
            {
                string status = typeActive[i] ? "Активний" : "Вимкнено";
                Console.WriteLine($"| {typeIds[i],4} | {Fit(typeNames[i], 20)} | {Fit(status, 11)} |");
            }

            Console.WriteLine(divider);
            Console.WriteLine($"Усього позицій у довіднику: {typeCount}");
        }

        static void AddShootType(int[] typeIds, string[] typeNames, bool[] typeActive, ref int typeCount, ref int nextTypeId, string currentRole)
        {
            if (!RequireAdmin(currentRole)) return;
            Console.WriteLine("=== ДОДАВАННЯ ТИПУ ЗЙОМКИ ===");
            if (typeCount >= typeIds.Length) { Console.WriteLine("Помилка: довідник переповнений."); return; }

            string name = ReadValidatedText("Введіть назву нового типу зйомки: ");
            for (int i = 0; i < typeCount; i++)
            {
                if (string.Equals(Normalize(typeNames[i]), name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Помилка: тип зйомки «{name}» уже існує в довіднику (код {typeIds[i]}).");
                    return;
                }
            }

            typeIds[typeCount] = nextTypeId;
            typeNames[typeCount] = name;
            typeActive[typeCount] = true;
            typeCount++;
            nextTypeId++;
            Console.WriteLine($"Тип зйомки «{name}» додано під кодом {typeIds[typeCount - 1]}.");
        }

        static void ToggleShootTypeActive(int[] typeIds, string[] typeNames, bool[] typeActive, int typeCount, string currentRole)
        {
            if (!RequireAdmin(currentRole)) return;
            Console.WriteLine("=== ВИМКНЕННЯ / УВІМКНЕННЯ ТИПУ ЗЙОМКИ ===");
            PrintShootTypes(typeIds, typeNames, typeActive, typeCount);
            if (typeCount == 0) return;

            int id = ReadInt("\nВведіть код типу зйомки: ", 1, int.MaxValue);
            int idx = FindTypeIndexById(typeIds, typeCount, id);
            if (idx == -1) { Console.WriteLine($"Тип зйомки з кодом {id} не знайдено."); return; }

            typeActive[idx] = !typeActive[idx];
            string state = typeActive[idx] ? "увімкнено (активний)" : "вимкнено (не пропонується для нових записів)";
            Console.WriteLine($"Позицію «{typeNames[idx]}» (код {id}) {state}.");
        }

        static int SelectActiveShootType(int[] typeIds, string[] typeNames, bool[] typeActive, int typeCount)
        {
            int activeCount = 0;
            Console.WriteLine("\nДоступні активні типи зйомки:");
            for (int i = 0; i < typeCount; i++)
            {
                if (typeActive[i]) { Console.WriteLine($"  {typeIds[i]}. {typeNames[i]}"); activeCount++; }
            }
            if (activeCount == 0) { Console.WriteLine("Помилка: у довіднику немає жодного активного типу зйомки."); return -1; }

            while (true)
            {
                int selectedId = ReadInt("Оберіть код активного типу зйомки: ", 1, int.MaxValue);
                int idx = FindTypeIndexById(typeIds, typeCount, selectedId);
                if (idx >= 0 && typeActive[idx]) return selectedId;
                Console.WriteLine("Помилка: оберіть код саме з переліку активних типів вище.");
            }
        }

        static double[,] BuildGrid(
            int[] typeIds, int typeCount,
            int[] recordTypeCodes, DateTime[] recordDates, double[] recordPrices, int recordCount,
            bool sumPrices)
        {
            const int Months = 12;
            double[,] grid = new double[typeCount, Months];
            for (int i = 0; i < recordCount; i++)
            {
                int row = FindTypeIndexById(typeIds, typeCount, recordTypeCodes[i]);
                int col = recordDates[i].Month - 1;
                if (row >= 0 && col >= 0 && col < Months) grid[row, col] += sumPrices ? recordPrices[i] : 1.0;
            }
            return grid;
        }

        static void RunPivotTable(
            int[] typeIds, string[] typeNames, int typeCount,
            int[] recordTypeCodes, DateTime[] recordDates, double[] recordPrices, int recordCount)
        {
            Console.WriteLine("=== ЗВЕДЕНА ТАБЛИЦЯ (ТИПИ ЗЙОМКИ × МІСЯЦІ) ===");
            if (recordCount == 0 || typeCount == 0) { Console.WriteLine("Недостатньо даних для побудови зведеної таблиці."); return; }

            Console.WriteLine("Оберіть режим:\n  1. Кількість фотосесій\n  2. Сума вартості (грн)");
            bool sumPrices = ReadInt("Ваш вибір (1 - 2): ", 1, 2) == 2;
            double[,] grid = BuildGrid(typeIds, typeCount, recordTypeCodes, recordDates, recordPrices, recordCount, sumPrices);
            Console.WriteLine();
            PrintPivotTable(grid, typeNames, typeCount, sumPrices);
        }

        static void PrintPivotTable(double[,] grid, string[] typeNames, int typeCount, bool sumPrices)
        {
            const int Months = 12;
            string[] monthLabels = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };
            int colW = sumPrices ? 8 : 5;

            Console.Write($"{Fit("Тип зйомки", 14)} |");
            for (int m = 0; m < Months; m++) Console.Write($" {monthLabels[m].PadLeft(colW)} |");
            Console.WriteLine($" {"Разом".PadLeft(colW)} |");
            PrintPivotDivider(Months, colW);

            double[] colSums = new double[Months];
            double sumOfRowTotals = 0;

            for (int r = 0; r < typeCount; r++)
            {
                Console.Write($"{Fit(typeNames[r], 14)} |");
                double rowSum = 0;
                for (int m = 0; m < Months; m++)
                {
                    double val = grid[r, m];
                    rowSum += val;
                    colSums[m] += val;
                    Console.Write($" {(sumPrices ? $"{val:F0}" : $"{(int)val}").PadLeft(colW)} |");
                }
                sumOfRowTotals += rowSum;
                Console.WriteLine($" {(sumPrices ? $"{rowSum:F0}" : $"{(int)rowSum}").PadLeft(colW)} |");
            }

            PrintPivotDivider(Months, colW);
            double sumOfColTotals = 0;
            Console.Write($"{Fit("Разом", 14)} |");
            for (int m = 0; m < Months; m++)
            {
                sumOfColTotals += colSums[m];
                Console.Write($" {(sumPrices ? $"{colSums[m]:F0}" : $"{(int)colSums[m]}").PadLeft(colW)} |");
            }
            Console.WriteLine($" {(sumPrices ? $"{sumOfRowTotals:F0}" : $"{(int)sumOfRowTotals}").PadLeft(colW)} |");
            bool checkOk = Math.Abs(sumOfRowTotals - sumOfColTotals) < 0.0001;
            Console.WriteLine($"\nРежим: {(sumPrices ? "сума вартості (грн)" : "кількість записів")}");
            Console.WriteLine($"Перевірка підсумків: сума рядків = {sumOfRowTotals:F2}, сума стовпців = {sumOfColTotals:F2} — {(checkOk ? "ЗБІГАЄТЬСЯ" : "ПОМИЛКА")}");
        }

        static void PrintPivotDivider(int cols, int colW)
        {
            Console.Write(new string('-', 15) + "+");
            for (int j = 0; j < cols + 1; j++) Console.Write(new string('-', colW + 2) + "+");
            Console.WriteLine();
        }

        static void PrintTableHeader()
        {
            string divider = "+------+----------------------+--------------+------------+-------+-------+------------+-------------+";
            Console.WriteLine(divider);
            Console.WriteLine($"| {"№",4} | {Fit("Клієнт", 20)} | {Fit("Тип зйомки", 12)} | {Fit("Дата", 10)} | {"Год.",5} | {"Фото",5} | {"Ціна (грн)",10} | {Fit("Статус", 11)} |");
            Console.WriteLine(divider);
        }

        static void PrintTableRow(int id, string client, string typeName, DateTime date, int duration, int photos, double price, bool delivered)
        {
            string statusText = delivered ? "Віддано" : "У роботі";
            Console.WriteLine($"| {id,4} | {Fit(client, 20)} | {Fit(typeName, 12)} | {date:dd.MM.yyyy} | {duration,5} | {photos,5} | {price,10:F2} | {Fit(statusText, 11)} |");
        }

        static void PrintTableFooter() => Console.WriteLine("+------+----------------------+--------------+------------+-------+-------+------------+-------------+");

        static bool CalculateStorageSummary(
            int[] ids, double[] prices, bool[] isDelivered, int count,
            out int completedCount, out int inProgressCount,
            out double maxPrice, out int maxId, out double minPrice, out int minId, out double averagePrice)
        {
            if (count <= 0)
            {
                completedCount = inProgressCount = 0;
                maxPrice = minPrice = averagePrice = 0;
                maxId = minId = -1;
                return false;
            }

            completedCount = 0;
            maxPrice = minPrice = prices[0];
            maxId = minId = ids[0];
            double totalSum = 0;

            for (int i = 0; i < count; i++)
            {
                if (isDelivered[i]) completedCount++;
                totalSum += prices[i];
                if (prices[i] > maxPrice) { maxPrice = prices[i]; maxId = ids[i]; }
                if (prices[i] < minPrice) { minPrice = prices[i]; minId = ids[i]; }
            }

            inProgressCount = count - completedCount;
            averagePrice = totalSum / count;
            return true;
        }

        static void ShowStorageSummary(int[] ids, double[] prices, bool[] isDelivered, int count)
        {
            Console.WriteLine("=== ПІДСУМКИ ПО СХОВИЩУ ФОТОСТУДІЇ ===");
            if (!CalculateStorageSummary(ids, prices, isDelivered, count,
                out int completedCount, out int inProgressCount,
                out double maxPrice, out int maxId, out double minPrice, out int minId, out double averagePrice))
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
            for (int i = 0; i < count; i++) if (ids[i] == id) return i;
            return -1;
        }

        static void AddPhotoSession(
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered,
            ref int count, ref int nextId,
            int[] typeIds, string[] typeNames, bool[] typeActive, int typeCount, string currentRole)
        {
            if (!RequireAdmin(currentRole)) return;
            Console.WriteLine("=== ДОДАВАННЯ НОВОЇ ФОТОСЕСІЇ ===");
            if (count >= ids.Length) { Console.WriteLine("Помилка: сховище переповнене (максимум 100 записів)."); return; }

            int typeCode = SelectActiveShootType(typeIds, typeNames, typeActive, typeCount);
            if (typeCode == -1) return;

            ids[count] = nextId++;
            clients[count] = ReadValidatedText("Введіть ім'я та прізвище клієнта: ");
            typeCodes[count] = typeCode;
            dates[count] = ReadDate("Введіть дату зйомки (рррр-мм-дд або дд.мм.рррр): ");
            durations[count] = ReadInt("Введіть тривалість у годинах (1 - 24): ", 1, 24);
            processedPhotos[count] = ReadInt("Введіть кількість оброблених фото (0 - 2000): ", 0, 2000);
            prices[count] = ReadDouble("Введіть ціну замовлення (грн, 100 - 200000): ", 100.0, 200000.0);
            isDelivered[count] = ReadBool("Чи віддано замовлення клієнту? (1 - так, 0 - ні): ");
            count++;

            Console.WriteLine($"\nЗапис успішно додано! Призначений номер замовлення: №{ids[count - 1]}");
        }

        static void EditPhotoSession(
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, int count,
            int[] typeIds, string[] typeNames, bool[] typeActive, int typeCount, string currentRole)
        {
            if (!RequireAdmin(currentRole)) return;
            Console.WriteLine("=== РЕДАГУВАННЯ ФОТОСЕСІЇ ===");
            if (count == 0) { Console.WriteLine("Сховище порожнє. Немає записів для редагування."); return; }

            int id = ReadInt("Введіть номер замовлення (№) для редагування: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1) { Console.WriteLine($"Замовлення №{id} не знайдено."); return; }

            Console.WriteLine($"\nРедагування замовлення №{ids[index]} (Enter — залишити без змін):\n");
            string newClient = ReadOptionalValidatedText($"Клієнт [{clients[index]}]: ", clients[index]);

            Console.WriteLine("Активні типи зйомки:");
            for (int i = 0; i < typeCount; i++) if (typeActive[i]) Console.WriteLine($"  {typeIds[i]}. {typeNames[i]}");

            string currentTypeName = GetShootTypeNameById(typeIds, typeNames, typeCount, typeCodes[index]);
            int newTypeCode = typeCodes[index];
            while (true)
            {
                Console.Write($"Код типу зйомки [{typeCodes[index]} ({currentTypeName})]: ");
                string input = (Console.ReadLine() ?? string.Empty).Trim();
                if (input.Length == 0) break;
                if (int.TryParse(input, out int parsedId))
                {
                    int idx = FindTypeIndexById(typeIds, typeCount, parsedId);
                    if (idx >= 0 && typeActive[idx]) { newTypeCode = parsedId; break; }
                }
                Console.WriteLine("Помилка: введіть код активного типу зйомки або натисніть Enter.");
            }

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
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, ref int count, string currentRole)
        {
            if (!RequireAdmin(currentRole)) return;
            Console.WriteLine("=== ВИДАЛЕННЯ ФОТОСЕСІЇ ===");
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }

            int id = ReadInt("Введіть номер замовлення (№) для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1) { Console.WriteLine($"Замовлення №{id} немає."); return; }

            Console.Write($"Видалити замовлення №{id} ({clients[index]}, {prices[index]:F2} грн)? (так/ні): ");
            if (Normalize(Console.ReadLine() ?? string.Empty).ToLower() != "так") { Console.WriteLine("Видалення скасовано."); return; }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1]; clients[i] = clients[i + 1]; typeCodes[i] = typeCodes[i + 1];
                dates[i] = dates[i + 1]; durations[i] = durations[i + 1]; processedPhotos[i] = processedPhotos[i + 1];
                prices[i] = prices[i + 1]; isDelivered[i] = isDelivered[i + 1];
            }

            int last = count - 1;
            ids[last] = 0; clients[last] = string.Empty; typeCodes[last] = 0; dates[last] = default;
            durations[last] = 0; processedPhotos[last] = 0; prices[last] = 0; isDelivered[last] = false;
            count--;
            Console.WriteLine($"Замовлення №{id} видалено. Лишилося записів: {count}.");
        }

        static void SearchSessionsByClient(
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, int count,
            int[] typeIds, string[] typeNames, int typeCount)
        {
            Console.WriteLine("=== ПОШУК ФОТОСЕСІЙ ЗА КЛІЄНТОМ ===");
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }

            bool startsWithOnly = ReadSearchModeStartsWith();
            string query = ReadNormalizedNonEmpty("Введіть частину імені або прізвища клієнта: ");
            int found = 0;

            for (int i = 0; i < count; i++)
            {
                if (MatchesText(clients[i], query, startsWithOnly))
                {
                    if (found == 0) { Console.WriteLine(); PrintTableHeader(); }
                    PrintTableRow(ids[i], clients[i], GetShootTypeNameById(typeIds, typeNames, typeCount, typeCodes[i]), dates[i], durations[i], processedPhotos[i], prices[i], isDelivered[i]);
                    found++;
                }
            }

            if (found == 0) Console.WriteLine($"\nЗа запитом «{query}» нічого не знайдено.");
            else { PrintTableFooter(); Console.WriteLine($"Знайдено записів: {found}"); }
        }

        static void SearchSessionsMultiField(
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, int count,
            int[] typeIds, string[] typeNames, int typeCount)
        {
            Console.WriteLine("=== ПОШУК ЗА ВСІМА ТЕКСТОВИМИ ПОЛЯМИ ===");
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }

            bool startsWithOnly = ReadSearchModeStartsWith();
            string query = ReadNormalizedNonEmpty("Введіть пошуковий запит: ");
            int found = 0;
            string divider = "+------+----------------------+--------------+------------+-------+-------+------------+-------------+--------------------+";

            for (int i = 0; i < count; i++)
            {
                string typeName = GetShootTypeNameById(typeIds, typeNames, typeCount, typeCodes[i]);
                bool matchClient = MatchesText(clients[i], query, startsWithOnly);
                bool matchType = MatchesText(typeName, query, startsWithOnly);

                if (matchClient || matchType)
                {
                    if (found == 0)
                    {
                        Console.WriteLine();
                        Console.WriteLine(divider);
                        Console.WriteLine($"| {"№",4} | {Fit("Клієнт", 20)} | {Fit("Тип зйомки", 12)} | {Fit("Дата", 10)} | {"Год.",5} | {"Фото",5} | {"Ціна (грн)",10} | {Fit("Статус", 11)} | {Fit("Збіг у полі", 18)} |");
                        Console.WriteLine(divider);
                    }
                    string matchedFields = (matchClient && matchType) ? "Клієнт, Тип" : (matchClient ? "Клієнт" : "Тип зйомки");
                    string statusText = isDelivered[i] ? "Віддано" : "У роботі";
                    Console.WriteLine($"| {ids[i],4} | {Fit(clients[i], 20)} | {Fit(typeName, 12)} | {dates[i]:dd.MM.yyyy} | {durations[i],5} | {processedPhotos[i],5} | {prices[i],10:F2} | {Fit(statusText, 11)} | {Fit(matchedFields, 18)} |");
                    found++;
                }
            }

            if (found == 0) Console.WriteLine($"\nЗа запитом «{query}» нічого не знайдено.");
            else { Console.WriteLine(divider); Console.WriteLine($"Знайдено записів: {found}"); }
        }

        static void SearchSessionsByPriceRange(
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, int count,
            int[] typeIds, string[] typeNames, int typeCount)
        {
            Console.WriteLine("=== ПОШУК ФОТОСЕСІЙ ЗА ДІАПАЗОНОМ ЦІНИ ===");
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }

            double minPrice = ReadDouble("Введіть нижню межу ціни (грн, від 0): ", 0.0, 200000.0);
            double maxPrice = ReadDouble($"Введіть верхню межу ціни (грн, від {minPrice} до 200000): ", minPrice, 200000.0);
            int found = 0;

            for (int i = 0; i < count; i++)
            {
                if (prices[i] >= minPrice && prices[i] <= maxPrice)
                {
                    if (found == 0) { Console.WriteLine(); PrintTableHeader(); }
                    PrintTableRow(ids[i], clients[i], GetShootTypeNameById(typeIds, typeNames, typeCount, typeCodes[i]), dates[i], durations[i], processedPhotos[i], prices[i], isDelivered[i]);
                    found++;
                }
            }

            if (found == 0) Console.WriteLine($"\nФотосесій із ціною від {minPrice:F2} до {maxPrice:F2} грн не знайдено.");
            else { PrintTableFooter(); Console.WriteLine($"Знайдено записів: {found}"); }
        }

        static int CountCompletedOrders(bool[] isDelivered, int count)
        {
            int completed = 0;
            for (int i = 0; i < count; i++) if (isDelivered[i]) completed++;
            return completed;
        }

        static void PrintPhotoSessions(
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, int count,
            int[] typeIds, string[] typeNames, int typeCount)
        {
            Console.WriteLine("=== СПИСОК ФОТОСЕСІЙ СТУДІЇ ===");
            if (count == 0) { Console.WriteLine("Сховище порожнє. Замовлень у роботі: 0, завершено: 0."); return; }

            PrintTableHeader();
            for (int i = 0; i < count; i++)
                PrintTableRow(ids[i], clients[i], GetShootTypeNameById(typeIds, typeNames, typeCount, typeCodes[i]), dates[i], durations[i], processedPhotos[i], prices[i], isDelivered[i]);
            PrintTableFooter();

            int completedCount = CountCompletedOrders(isDelivered, count);
            Console.WriteLine($"Усього записів: {count} (у роботі — {count - completedCount}, завершено — {completedCount}).");
        }

        static void SeedDemoSessions(
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered,
            ref int count, ref int nextId, string currentRole)
        {
            if (!RequireAdmin(currentRole)) return;
            Console.WriteLine("=== ЗАПОВНЕННЯ ТЕСТОВИМИ ДАНИМИ ===");
            string[] demoClients = { "Олена Коваленко", "Андрій Мельник", "Ірина Шевченко", "Максим Бондаренко", "Наталія Ткаченко", "Дмитро Савченко" };
            int[] demoCodes = { 1, 3, 2, 4, 5, 6 };
            DateTime[] demoDates = { new(2026, 1, 10), new(2026, 2, 12), new(2026, 2, 14), new(2026, 3, 15), new(2026, 5, 16), new(2026, 5, 18) };
            int[] demoDurations = { 2, 6, 3, 2, 2, 4 };
            int[] demoPhotos = { 25, 180, 45, 30, 0, 0 };
            double[] demoPrices = { 2100.0, 5200.0, 2750.0, 2100.0, 2100.0, 3400.0 };
            bool[] demoDelivered = { true, true, true, false, false, false };

            int added = 0;
            for (int i = 0; i < demoClients.Length && count < ids.Length; i++)
            {
                ids[count] = nextId++; clients[count] = Normalize(demoClients[i]); typeCodes[count] = demoCodes[i];
                dates[count] = demoDates[i]; durations[count] = demoDurations[i]; processedPhotos[count] = demoPhotos[i];
                prices[count] = demoPrices[i]; isDelivered[count] = demoDelivered[i];
                count++; added++;
            }
            Console.WriteLine($"Успішно додано {added} тестових записів. Поточна кількість у сховищі: {count}.");
        }

        static string ReadValidatedText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string normalized = Normalize(Console.ReadLine() ?? string.Empty);
                if (IsValidTextField(normalized, out string error)) return normalized;
                Console.WriteLine($"Помилка: {error}");
            }
        }

        static string ReadOptionalValidatedText(string prompt, string currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(input)) return currentValue;
                string normalized = Normalize(input);
                if (IsValidTextField(normalized, out string error)) return normalized;
                Console.WriteLine($"Помилка: {error}");
            }
        }

        static string ReadNormalizedNonEmpty(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string normalized = Normalize(Console.ReadLine() ?? string.Empty);
                if (normalized.Length > 0) return normalized;
                Console.WriteLine("Помилка: рядок не може бути порожнім.");
            }
        }

        static int ReadOptionalInt(string prompt, int min, int max, int currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim();
                if (input.Length == 0) return currentValue;
                if (int.TryParse(input, out int value) && value >= min && value <= max) return value;
                Console.WriteLine($"Помилка: значення має бути цілим числом від {min} до {max}.");
            }
        }

        static double ReadOptionalDouble(string prompt, double min, double max, double currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim();
                if (input.Length == 0) return currentValue;
                if (double.TryParse(input.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && value >= min && value <= max) return value;
                Console.WriteLine($"Помилка: значення має бути числом від {min} до {max}.");
            }
        }

        static DateTime ReadOptionalDate(string prompt, DateTime currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim();
                if (input.Length == 0) return currentValue;
                if (DateTime.TryParse(input, CultureInfo.GetCultureInfo("uk-UA"), DateTimeStyles.None, out DateTime date) ||
                    DateTime.TryParse(input, CultureInfo.InvariantCulture, DateTimeStyles.None, out date)) return date.Date;
                Console.WriteLine("Помилка: некоректний формат дати.");
            }
        }

        static bool ReadOptionalBool(string prompt, bool currentValue) => ReadOptionalInt(prompt, 0, 1, currentValue ? 1 : 0) == 1;

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim();
                if (DateTime.TryParse(input, CultureInfo.GetCultureInfo("uk-UA"), DateTimeStyles.None, out DateTime date) ||
                    DateTime.TryParse(input, CultureInfo.InvariantCulture, DateTimeStyles.None, out date)) return date.Date;
                Console.WriteLine("Помилка: некоректний формат дати.");
            }
        }

        static bool ReadBool(string prompt) => ReadInt(prompt, 0, 1) == 1;

        static void FillSessionPrices(double[] values, ref int count, double[] newValues)
        {
            for (int i = 0; i < newValues.Length && count < values.Length; i++) values[count++] = newValues[i];
        }

        static void AddSessionPrice(double[] values, ref int count, double newValue)
        {
            if (count >= values.Length) { Console.WriteLine("Помилка: масив переповнений."); return; }
            values[count++] = newValue;
            Console.WriteLine($"Замовлення вартістю {newValue:F2} грн додано під №{count}.");
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count) { Console.WriteLine($"Помилка: неправильний номер ({index + 1})."); return; }
            double removedValue = values[index];
            for (int i = index; i < count - 1; i++) values[i] = values[i + 1];
            values[count - 1] = 0;
            count--;
            Console.WriteLine($"Елемент №{index + 1} ({removedValue:F2} грн) успішно видалено.");
        }

        static void PrintSessionPrices(double[] values, int count)
        {
            Console.WriteLine("=== ТАБЛИЦЯ ВАРТОСТЕЙ ФОТОСЕСІЙ ===");
            if (count == 0) { Console.WriteLine("Список порожній."); return; }
            Console.WriteLine("+-------+------------------+\n| № з/п | Вартість (грн)   |\n+-------+------------------+");
            for (int i = 0; i < count; i++) Console.WriteLine($"| {i + 1,5} | {values[i],16:F2} |");
            Console.WriteLine("+-------+------------------+");
        }

        static bool FindMaxSessionPrice(double[] values, int count, out double maxPrice, out int maxNumber)
        {
            if (count <= 0) { maxPrice = 0; maxNumber = -1; return false; }
            maxPrice = values[0]; maxNumber = 1;
            for (int i = 1; i < count; i++) if (values[i] > maxPrice) { maxPrice = values[i]; maxNumber = i + 1; }
            return true;
        }

        static void ShowStatistics(double[] values, int count)
        {
            Console.WriteLine("=== СТАТИСТИКА ЗАМОВЛЕНЬ ФОТОСТУДІЇ ===");
            if (count == 0) { Console.WriteLine("Список порожній."); return; }
            double sum = 0, minPrice = values[0]; int minNumber = 1;
            for (int i = 0; i < count; i++) { sum += values[i]; if (values[i] < minPrice) { minPrice = values[i]; minNumber = i + 1; } }
            FindMaxSessionPrice(values, count, out double maxPrice, out int maxNumber);
            Console.WriteLine($"Кількість: {count}, Сума: {sum:F2} грн, Середня: {sum / count:F2} грн");
            Console.WriteLine($"Мін: {minPrice:F2} грн (№{minNumber}), Макс: {maxPrice:F2} грн (№{maxNumber})");
        }

        static void TryModifyValueType(int countCopy) { countCopy += 10; }
        static void ModifyReferenceType(double[] values, int count) { if (count > 0) values[0] += 100.0; }

        static void RunValueVsReferenceDemo(double[] values, int count)
        {
            Console.WriteLine("=== ЗВІТ: ЗНАЧИМИЙ VS ПОСИЛАЛЬНИЙ ТИП ===\n");
            int demoCount = count;
            TryModifyValueType(demoCount);
            Console.WriteLine($"1. int без ref: до={count}, після={demoCount}");
            if (count > 0)
            {
                Console.WriteLine($"2. double[]: до={values[0]:F2}");
                ModifyReferenceType(values, count);
                Console.WriteLine($"   після={values[0]:F2}");
                values[0] -= 100.0;
            }
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== ДОВІДКА ===");
            Console.WriteLine("Тема: Фотостудія");
            Console.WriteLine("Сутності: Користувач, Фотосесія, Тип зйомки (довідник).");
            Console.WriteLine("Підсумкова величина: скільки замовлень у роботі та скільки завершено.");
            Console.WriteLine("Експорт/імпорт CSV: sessions.csv (роздільник ';', кодування UTF-8).");
            Pause();
        }

        static double CalculateSessionCost(double hours, int extraPhotos = 0) => 800.0 + (hours * 650.0) + (extraPhotos * 25.0);

        static void RunPriceCalculation(string currentRole)
        {
            if (!RequireAdmin(currentRole)) { Pause(); return; }
            Console.WriteLine("=== РОЗРАХУНОК ВАРТОСТІ ФОТОСЕСІЇ ===");
            double hours = ReadDouble("Введіть тривалість зйомки (0.5 - 12): ", 0.5, 12.0);
            int extraPhotos = ReadInt("Кількість додаткових фото (0 - 500): ", 0, 500);
            Console.WriteLine($"Загальна вартість: {CalculateSessionCost(hours, extraPhotos):F2} грн");
            Pause();
        }

        static void RunTabulation(string currentRole)
        {
            if (!RequireAdmin(currentRole)) { Pause(); return; }
            double start = ReadDouble("Початкова тривалість (0.5 - 10): ", 0.5, 10.0);
            double end = ReadDouble($"Кінцева тривалість ({start} - 24): ", start, 24.0);
            double step = ReadDouble("Крок (0.1 - 5): ", 0.1, 5.0);
            Console.WriteLine("+------------------+------------------+\n| Тривалість (год) | Вартість (грн)   |\n+------------------+------------------+");
            for (double h = start; h <= end + 0.0001; h += step)
                Console.WriteLine($"| {h,16:F1} | {CalculateSessionCost(h),16:F2} |");
            Console.WriteLine("+------------------+------------------+");
            Pause();
        }

        static void ShowTwoWayTable(string currentRole)
        {
            if (!RequireAdmin(currentRole)) { Pause(); return; }
            int rows = ReadInt("Кількість типів зйомки (1 - 20): ", 1, 20);
            int cols = ReadInt("Кількість днів (1 - 31): ", 1, 31);
            string[] types = { "Портретна", "Сімейна", "Весільна", "Предметна", "LoveStory", "Репортаж" };
            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };
            int[] colSums = new int[cols]; int totalSum = 0;

            Console.Write($"{Fit("Тип зйомки", 14)} |");
            for (int j = 0; j < cols; j++) Console.Write($" {(j < days.Length ? days[j] : $"Д{j + 1}"),6} |");
            Console.WriteLine($" {"Разом",7} |");
            PrintDivider(cols);

            for (int i = 0; i < rows; i++)
            {
                Console.Write($"{Fit(i < types.Length ? types[i] : $"Тип {i + 1}", 14)} |");
                int rowSum = 0;
                for (int j = 0; j < cols; j++)
                {
                    int val = ((i + 1) * (j + 2)) % 7 + 1;
                    rowSum += val; colSums[j] += val; totalSum += val;
                    Console.Write($" {val,6} |");
                }
                Console.WriteLine($" {rowSum,7} |");
            }
            PrintDivider(cols);
            Console.Write($"{Fit("Підсумок", 14)} |");
            for (int j = 0; j < cols; j++) Console.Write($" {colSums[j],6} |");
            Console.WriteLine($" {totalSum,7} |");
            Pause();
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse((Console.ReadLine() ?? string.Empty).Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && value >= min && value <= max) return value;
                Console.WriteLine($"Помилка: введіть число від {min} до {max}.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine() ?? string.Empty, out int value) && value >= min && value <= max) return value;
                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max}.");
            }
        }

        static void PrintDivider(int cols)
        {
            Console.Write(new string('-', 15) + "+");
            for (int j = 0; j < cols; j++) Console.Write(new string('-', 8) + "+");
            Console.WriteLine(new string('-', 9) + "+");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey();
        }
    }
}