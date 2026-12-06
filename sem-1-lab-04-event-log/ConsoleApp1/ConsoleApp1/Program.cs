using System.Globalization;

class LogEntry
{
    public DateTime Timestamp;
    public string Level = "";
    public string Category = "";
    public string Message = "";
}

class Program
{
    static void Main(string[] args)
    {
        // Читаем файл
        string filePath = Path.Combine(
            AppContext.BaseDirectory,
            "event_server.log"
        );

        string[] lines = File.ReadAllLines(filePath);

        // Преобразуем строки в записи
        LogEntry[] entries = ParseLog(lines);

        Console.WriteLine("Всего записей: " + entries.Length);

        // Фильтрация по дате
        Console.Write("Введите дату (yyyy-MM-dd): ");
        string dateText = Console.ReadLine() ?? "";

        if (DateTime.TryParseExact(
            dateText,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime date))
        {
            LogEntry[] dateEntries = FilterByDate(entries, date);
            Console.WriteLine("Записей за эту дату: " + dateEntries.Length);
        }
        else
        {
            Console.WriteLine("Неверный формат даты.");
        }

        // Фильтрация по уровню
        Console.WriteLine();
        Console.WriteLine("Статистика по уровням:");

        Console.WriteLine("Info: " + CountByLevel(entries, "Info"));
        Console.WriteLine("Warning: " + CountByLevel(entries, "Warning"));
        Console.WriteLine("Error: " + CountByLevel(entries, "Error"));
        Console.WriteLine("Fatal: " + CountByLevel(entries, "Fatal"));

        // Фильтрация по категории
        LogEntry[] databaseEntries =
            FilterByCategory(entries, "Database");

        Console.WriteLine();
        Console.WriteLine("Событий Database: " + databaseEntries.Length);

        // Поиск текста
        LogEntry[] searchResults = Search(entries, "database");

        Console.WriteLine("Найдено сообщений с database: " +
                          searchResults.Length);

        // Определение статуса сервера
        Console.WriteLine();
        Console.WriteLine("Статус сервера:");
        Console.WriteLine(GetServerStatus(entries));
    }

    // Преобразование строк в записи журнала
    static LogEntry[] ParseLog(string[] lines)
    {
        LogEntry[] entries = new LogEntry[lines.Length];

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];

            LogEntry entry = new LogEntry();

            entry.Timestamp = DateTime.ParseExact(
                line.Substring(0, 23),
                "yyyy-MM-dd HH:mm:ss.fff",
                CultureInfo.InvariantCulture
            );

            int firstOpen = line.IndexOf('[');
            int firstClose = line.IndexOf(']');

            entry.Level = line.Substring(
                firstOpen + 1,
                firstClose - firstOpen - 1
            );

            int secondOpen = line.IndexOf('[', firstClose + 1);
            int secondClose = line.IndexOf(']', secondOpen);

            entry.Category = line.Substring(
                secondOpen + 1,
                secondClose - secondOpen - 1
            );

            entry.Message = line.Substring(secondClose + 1).Trim();

            entries[i] = entry;
        }

        return entries;
    }

    // Фильтрация по дате
    static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        List<LogEntry> result = new List<LogEntry>();

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Timestamp.Date == date.Date)
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    // Фильтрация по уровню
    static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        List<LogEntry> result = new List<LogEntry>();

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == level)
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    // Фильтрация по категории
    static LogEntry[] FilterByCategory(
        LogEntry[] entries,
        string category)
    {
        List<LogEntry> result = new List<LogEntry>();

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Category == category)
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    // Поиск текста в сообщениях без учёта регистра
    static LogEntry[] Search(LogEntry[] entries, string text)
    {
        List<LogEntry> result = new List<LogEntry>();

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Message.Contains(
                text,
                StringComparison.OrdinalIgnoreCase))
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    // Подсчёт записей определённого уровня
    static int CountByLevel(LogEntry[] entries, string level)
    {
        int count = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == level)
            {
                count++;
            }
        }

        return count;
    }

    // Определение состояния сервера
    static string GetServerStatus(LogEntry[] entries)
    {
        bool hasFatalServerError = false;
        bool hasError = false;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == "Fatal" &&
                entries[i].Category == "Server")
            {
                hasFatalServerError = true;
            }

            if (entries[i].Level == "Error")
            {
                hasError = true;
            }
        }

        if (hasFatalServerError)
        {
            return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
        }

        if (hasError)
        {
            return "Есть ошибки: требуется проверка";
        }

        return "Сервер работает штатно";
    }
}
