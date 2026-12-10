
using System;
using System.Collections.Generic;
using System.IO;

public class GameServer
{
    // Список для последовательного хранения игроков
    private readonly List<Player> _players = new List<Player>();

    // Словарь для поиска игроков по логину
    private readonly Dictionary<string, Player> _playersByLogin =
        new Dictionary<string, Player>(StringComparer.OrdinalIgnoreCase);

    // Загрузка игроков из CSV-файла
    public int LoadPlayersFromFile(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("Файл players.csv не найден.", path);

        string[] lines = File.ReadAllLines(path);

        int loadedCount = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            string[] data = lines[i].Split('|');

            if (data.Length != 4)
                throw new FormatException(
                    $"Ошибка в строке {i + 1}: должно быть 4 поля.");

            string login = data[0].Trim();

            if (!int.TryParse(data[1], out int level))
                throw new FormatException(
                    $"Ошибка уровня в строке {i + 1}.");

            if (!int.TryParse(data[2], out int health))
                throw new FormatException(
                    $"Ошибка здоровья в строке {i + 1}.");

            if (!bool.TryParse(data[3], out bool isOnline))
                throw new FormatException(
                    $"Ошибка статуса в строке {i + 1}.");

            if (_playersByLogin.ContainsKey(login))
                throw new InvalidOperationException(
                    $"Игрок {login} уже существует.");

            Player player = new Player(login, level, health, isOnline);

            _players.Add(player);
            _playersByLogin.Add(player.Login, player);

            loadedCount++;
        }

        return loadedCount;
    }

    // Подключение нового игрока
    public void ConnectPlayer(string login, int level, int health)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Логин не может быть пустым.");

        if (_playersByLogin.ContainsKey(login))
            throw new InvalidOperationException(
                "Игрок с таким логином уже существует.");

        Player player = new Player(login, level, health, true);

        _players.Add(player);
        _playersByLogin.Add(player.Login, player);
    }

    // Отключение игрока
    public void DisconnectPlayer(string login)
    {
        Player? player = FindPlayer(login);

        if (player == null)
            throw new InvalidOperationException("Игрок не найден.");

        if (!player.IsOnline)
            throw new InvalidOperationException("Игрок уже отключён.");

        player.Disconnect();
    }

    // Вывод списка всех игроков
    public void ShowAllPlayers()
    {
        if (_players.Count == 0)
        {
            Console.WriteLine("На сервере пока нет игроков.");
            return;
        }

        Console.WriteLine("\n===== СПИСОК ИГРОКОВ =====");

        foreach (Player player in _players)
        {
            Console.WriteLine(
                $"{player.Login} | Уровень: {player.Level} | " +
                $"Здоровье: {player.Health} | " +
                $"Статус: {(player.IsOnline ? "В сети" : "Не в сети")}"
            );
        }
    }

    // Поиск игрока по логину
    public Player? FindPlayer(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
            return null;

        _playersByLogin.TryGetValue(login.Trim(), out Player? player);

        return player;
    }

    // Изменение характеристик игрока
    public void ChangePlayerStats(string login, int level, int health)
    {
        Player? player = FindPlayer(login);

        if (player == null)
            throw new InvalidOperationException("Игрок не найден.");

        // Проверяем значения до изменения характеристик
        if (level < 1)
            throw new ArgumentException("Уровень должен быть не меньше 1.");

        if (health < 0)
            throw new ArgumentException("Здоровье не может быть отрицательным.");

        player.SetLevel(level);
        player.SetHealth(health);
    }

    // Отображение информации об игроке
    public void ShowPlayerInfo(string login)
    {
        Player? player = FindPlayer(login);

        if (player == null)
            throw new InvalidOperationException("Игрок не найден.");

        player.ShowInfo();
    }
}
