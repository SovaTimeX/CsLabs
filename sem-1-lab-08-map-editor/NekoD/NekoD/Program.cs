
using System;
using System.IO;

internal class Program
{
    private static Map _map = null!;

    private static void Main()
    {
        try
        {
            LoadMap();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===== РЕДАКТОР КАРТЫ =====");
                Console.WriteLine("1 - Показать карту");
                Console.WriteLine("2 - Изменить клетку");
                Console.WriteLine("3 - Переместить игрока");
                Console.WriteLine("4 - Создать снимок карты");
                Console.WriteLine("5 - Восстановить снимок");
                Console.WriteLine("6 - Создать новую карту");
                Console.WriteLine("7 - Показать сохранённые снимки");
                Console.WriteLine("0 - Выход");
                Console.Write("\nВыберите команду: ");

                string? command = Console.ReadLine();

                try
                {
                    switch (command)
                    {
                        case "1":
                            _map.Display();
                            break;

                        case "2":
                            ChangeCell();
                            break;

                        case "3":
                            MovePlayer();
                            break;

                        case "4":
                            CreateSnapshot();
                            break;

                        case "5":
                            RestoreSnapshot();
                            break;

                        case "6":
                            CreateNewMap();
                            break;

                        case "7":
                            ShowSnapshots();
                            break;

                        case "0":
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Неизвестная команда.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Не удалось запустить программу: " + ex.Message);
        }

        Console.WriteLine("Программа завершена.");
    }

    private static void LoadMap()
    {
        string path = Path.Combine(
            AppContext.BaseDirectory,
            "map.txt"
        );

        if (!File.Exists(path))
            throw new FileNotFoundException("Файл map.txt не найден.");

        string[] lines = File.ReadAllLines(path);

        string[] size = lines[0].Split('|');

        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);

        if (lines.Length != height + 1)
            throw new FormatException("Неверное количество строк карты.");

        _map = new Map(width, height);

        for (int y = 0; y < height; y++)
        {
            if (lines[y + 1].Length != width)
                throw new FormatException("Неверная ширина строки карты.");

            for (int x = 0; x < width; x++)
            {
                char symbol = lines[y + 1][x];

                switch (symbol)
                {
                    case '#':
                        _map.SetCell(new Position(x, y), CellType.Wall);
                        break;

                    case '.':
                        _map.SetCell(new Position(x, y), CellType.Ground);
                        break;

                    case 'W':
                    case '~':
                        _map.SetCell(new Position(x, y), CellType.Water);
                        break;

                    case '^':
                        _map.SetCell(new Position(x, y), CellType.Lava);
                        break;

                    case 'P':
                        _map.PlacePlayer(new Position(x, y));
                        break;

                    default:
                        throw new FormatException(
                            $"Неизвестный символ '{symbol}' в строке {y + 2}."
                        );
                }
            }
        }

        Console.WriteLine("Карта успешно загружена!");
    }

    private static void ChangeCell()
    {
        Console.Write("Введите координату X: ");
        int x = int.Parse(Console.ReadLine()!);

        Console.Write("Введите координату Y: ");
        int y = int.Parse(Console.ReadLine()!);

        Console.WriteLine("\nВыберите тип клетки:");
        Console.WriteLine("1 - Земля");
        Console.WriteLine("2 - Стена");
        Console.WriteLine("3 - Вода");
        Console.WriteLine("4 - Лава");
        Console.Write("Ваш выбор: ");

        int choice = int.Parse(Console.ReadLine()!);

        CellType type = choice switch
        {
            1 => CellType.Ground,
            2 => CellType.Wall,
            3 => CellType.Water,
            4 => CellType.Lava,
            _ => throw new ArgumentException("Неверный тип клетки.")
        };

        _map.SetCell(new Position(x, y), type);

        Console.WriteLine("Клетка изменена!");
    }

    private static void MovePlayer()
    {
        Console.Write("Введите новые координаты X: ");
        int x = int.Parse(Console.ReadLine()!);

        Console.Write("Введите новые координаты Y: ");
        int y = int.Parse(Console.ReadLine()!);

        _map.MovePlayer(new Position(x, y));

        Console.WriteLine("Игрок перемещён!");
    }

    private static void CreateSnapshot()
    {
        Console.Write("Введите название снимка: ");
        string name = Console.ReadLine()!;

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название не может быть пустым.");

        _map.CreateSnapshot(name);

        Console.WriteLine("Снимок создан!");
    }

    private static void RestoreSnapshot()
    {
        Console.Write("Введите название снимка: ");
        string name = Console.ReadLine()!;

        _map.RestoreSnapshot(name);

        Console.WriteLine("Снимок восстановлен!");
    }

    private static void CreateNewMap()
    {
        Console.Write("Введите ширину карты: ");
        int width = int.Parse(Console.ReadLine()!);

        Console.Write("Введите высоту карты: ");
        int height = int.Parse(Console.ReadLine()!);

        _map = new Map(width, height);

        Console.WriteLine("Новая карта создана!");
    }

    private static void ShowSnapshots()
    {
        string[] names = _map.GetSnapshotNames();

        if (names.Length == 0)
        {
            Console.WriteLine("Сохранённых снимков нет.");
            return;
        }

        Console.WriteLine("Сохранённые снимки:");

        foreach (string name in names)
        {
            Console.WriteLine("- " + name);
        }
    }
}
