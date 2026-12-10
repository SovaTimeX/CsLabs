
using System;

public class Player
{
    // Логин нельзя изменить после создания игрока
    public string Login { get; }

    // Характеристики игрока
    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; private set; }

    // Конструктор
    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Логин не может быть пустым.");

        if (level < 1)
            throw new ArgumentException("Уровень должен быть не меньше 1.");

        if (health < 0)
            throw new ArgumentException("Здоровье не может быть отрицательным.");

        Login = login;
        Level = level;
        Health = health;
        IsOnline = isOnline;
    }

    // Подключение игрока
    public void Connect()
    {
        IsOnline = true;
    }

    // Отключение игрока
    public void Disconnect()
    {
        IsOnline = false;
    }

    // Изменение уровня
    public void SetLevel(int level)
    {
        if (level < 1)
            throw new ArgumentException("Уровень должен быть не меньше 1.");

        Level = level;
    }

    // Изменение здоровья
    public void SetHealth(int health)
    {
        if (health < 0)
            throw new ArgumentException("Здоровье не может быть отрицательным.");

        Health = health;
    }

    // Вывод информации
    public void ShowInfo()
    {
        Console.WriteLine("\n===== ИНФОРМАЦИЯ ОБ ИГРОКЕ =====");
        Console.WriteLine($"Логин: {Login}");
        Console.WriteLine($"Уровень: {Level}");
        Console.WriteLine($"Здоровье: {Health}");
        Console.WriteLine($"Статус: {(IsOnline ? "В сети" : "Не в сети")}");
    }
}
