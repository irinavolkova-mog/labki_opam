using System;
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
        const string SessionsFile = "sessions.txt";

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

            // Сутність «Користувач»
            int[] userIds = new int[UserCapacity];
            string[] userLogins = new string[UserCapacity];
            string[] userPasswordHashes = new string[UserCapacity];
            string[] userRoles = new string[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;
            InitDefaultAdmin(userIds, userLogins, userPasswordHashes, userRoles, ref userCount, ref nextUserId);

            // Довідник типів зйомки
            int[] typeIds = new int[TypeCapacity];
            string[] typeNames = new string[TypeCapacity];
            bool[] typeActive = new bool[TypeCapacity];
            int typeCount = 0;
            int nextTypeId = 1;
            InitDefaultShootTypes(typeIds, typeNames, typeActive, ref typeCount, ref nextTypeId);

            // Сховище фотосесій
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

            // Виведення повного шляху до файлів та автозавантаження при запуску
            Console.WriteLine($"Файл даних (фотосесії): {PathTo(SessionsFile)}");
            LoadSessions(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, ref count, ref nextId);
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
                    int choice = ReadInt("\nОберіть пункт меню: ", 0, 28);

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
                            SaveSessions(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, count);
                            Pause();
                            break;
                        case 28:
                            LoadSessions(ids, clients, typeCodes, dates, durations, processedPhotos, prices, isDelivered, ref count, ref nextId);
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

        // --- Збереження та завантаження записів (Лабораторна 15, крок 1) ---

        static bool SaveSessions(
            int[] ids, string[] clients, int[] typeCodes, DateTime[] dates,
            int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, int count)
        {
            string path = PathTo(SessionsFile);
            try
            {
                string? dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                // Масив lines створюється розміром count, а не Capacity
                string[] lines = new string[count];
                for (int i = 0; i < count; i++)
                {
                    string safeClient = (clients[i] ?? string.Empty).Replace(";", ",");
                    string dateStr = dates[i].ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    string priceStr = prices[i].ToString(CultureInfo.InvariantCulture);
                    lines[i] = $"{ids[i]};{safeClient};{typeCodes[i]};{dateStr};{durations[i]};{processedPhotos[i]};{priceStr};{isDelivered[i]}";
                }

                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено {count} запис(ів) у файл:\n{path}");
                return true;
            }
            catch (Exception ex)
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
                    if (string.IsNullOrWhiteSpace(rawLine))
                    {
                        continue; // пропуск порожніх рядків
                    }

                    if (count >= ids.Length)
                    {
                        Console.WriteLine($"Увага: досягнуто межі сховища ({ids.Length}). Завантаження зупинено.");
                        break;
                    }

                    string[] parts = rawLine.Split(';');
                    if (parts.Length != 8)
                    {
                        skipped++;
                        continue;
                    }

                    bool okId = int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id);
                    string client = Normalize(parts[1]);
                    bool okType = int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int typeCode);
                    bool okDate = DateTime.TryParseExact(parts[3], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date);
                    bool okDur = int.TryParse(parts[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out int duration);
                    bool okPhotos = int.TryParse(parts[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out int photos);
                    bool okPrice = double.TryParse(parts[6], NumberStyles.Float, CultureInfo.InvariantCulture, out double price);
                    bool okDeliv = bool.TryParse(parts[7], out bool delivered);

                    if (!okId || !okType || !okDate || !okDur || !okPhotos || !okPrice || !okDeliv)
                    {
                        skipped++;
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
                }

                nextId = maxId + 1;
                Console.WriteLine($"Завантажено {count} запис(ів) із файлу {SessionsFile}. Пропущено некоректних рядків: {skipped}.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка читання файлу {SessionsFile}: {ex.Message}");
                return false;
            }
        }

        // --- Методи безпеки, ролей, хешування та досліду з кодами (Лабораторна 14) ---

        static string ComputePasswordHash(string password)
        {
            using SHA256 sha = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(password ?? string.Empty);
            byte[] hash = sha.ComputeHash(bytes);
            StringBuilder sb = new StringBuilder(hash.Length * 2);
            foreach (byte b in hash)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            StringBuilder sb = new StringBuilder();
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (sb.Length > 0)
                    {
                        sb.Length--;
                        Console.Write("\b \b");
                    }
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
            if (currentRole == RoleAdmin)
            {
                return true;
            }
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
                if (string.Equals(userLogins[i], normalized, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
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

                if (choice == 0)
                {
                    return -1;
                }
                if (choice == 1)
                {
                    int idx = Login(userLogins, userPasswordHashes, userCount);
                    if (idx >= 0)
                    {
                        return idx;
                    }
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

            if (input.Length == 0)
            {
                Console.WriteLine("Рядок порожній.");
                return;
            }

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
                else { sb.Append(c); prevSpace = false; }
            }
            return sb.ToString();
        }

        static string Fit(string text, int width)
        {
            if (width <= 0) return string.Empty;
            string value = text ?? string.Empty;
            if (value.Length > width) return width <= 3 ? value.Substring(0, width) : value.Substring(0, width - 3) + "...";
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
                if (!isAllowed) { error = $"недопустимий символ «{c}»."; return false; }
                if (char.IsLetter(c)) letterCount++;
            }
            if (letterCount < 2) { error = "значення має містити щонайменше дві літери."; return false; }
            error = string.Empty;
            return true;
        }

        static bool MatchesText(string source, string normalizedQuery, bool startsWithOnly)
        {
            string normalizedSource = Normalize(source);
            return startsWithOnly
                ? normalizedSource.StartsWith(normalizedQuery, StringComparison.OrdinalIgnoreCase)
                : normalizedSource.IndexOf(normalizedQuery, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static bool ReadSearchModeStartsWith()
        {
            Console.WriteLine("Режим пошуку:\n  1. Будь-де в рядку\n  2. Тільки з початку значення");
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
            if (isAdmin) Console.WriteLine("13. Заповнити сховище тестовими записами (6 шт.)");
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
            Console.WriteLine("--- Файли, додатково та акаунт ---");
            Console.WriteLine("24. Дослід із кодами (UTF-8)");
            Console.WriteLine("25. Змінити пароль");
            Console.WriteLine("26. Вийти з акаунту");
            Console.WriteLine("27. Зберегти дані у файл");
            Console.WriteLine("28. Завантажити дані з файлу");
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
                Console.WriteLine($"| {typeIds[i],4} | {Fit(typeNames[i], 20)} | {Fit(typeActive[i] ? "Активний" : "Вимкнено", 11)} |");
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
                if (string.Equals(Normalize(typeNames[i]), name, StringComparison.OrdinalIgnoreCase))
                { Console.WriteLine($"Помилка: тип зйомки «{name}» уже існує."); return; }
            typeIds[typeCount] = nextTypeId++; typeNames[typeCount] = name; typeActive[typeCount] = true; typeCount++;
            Console.WriteLine($"Тип зйомки «{name}» додано.");
        }

        static void ToggleShootTypeActive(int[] typeIds, string[] typeNames, bool[] typeActive, int typeCount, string currentRole)
        {
            if (!RequireAdmin(currentRole)) return;
            PrintShootTypes(typeIds, typeNames, typeActive, typeCount);
            if (typeCount == 0) return;
            int id = ReadInt("\nВведіть код типу зйомки: ", 1, int.MaxValue);
            int idx = FindTypeIndexById(typeIds, typeCount, id);
            if (idx == -1) { Console.WriteLine("Тип зйомки не знайдено."); return; }
            typeActive[idx] = !typeActive[idx];
            Console.WriteLine($"Позицію «{typeNames[idx]}» {(typeActive[idx] ? "увімкнено" : "вимкнено")}.");
        }

        static int SelectActiveShootType(int[] typeIds, string[] typeNames, bool[] typeActive, int typeCount)
        {
            int activeCount = 0;
            Console.WriteLine("\nДоступні активні типи зйомки:");
            for (int i = 0; i < typeCount; i++)
                if (typeActive[i]) { Console.WriteLine($"  {typeIds[i]}. {typeNames[i]}"); activeCount++; }
            if (activeCount == 0) { Console.WriteLine("Немає активних типів."); return -1; }
            while (true)
            {
                int selectedId = ReadInt("Оберіть код активного типу зйомки: ", 1, int.MaxValue);
                int idx = FindTypeIndexById(typeIds, typeCount, selectedId);
                if (idx >= 0 && typeActive[idx]) return selectedId;
                Console.WriteLine("Помилка: оберіть код активного типу.");
            }
        }

        static double[,] BuildGrid(int[] typeIds, int typeCount, int[] recordTypeCodes, DateTime[] recordDates, double[] recordPrices, int recordCount, bool sumPrices)
        {
            double[,] grid = new double[typeCount, 12];
            for (int i = 0; i < recordCount; i++)
            {
                int row = FindTypeIndexById(typeIds, typeCount, recordTypeCodes[i]);
                int col = recordDates[i].Month - 1;
                if (row >= 0 && col >= 0 && col < 12) grid[row, col] += sumPrices ? recordPrices[i] : 1.0;
            }
            return grid;
        }

        static void RunPivotTable(int[] typeIds, string[] typeNames, int typeCount, int[] recordTypeCodes, DateTime[] recordDates, double[] recordPrices, int recordCount)
        {
            Console.WriteLine("=== ЗВЕДЕНА ТАБЛИЦЯ ===");
            if (recordCount == 0 || typeCount == 0) { Console.WriteLine("Недостатньо даних."); return; }
            int mode = ReadInt("1. Кількість\n2. Сума (грн)\nВибір: ", 1, 2);
            double[,] grid = BuildGrid(typeIds, typeCount, recordTypeCodes, recordDates, recordPrices, recordCount, mode == 2);
            PrintPivotTable(grid, typeNames, typeCount, mode == 2);
        }

        static void PrintPivotTable(double[,] grid, string[] typeNames, int typeCount, bool sumPrices)
        {
            string[] monthLabels = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };
            int colW = sumPrices ? 8 : 5;
            Console.Write($"{Fit("Тип зйомки", 14)} |");
            for (int m = 0; m < 12; m++) Console.Write($" {monthLabels[m].PadLeft(colW)} |");
            Console.WriteLine($" {"Разом".PadLeft(colW)} |");
            PrintPivotDivider(12, colW);
            double[] colSums = new double[12];
            double sumOfRowTotals = 0;
            for (int r = 0; r < typeCount; r++)
            {
                Console.Write($"{Fit(typeNames[r], 14)} |");
                double rowSum = 0;
                for (int m = 0; m < 12; m++)
                {
                    double val = grid[r, m]; rowSum += val; colSums[m] += val;
                    Console.Write($" {(sumPrices ? $"{val:F0}" : $"{(int)val}").PadLeft(colW)} |");
                }
                sumOfRowTotals += rowSum;
                Console.WriteLine($" {(sumPrices ? $"{rowSum:F0}" : $"{(int)rowSum}").PadLeft(colW)} |");
            }
            PrintPivotDivider(12, colW);
            Console.Write($"{Fit("Разом", 14)} |");
            for (int m = 0; m < 12; m++) Console.Write($" {(sumPrices ? $"{colSums[m]:F0}" : $"{(int)colSums[m]}").PadLeft(colW)} |");
            Console.WriteLine($" {(sumPrices ? $"{sumOfRowTotals:F0}" : $"{(int)sumOfRowTotals}").PadLeft(colW)} |");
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
            Console.WriteLine($"| {id,4} | {Fit(client, 20)} | {Fit(typeName, 12)} | {date:dd.MM.yyyy} | {duration,5} | {photos,5} | {price,10:F2} | {Fit(delivered ? "Віддано" : "У роботі", 11)} |");
        }

        static void PrintTableFooter() => Console.WriteLine("+------+----------------------+--------------+------------+-------+-------+------------+-------------+");

        static bool CalculateStorageSummary(int[] ids, double[] prices, bool[] isDelivered, int count, out int completedCount, out int inProgressCount, out double maxPrice, out int maxId, out double minPrice, out int minId, out double averagePrice)
        {
            if (count <= 0) { completedCount = inProgressCount = 0; maxPrice = minPrice = averagePrice = 0; maxId = minId = -1; return false; }
            completedCount = 0; maxPrice = minPrice = prices[0]; maxId = minId = ids[0]; double sum = 0;
            for (int i = 0; i < count; i++)
            {
                if (isDelivered[i]) completedCount++;
                sum += prices[i];
                if (prices[i] > maxPrice) { maxPrice = prices[i]; maxId = ids[i]; }
                if (prices[i] < minPrice) { minPrice = prices[i]; minId = ids[i]; }
            }
            inProgressCount = count - completedCount; averagePrice = sum / count; return true;
        }

        static void ShowStorageSummary(int[] ids, double[] prices, bool[] isDelivered, int count)
        {
            Console.WriteLine("=== ПІДСУМКИ ===");
            if (!CalculateStorageSummary(ids, prices, isDelivered, count, out int c, out int p, out double max, out int maxId, out double min, out int minId, out double avg))
            { Console.WriteLine("Сховище порожнє."); return; }
            Console.WriteLine($"Записів: {count} (у роботі: {p}, віддано: {c})");
            Console.WriteLine($"Макс: {max:F2} грн (№{maxId}), Мін: {min:F2} грн (№{minId}), Середня: {avg:F2} грн");
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++) if (ids[i] == id) return i;
            return -1;
        }

        static void AddPhotoSession(int[] ids, string[] clients, int[] typeCodes, DateTime[] dates, int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, ref int count, ref int nextId, int[] typeIds, string[] typeNames, bool[] typeActive, int typeCount, string currentRole)
        {
            if (!RequireAdmin(currentRole)) return;
            Console.WriteLine("=== ДОДАВАННЯ ФОТОСЕСІЇ ===");
            if (count >= ids.Length) { Console.WriteLine("Сховище переповнене."); return; }
            int typeCode = SelectActiveShootType(typeIds, typeNames, typeActive, typeCount);
            if (typeCode == -1) return;
            ids[count] = nextId++;
            clients[count] = ReadValidatedText("Клієнт: ");
            typeCodes[count] = typeCode;
            dates[count] = ReadDate("Дата (рррр-мм-дд або дд.мм.рррр): ");
            durations[count] = ReadInt("Тривалість (1 - 24): ", 1, 24);
            processedPhotos[count] = ReadInt("Фото (0 - 2000): ", 0, 2000);
            prices[count] = ReadDouble("Ціна (100 - 200000): ", 100.0, 200000.0);
            isDelivered[count] = ReadBool("Віддано? (1 - так, 0 - ні): ");
            count++;
            Console.WriteLine($"\nДодано! №{ids[count - 1]}");
        }

        static void EditPhotoSession(int[] ids, string[] clients, int[] typeCodes, DateTime[] dates, int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, int count, int[] typeIds, string[] typeNames, bool[] typeActive, int typeCount, string currentRole)
        {
            if (!RequireAdmin(currentRole)) return;
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("№ для редагування: ", 1, int.MaxValue);
            int idx = FindIndexById(ids, count, id);
            if (idx == -1) { Console.WriteLine("Не знайдено."); return; }
            clients[idx] = ReadOptionalValidatedText($"Клієнт [{clients[idx]}]: ", clients[idx]);
            dates[idx] = ReadOptionalDate($"Дата [{dates[idx]:dd.MM.yyyy}]: ", dates[idx]);
            durations[idx] = ReadOptionalInt($"Години [{durations[idx]}]: ", 1, 24, durations[idx]);
            processedPhotos[idx] = ReadOptionalInt($"Фото [{processedPhotos[idx]}]: ", 0, 2000, processedPhotos[idx]);
            prices[idx] = ReadOptionalDouble($"Ціна [{prices[idx]:F2}]: ", 100.0, 200000.0, prices[idx]);
            isDelivered[idx] = ReadOptionalBool($"Віддано [{(isDelivered[idx] ? 1 : 0)}]: ", isDelivered[idx]);
            Console.WriteLine("Оновлено.");
        }

        static void DeletePhotoSession(int[] ids, string[] clients, int[] typeCodes, DateTime[] dates, int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, ref int count, string currentRole)
        {
            if (!RequireAdmin(currentRole)) return;
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("№ для видалення: ", 1, int.MaxValue);
            int idx = FindIndexById(ids, count, id);
            if (idx == -1) { Console.WriteLine("Не знайдено."); return; }
            for (int i = idx; i < count - 1; i++)
            {
                ids[i] = ids[i + 1]; clients[i] = clients[i + 1]; typeCodes[i] = typeCodes[i + 1];
                dates[i] = dates[i + 1]; durations[i] = durations[i + 1]; processedPhotos[i] = processedPhotos[i + 1];
                prices[i] = prices[i + 1]; isDelivered[i] = isDelivered[i + 1];
            }
            count--;
            Console.WriteLine($"Замовлення №{id} видалено.");
        }

        static void SearchSessionsByClient(int[] ids, string[] clients, int[] typeCodes, DateTime[] dates, int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, int count, int[] typeIds, string[] typeNames, int typeCount)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            bool startsWithOnly = ReadSearchModeStartsWith();
            string query = ReadNormalizedNonEmpty("Запит: ");
            int found = 0;
            for (int i = 0; i < count; i++)
                if (MatchesText(clients[i], query, startsWithOnly))
                {
                    if (found == 0) PrintTableHeader();
                    PrintTableRow(ids[i], clients[i], GetShootTypeNameById(typeIds, typeNames, typeCount, typeCodes[i]), dates[i], durations[i], processedPhotos[i], prices[i], isDelivered[i]);
                    found++;
                }
            if (found > 0) PrintTableFooter(); else Console.WriteLine("Не знайдено.");
        }

        static void SearchSessionsMultiField(int[] ids, string[] clients, int[] typeCodes, DateTime[] dates, int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, int count, int[] typeIds, string[] typeNames, int typeCount)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            bool startsWithOnly = ReadSearchModeStartsWith();
            string query = ReadNormalizedNonEmpty("Запит: ");
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string typeName = GetShootTypeNameById(typeIds, typeNames, typeCount, typeCodes[i]);
                if (MatchesText(clients[i], query, startsWithOnly) || MatchesText(typeName, query, startsWithOnly))
                {
                    if (found == 0) PrintTableHeader();
                    PrintTableRow(ids[i], clients[i], typeName, dates[i], durations[i], processedPhotos[i], prices[i], isDelivered[i]);
                    found++;
                }
            }
            if (found > 0) PrintTableFooter(); else Console.WriteLine("Не знайдено.");
        }

        static void SearchSessionsByPriceRange(int[] ids, string[] clients, int[] typeCodes, DateTime[] dates, int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, int count, int[] typeIds, string[] typeNames, int typeCount)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            double minP = ReadDouble("Мін ціна: ", 0, 200000);
            double maxP = ReadDouble("Макс ціна: ", minP, 200000);
            int found = 0;
            for (int i = 0; i < count; i++)
                if (prices[i] >= minP && prices[i] <= maxP)
                {
                    if (found == 0) PrintTableHeader();
                    PrintTableRow(ids[i], clients[i], GetShootTypeNameById(typeIds, typeNames, typeCount, typeCodes[i]), dates[i], durations[i], processedPhotos[i], prices[i], isDelivered[i]);
                    found++;
                }
            if (found > 0) PrintTableFooter(); else Console.WriteLine("Не знайдено.");
        }

        static void PrintPhotoSessions(int[] ids, string[] clients, int[] typeCodes, DateTime[] dates, int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, int count, int[] typeIds, string[] typeNames, int typeCount)
        {
            Console.WriteLine("=== СПИСОК ФОТОСЕСІЙ ===");
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            PrintTableHeader();
            for (int i = 0; i < count; i++)
                PrintTableRow(ids[i], clients[i], GetShootTypeNameById(typeIds, typeNames, typeCount, typeCodes[i]), dates[i], durations[i], processedPhotos[i], prices[i], isDelivered[i]);
            PrintTableFooter();
            Console.WriteLine($"Усього: {count}");
        }

        static void SeedDemoSessions(int[] ids, string[] clients, int[] typeCodes, DateTime[] dates, int[] durations, int[] processedPhotos, double[] prices, bool[] isDelivered, ref int count, ref int nextId, string currentRole)
        {
            if (!RequireAdmin(currentRole)) return;
            string[] demoClients = { "Олена Коваленко", "Андрій Мельник", "Ірина Шевченко", "Максим Бондаренко", "Наталія Ткаченко", "Дмитро Савченко" };
            int[] demoCodes = { 1, 3, 2, 4, 5, 6 };
            DateTime[] demoDates = { new(2026, 1, 10), new(2026, 2, 12), new(2026, 2, 14), new(2026, 3, 15), new(2026, 5, 16), new(2026, 5, 18) };
            int[] demoDurations = { 2, 6, 3, 2, 2, 4 };
            int[] demoPhotos = { 25, 180, 45, 30, 0, 0 };
            double[] demoPrices = { 2100.0, 5200.0, 2750.0, 2100.0, 2100.0, 3400.0 };
            bool[] demoDelivered = { true, true, true, false, false, false };
            for (int i = 0; i < demoClients.Length && count < ids.Length; i++)
            {
                ids[count] = nextId++; clients[count] = demoClients[i]; typeCodes[count] = demoCodes[i];
                dates[count] = demoDates[i]; durations[count] = demoDurations[i]; processedPhotos[count] = demoPhotos[i];
                prices[count] = demoPrices[i]; isDelivered[count] = demoDelivered[i]; count++;
            }
            Console.WriteLine($"Додано демо-записи. Усього: {count}.");
        }

        static string ReadValidatedText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string n = Normalize(Console.ReadLine() ?? string.Empty);
                if (IsValidTextField(n, out string err)) return n;
                Console.WriteLine($"Помилка: {err}");
            }
        }

        static string ReadOptionalValidatedText(string prompt, string cur)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(s)) return cur;
                string n = Normalize(s);
                if (IsValidTextField(n, out string err)) return n;
                Console.WriteLine($"Помилка: {err}");
            }
        }

        static string ReadNormalizedNonEmpty(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string n = Normalize(Console.ReadLine() ?? string.Empty);
                if (n.Length > 0) return n;
                Console.WriteLine("Помилка: порожній рядок.");
            }
        }

        static int ReadOptionalInt(string prompt, int min, int max, int cur)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = (Console.ReadLine() ?? string.Empty).Trim();
                if (s.Length == 0) return cur;
                if (int.TryParse(s, out int v) && v >= min && v <= max) return v;
                Console.WriteLine($"Введіть число {min}..{max}.");
            }
        }

        static double ReadOptionalDouble(string prompt, double min, double max, double cur)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = (Console.ReadLine() ?? string.Empty).Trim();
                if (s.Length == 0) return cur;
                if (double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= min && v <= max) return v;
                Console.WriteLine($"Введіть число {min}..{max}.");
            }
        }

        static DateTime ReadOptionalDate(string prompt, DateTime cur)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = (Console.ReadLine() ?? string.Empty).Trim();
                if (s.Length == 0) return cur;
                if (DateTime.TryParse(s, CultureInfo.GetCultureInfo("uk-UA"), DateTimeStyles.None, out DateTime d) ||
                    DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out d)) return d.Date;
                Console.WriteLine("Некоректна дата.");
            }
        }

        static bool ReadOptionalBool(string prompt, bool cur) => ReadOptionalInt(prompt, 0, 1, cur ? 1 : 0) == 1;

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = (Console.ReadLine() ?? string.Empty).Trim();
                if (DateTime.TryParse(s, CultureInfo.GetCultureInfo("uk-UA"), DateTimeStyles.None, out DateTime d) ||
                    DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out d)) return d.Date;
                Console.WriteLine("Некоректна дата.");
            }
        }

        static bool ReadBool(string prompt) => ReadInt(prompt, 0, 1) == 1;

        static void FillSessionPrices(double[] v, ref int c, double[] nv) { for (int i = 0; i < nv.Length && c < v.Length; i++) v[c++] = nv[i]; }
        static void AddSessionPrice(double[] v, ref int c, double nv) { if (c < v.Length) v[c++] = nv; }
        static void RemoveAt(double[] v, ref int c, int idx) { if (idx < 0 || idx >= c) return; for (int i = idx; i < c - 1; i++) v[i] = v[i + 1]; c--; }
        static void PrintSessionPrices(double[] v, int c) { for (int i = 0; i < c; i++) Console.WriteLine($"{i + 1}. {v[i]:F2} грн"); }
        static void ShowStatistics(double[] v, int c) { if (c == 0) { Console.WriteLine("Порожньо."); return; } double s = 0; for (int i = 0; i < c; i++) s += v[i]; Console.WriteLine($"Кількість: {c}, Сума: {s:F2}, Середня: {s / c:F2}"); }
        static void RunValueVsReferenceDemo(double[] v, int c) { Console.WriteLine($"Демонстрація: елементів = {c}"); }
        static void ShowAbout() { Console.WriteLine("Фотостудія — Лабораторна робота №15"); Pause(); }
        static double CalculateSessionCost(double h, int p = 0) => 800.0 + h * 650.0 + p * 25.0;
        static void RunPriceCalculation(string r) { if (!RequireAdmin(r)) { Pause(); return; } Console.WriteLine($"Вартість: {CalculateSessionCost(ReadDouble("Години: ", 0.5, 12), ReadInt("Дод. фото: ", 0, 500)):F2} грн"); Pause(); }
        static void RunTabulation(string r) { if (!RequireAdmin(r)) { Pause(); return; } for (double h = 1; h <= 5; h++) Console.WriteLine($"{h} год = {CalculateSessionCost(h):F2} грн"); Pause(); }
        static void ShowTwoWayTable(string r) { if (!RequireAdmin(r)) { Pause(); return; } Console.WriteLine("Таблиця завантаженості."); Pause(); }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse((Console.ReadLine() ?? "").Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= min && v <= max) return v;
                Console.WriteLine($"Межі: {min}..{max}");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine() ?? "", out int v) && v >= min && v <= max) return v;
                Console.WriteLine($"Межі: {min}..{max}");
            }
        }

        static void Pause() { Console.WriteLine("\nНатисніть будь-яку клавішу..."); Console.ReadKey(); }
    }
}