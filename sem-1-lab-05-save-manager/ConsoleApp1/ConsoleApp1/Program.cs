using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Xml;

// Запись из index.json
public class SaveEntry
{
    [JsonProperty("name")]
    public string Name { get; set; } = "";

    [JsonProperty("file")]
    public string File { get; set; } = "";

    [JsonProperty("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}

// Координаты персонажа
public class Position
{
    [JsonProperty("x")]
    public int X { get; set; }

    [JsonProperty("y")]
    public int Y { get; set; }
}

// Данные игрового сохранения
public class SaveData
{
    [JsonProperty("character")]
    public string Character { get; set; } = "";

    [JsonProperty("map")]
    public string Map { get; set; } = "";

    [JsonProperty("position")]
    public Position Position { get; set; } = new Position();

    [JsonProperty("health")]
    public int Health { get; set; }

    [JsonProperty("inventory")]
    public List<string> Inventory { get; set; } = new List<string>();
}

class Program
{
    static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
    {
        Formatting = Newtonsoft.Json.Formatting.Indented,
        DateFormatString = "yyyy-MM-dd'T'HH:mm:ss"
    };

    static void Main(string[] args)
    {
        // Рабочая папка программы
        string baseDirectory = AppContext.BaseDirectory;

        string indexPath = Path.Combine(baseDirectory, "index.json");
        string savesDirectory = Path.Combine(baseDirectory, "saves");
        string backupsDirectory = Path.Combine(baseDirectory, "backups");

        // Создаём необходимые каталоги
        Directory.CreateDirectory(savesDirectory);
        Directory.CreateDirectory(backupsDirectory);

        // Загружаем индекс
        List<SaveEntry>? entries = LoadIndex(indexPath);

        if (entries == null)
        {
            return;
        }

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========== SAVE MANAGER ==========");
            Console.WriteLine("1. Показать список сохранений");
            Console.WriteLine("2. Посмотреть данные сохранения");
            Console.WriteLine("3. Изменить данные сохранения");
            Console.WriteLine("4. Создать резервную копию");
            Console.WriteLine("5. Восстановить резервную копию");
            Console.WriteLine("6. Удалить сохранение");
            Console.WriteLine("7. Выйти");
            Console.WriteLine("==================================");

            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    ShowSaveList(entries);
                    break;

                case "2":
                    {
                        SaveEntry? entry = AskForSave(entries);

                        if (entry != null)
                        {
                            SaveData? save = LoadSave(savesDirectory, entry);

                            if (save != null)
                            {
                                PrintSave(entry, save);
                            }
                        }

                        break;
                    }

                case "3":
                    {
                        SaveEntry? entry = AskForSave(entries);

                        if (entry != null)
                        {
                            SaveData? save = LoadSave(savesDirectory, entry);

                            if (save != null)
                            {
                                EditSave(save);

                                if (SaveGame(savesDirectory, entry, save))
                                {
                                    entry.UpdatedAt = DateTime.Now;
                                    SaveIndex(indexPath, entries);

                                    Console.WriteLine("Сохранение успешно изменено!");
                                }
                            }
                        }

                        break;
                    }

                case "4":
                    {
                        SaveEntry? entry = AskForSave(entries);

                        if (entry != null)
                        {
                            CreateBackup(savesDirectory, backupsDirectory, entry);
                        }

                        break;
                    }

                case "5":
                    {
                        SaveEntry? entry = AskForSave(entries);

                        if (entry != null)
                        {
                            RestoreBackup(savesDirectory, backupsDirectory, entry);
                        }

                        break;
                    }

                case "6":
                    {
                        SaveEntry? entry = AskForSave(entries);

                        if (entry != null)
                        {
                            DeleteSave(
                                savesDirectory,
                                indexPath,
                                entries,
                                entry
                            );
                        }

                        break;
                    }

                case "7":
                    running = false;
                    Console.WriteLine("Выход из программы.");
                    break;

                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }

    // Загрузка индекса
    static List<SaveEntry>? LoadIndex(string indexPath)
    {
        try
        {
            if (!System.IO.File.Exists(indexPath))
            {
                Console.WriteLine("Ошибка: файл index.json не найден.");
                return null;
            }

            string json = System.IO.File.ReadAllText(indexPath);

            List<SaveEntry>? entries =
                JsonConvert.DeserializeObject<List<SaveEntry>>(json);

            if (entries == null)
            {
                Console.WriteLine("Ошибка: индекс пуст или имеет неверный формат.");
                return null;
            }

            return entries;
        }
        catch (Newtonsoft.Json.JsonException)
        {
            Console.WriteLine("Ошибка: некорректный JSON в index.json.");
            return null;
        }
        catch (IOException ex)
        {
            Console.WriteLine("Ошибка чтения индекса: " + ex.Message);
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Нет доступа к файлу index.json.");
            return null;
        }
    }

    // Загрузка конкретного сохранения
    static SaveData? LoadSave(string savesDirectory, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.File);

        try
        {
            if (!System.IO.File.Exists(path))
            {
                Console.WriteLine("Ошибка: файл сохранения не найден: " + entry.File);
                return null;
            }

            string json = System.IO.File.ReadAllText(path);

            SaveData? save = JsonConvert.DeserializeObject<SaveData>(json);

            if (save == null)
            {
                Console.WriteLine("Ошибка: файл сохранения пуст.");
                return null;
            }

            return save;
        }
        catch (Newtonsoft.Json.JsonException)
        {
            Console.WriteLine("Ошибка: некорректный JSON в " + entry.File);
            return null;
        }
        catch (IOException ex)
        {
            Console.WriteLine("Ошибка чтения сохранения: " + ex.Message);
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Нет доступа к файлу " + entry.File);
            return null;
        }
    }

    // Вывод данных сохранения
    static void PrintSave(SaveEntry entry, SaveData save)
    {
        Console.WriteLine("\n========== СОХРАНЕНИЕ ==========");
        Console.WriteLine("Название: " + entry.Name);
        Console.WriteLine("Файл: " + entry.File);
        Console.WriteLine("Последнее изменение: " +
                          entry.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ss"));

        Console.WriteLine("\nПерсонаж: " + save.Character);
        Console.WriteLine("Карта: " + save.Map);
        Console.WriteLine("Координаты: X = " + save.Position.X +
                          ", Y = " + save.Position.Y);
        Console.WriteLine("Здоровье: " + save.Health);

        Console.WriteLine("Инвентарь:");

        if (save.Inventory.Count == 0)
        {
            Console.WriteLine("  Пусто");
        }
        else
        {
            foreach (string item in save.Inventory)
            {
                Console.WriteLine("  - " + item);
            }
        }

        Console.WriteLine("================================");
    }

    // Поиск сохранения по имени
    static SaveEntry? FindByName(List<SaveEntry> entries, string name)
    {
        return entries.FirstOrDefault(
            entry => entry.Name.Equals(
                name,
                StringComparison.OrdinalIgnoreCase
            )
        );
    }

    // Запись сохранения
    static bool SaveGame(
        string savesDirectory,
        SaveEntry entry,
        SaveData save)
    {
        try
        {
            string path = Path.Combine(savesDirectory, entry.File);

            string json = JsonConvert.SerializeObject(save, JsonSettings);

            System.IO.File.WriteAllText(path, json);

            return true;
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is Newtonsoft.Json.JsonException)
        {
            Console.WriteLine("Ошибка записи сохранения: " + ex.Message);
            return false;
        }
    }

    // Сохранение индекса
    static bool SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        try
        {
            string json = JsonConvert.SerializeObject(entries, JsonSettings);

            System.IO.File.WriteAllText(indexPath, json);

            return true;
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is Newtonsoft.Json.JsonException)
            {
            Console.WriteLine("Ошибка записи индекса: " + ex.Message);
            return false;
        }
    }

    // Создание резервной копии
    static void CreateBackup(
        string savesDirectory,
        string backupsDirectory,
        SaveEntry entry)
    {
        string source = Path.Combine(savesDirectory, entry.File);
        string backup = Path.Combine(backupsDirectory, entry.File);

        try
        {
            if (!System.IO.File.Exists(source))
            {
                Console.WriteLine("Невозможно создать копию: файл не найден.");
                return;
            }

            Directory.CreateDirectory(backupsDirectory);

            System.IO.File.Copy(source, backup, true);

            Console.WriteLine("Резервная копия создана!");
        }
        catch (IOException ex)
        {
            Console.WriteLine("Ошибка создания копии: " + ex.Message);
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Нет доступа для создания резервной копии.");
        }
    }

    // Восстановление резервной копии
    static void RestoreBackup(
        string savesDirectory,
        string backupsDirectory,
        SaveEntry entry)
    {
        string backup = Path.Combine(backupsDirectory, entry.File);
        string destination = Path.Combine(savesDirectory, entry.File);

        try
        {
            if (!System.IO.File.Exists(backup))
            {
                Console.WriteLine("Резервная копия не найдена.");
                return;
            }

            System.IO.File.Copy(backup, destination, true);

            entry.UpdatedAt = DateTime.Now;

            Console.WriteLine("Сохранение успешно восстановлено!");
        }
        catch (IOException ex)
        {
            Console.WriteLine("Ошибка восстановления: " + ex.Message);
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Нет доступа для восстановления сохранения.");
        }
    }

    // Удаление сохранения
    static void DeleteSave(
        string savesDirectory,
        string indexPath,
        List<SaveEntry> entries,
        SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.File);

        try
        {
            if (System.IO.File.Exists(path))
            {
                System.IO.File.Delete(path);
                Console.WriteLine("Файл сохранения удалён.");
            }
            else
            {
                Console.WriteLine("Файл не найден. Запись всё равно будет удалена из индекса.");
            }
        }
        catch (IOException ex)
        {
            Console.WriteLine("Ошибка удаления файла: " + ex.Message);
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Нет доступа к файлу. Запись будет удалена из индекса.");
        }

        entries.Remove(entry);

        SaveIndex(indexPath, entries);

        Console.WriteLine("Запись удалена из индекса.");
    }

    // Вывод списка сохранений
    static void ShowSaveList(List<SaveEntry> entries)
    {
        Console.WriteLine("\n========== СПИСОК СОХРАНЕНИЙ ==========");

        if (entries.Count == 0)
        {
            Console.WriteLine("Сохранений нет.");
            return;
        }

        foreach (SaveEntry entry in entries)
        {
            Console.WriteLine(
                entry.Name + " | " +
                entry.File + " | " +
                entry.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ss")
            );
        }
    }

    // Запрос имени сохранения
    static SaveEntry? AskForSave(List<SaveEntry> entries)
    {
        Console.Write("\nВведите имя сохранения: ");

        string name = Console.ReadLine() ?? "";

        SaveEntry? entry = FindByName(entries, name);

        if (entry == null)
        {
            Console.WriteLine("Сохранение с таким именем не найдено.");
        }

        return entry;
    }

    // Редактирование сохранения
    static void EditSave(SaveData save)
    {
        Console.WriteLine("\nОставьте поле пустым, если не хотите его менять.");

        Console.Write("Новая карта: ");
        string map = Console.ReadLine() ?? "";

        if (!string.IsNullOrWhiteSpace(map))
        {
            save.Map = map;
        }

        Console.Write("Новая координата X: ");
        string xText = Console.ReadLine() ?? "";

        if (int.TryParse(xText, out int x))
        {
            save.Position.X = x;
        }
        else if (!string.IsNullOrWhiteSpace(xText))
        {
            Console.WriteLine("Некорректное значение X. Оно не изменено.");
        }

        Console.Write("Новая координата Y: ");
        string yText = Console.ReadLine() ?? "";

        if (int.TryParse(yText, out int y))
        {
            save.Position.Y = y;
        }
        else if (!string.IsNullOrWhiteSpace(yText))
        {
            Console.WriteLine("Некорректное значение Y. Оно не изменено.");
        }

        Console.Write("Новое здоровье: ");
        string healthText = Console.ReadLine() ?? "";

        if (int.TryParse(healthText, out int health))
        {
            save.Health = health;
        }
        else if (!string.IsNullOrWhiteSpace(healthText))
        {
            Console.WriteLine("Некорректное значение здоровья. Оно не изменено.");
        }

        Console.Write("Новый инвентарь (предметы через запятую): ");
        string inventoryText = Console.ReadLine() ?? "";

        if (!string.IsNullOrWhiteSpace(inventoryText))
        {
            save.Inventory = inventoryText
                .Split(',')
                .Select(item => item.Trim())
                .Where(item => item.Length > 0)
                .ToList();
        }
    }
}