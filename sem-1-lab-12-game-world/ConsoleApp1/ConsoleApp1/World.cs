
using System;
using System.Collections.Generic;
using System.IO;

public class World
{
    private readonly char[,] _map;
    private readonly List<GameObject> _objects;

    public int Width { get; }
    public int Height { get; }

    public Player Player { get; }

    public int PlayerX { get; }
    public int PlayerY { get; }

    private World(
        int width,
        int height,
        char[,] map,
        List<GameObject> objects,
        Player player,
        int playerX,
        int playerY)
    {
        Width = width;
        Height = height;
        _map = map;
        _objects = objects;
        Player = player;
        PlayerX = playerX;
        PlayerY = playerY;
    }

    // Статическая загрузка игрового мира
    public static World Load(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException(
                "Файл world.txt не найден.", path);

        string[] lines = File.ReadAllLines(path);

        if (lines.Length < 2)
            throw new FormatException("Файл карты пуст.");

        string[] dimensions = lines[0].Split('|');

        if (dimensions.Length != 2 ||
            !int.TryParse(dimensions[0], out int width) ||
            !int.TryParse(dimensions[1], out int height))
        {
            throw new FormatException(
                "Неверный формат размеров карты.");
        }

        if (width <= 0 || height <= 0)
            throw new FormatException("Размеры карты должны быть положительными.");

        if (lines.Length != height + 1)
            throw new FormatException(
                "Количество строк карты не совпадает с высотой.");

        char[,] map = new char[height, width];

        List<GameObject> objects = new List<GameObject>();

        int playerX = -1;
        int playerY = -1;
        int playerCount = 0;

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];

            if (row.Length != width)
                throw new FormatException(
                    $"Неверная ширина карты в строке {y + 1}.");

            for (int x = 0; x < width; x++)
            {
                char symbol = row[x];

                switch (symbol)
                {
                    case '#':
                    case '.':
                        map[y, x] = symbol;
                        break;

                    case 'P':
                        playerX = x;
                        playerY = y;
                        playerCount++;

                        map[y, x] = '.';
                        break;

                    case 'M':
                        objects.Add(new Monster(x, y));
                        map[y, x] = '.';
                        break;

                    case 'F':
                        objects.Add(new Fire(x, y));
                        map[y, x] = '.';
                        break;

                    case 'C':
                        objects.Add(new Chest(x, y));
                        map[y, x] = '.';
                        break;

                    default:
                        throw new FormatException(
                            $"Неизвестный символ карты: {symbol}");
                }
            }
        }

        if (playerCount != 1)
            throw new FormatException(
                "На карте должен находиться ровно один игрок.");

        Player player = new Player();

        return new World(
            width,
            height,
            map,
            objects,
            player,
            playerX,
            playerY
        );
    }

    // Проверка координат
    public bool IsInside(int x, int y)
    {
        return x >= 0 && x < Width &&
               y >= 0 && y < Height;
    }

    // Поиск объекта по координатам
    public GameObject? GetObjectAt(int x, int y)
    {
        if (!IsInside(x, y))
            return null;

        return _objects.Find(
            obj => obj.X == x && obj.Y == y
        );
    }

    // Получение текущего изображения карты
    public string[] GetMapRows()
    {
        char[,] displayMap = new char[Height, Width];

        // Копируем основу карты
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                displayMap[y, x] = _map[y, x];
            }
        }

        // Размещаем игровые объекты
        foreach (GameObject obj in _objects)
        {
            displayMap[obj.Y, obj.X] = obj.MapSymbol;
        }

        // Размещаем игрока
        displayMap[PlayerY, PlayerX] = 'P';

        // Преобразуем карту в массив строк
        string[] rows = new string[Height];

        for (int y = 0; y < Height; y++)
        {
            char[] row = new char[Width];

            for (int x = 0; x < Width; x++)
            {
                row[x] = displayMap[y, x];
            }

            rows[y] = new string(row);
        }

        return rows;
    }
}
