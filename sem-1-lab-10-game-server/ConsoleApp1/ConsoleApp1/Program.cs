
using System;
using System.IO;

internal class Program
{
    private static GameServer _server = new GameServer();

    private static void Main()
    {
        // Автоматическая загрузка игроков
        try
        {
            string path = Path.Combine(
                AppContext.BaseDirectory,
                "players.csv"
            );

            int count = _server.LoadPlayersFromFile(path);

            Console.WriteLine($"Загружено игроков: {count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка загрузки: " + ex.Message);
            return;
        }

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== GAME SERVER =====");
            Console.WriteLine("1 - Подключить игрока");
            Console.WriteLine("2 - Отключить игрока");
            Console.WriteLine("3 - Показать всех игроков");
            Console.WriteLine("4 - Найти игрока");
            Console.WriteLine("5 - Изменить характеристики");
            Console.WriteLine("6 - Показать информацию об игроке");
            Console.WriteLine("0 - Выход");

            Console.Write("\nВыберите команду: ");
            string command = Console.ReadLine() ?? "";

            try
            {
                switch (command)
                {
                    case "1":
                        ConnectPlayer();
                        break;

                    case "2":
                        DisconnectPlayer();
                        break;

                    case "3":
                        _server.ShowAllPlayers();
                        break;

                    case "4":
                        FindPlayer();
                        break;

                    case "5":
                        ChangePlayerStats();
                        break;

                    case "6":
                        ShowPlayerInfo();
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

        Console.WriteLine("Сервер остановлен.");
    }

    // Подключение игрока
    private static void ConnectPlayer()
    {
        Console.Write("Введите логин: ");
        string login = ReadLogin();

        Console.Write("Введите уровень: ");
        int level = ReadNumber();

        Console.Write("Введите здоровье: ");
        int health = ReadNumber();

        _server.ConnectPlayer(login, level, health);

        Console.WriteLine("Игрок успешно подключён!");
    }

    // Отключение игрока
    private static void DisconnectPlayer()
    {
        Console.Write("Введите логин игрока: ");
        string login = ReadLogin();

        _server.DisconnectPlayer(login);

        Console.WriteLine("Игрок отключён.");
    }

    // Поиск игрока
    private static void FindPlayer()
    {
        Console.Write("Введите логин игрока: ");
        string login = ReadLogin();

        Player? player = _server.FindPlayer(login);

        if (player == null)
        {
            Console.WriteLine("Игрок не найден.");
            return;
        }

        Console.WriteLine($"Игрок {player.Login} найден!");
    }

    // Изменение характеристик
    private static void ChangePlayerStats()
    {
        Console.Write("Введите логин игрока: ");
        string login = ReadLogin();

        Console.Write("Введите новый уровень: ");
        int level = ReadNumber();

        Console.Write("Введите новое здоровье: ");
        int health = ReadNumber();

        _server.ChangePlayerStats(login, level, health);

        Console.WriteLine("Характеристики успешно изменены!");
    }

    // Подробная информация об игроке
    private static void ShowPlayerInfo()
    {
        Console.Write("Введите логин игрока: ");
        string login = ReadLogin();

        _server.ShowPlayerInfo(login);
    }

    // Чтение логина
    private static string ReadLogin()
    {
        return (Console.ReadLine() ?? "").Trim();
    }

    // Чтение целого числа
    private static int ReadNumber()
    {
        string input = Console.ReadLine() ?? "";

        if (!int.TryParse(input, out int number))
            throw new ArgumentException("Введите целое число.");

        return number;
    }
}
