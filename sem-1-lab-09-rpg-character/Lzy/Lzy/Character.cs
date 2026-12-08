using System;
using System.Collections.Generic;

public class Character
{
    // Неизменяемые поля
    private readonly string _name;
    private readonly int _maxHealth;

    // Инвентарь
    private readonly List<string> _inventory = new List<string>();

    // Характеристики персонажа
    public string Name => _name;
    public string CharacterClass { get; }
    public int MaxHealth => _maxHealth;

    public int Health { get; private set; }
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Gold { get; private set; }
    public int Strength { get; private set; }
    public int Defense { get; private set; }

    // Инвентарь доступен только для чтения
    public IReadOnlyList<string> Inventory => _inventory.AsReadOnly();

    // Конструктор
    public Character(
        string name,
        string characterClass,
        int maxHealth,
        int level,
        int experience,
        int gold,
        int strength,
        int defense)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя не может быть пустым.");

        if (string.IsNullOrWhiteSpace(characterClass))
            throw new ArgumentException("Класс персонажа не может быть пустым.");

        if (maxHealth <= 0)
            throw new ArgumentException("Максимальное здоровье должно быть больше нуля.");

        if (level <= 0)
            throw new ArgumentException("Уровень должен быть больше нуля.");

        if (experience < 0 || gold < 0 || strength < 0 || defense < 0)
            throw new ArgumentException("Характеристики не могут быть отрицательными.");

        _name = name;
        CharacterClass = characterClass;
        _maxHealth = maxHealth;

        Health = maxHealth;
        Level = level;
        Experience = experience;
        Gold = gold;
        Strength = strength;
        Defense = defense;
    }

    // Получение урона
    public void TakeDamage(int damage)
    {
        if (damage < 0)
            throw new ArgumentOutOfRangeException(nameof(damage));

        Health = Math.Max(0, Health - damage);
    }

    // Восстановление здоровья
    public void Heal(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        Health = (int)Math.Min((long)MaxHealth, (long)Health + amount);
    }

    // Получение опыта
    public void AddExperience(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        Experience = checked(Experience + amount);
    }

    // Повышение уровня
    public void LevelUp()
    {
        if (Experience < 100)
            throw new InvalidOperationException("Недостаточно опыта для повышения уровня.");

        Level = checked(Level + 1);
        Experience -= 100;

        Strength = checked(Strength + 2);
        Defense = checked(Defense + 1);
    }

    // Получение золота
    public void AddGold(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        Gold = checked(Gold + amount);
    }

    // Трата золота
    public void SpendGold(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (amount > Gold)
            throw new InvalidOperationException("Недостаточно золота.");

        Gold -= amount;
    }

    // Добавление предмета
    public void AddItem(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
            throw new InvalidOperationException("Название предмета некорректно.");

        _inventory.Add(item);
    }

    // Удаление предмета
    public void RemoveItem(string item)
    {
        if (string.IsNullOrWhiteSpace(item) || !_inventory.Remove(item))
            throw new InvalidOperationException("Предмет не найден в инвентаре.");
    }

    // Вывод информации
    public void ShowInfo()
    {
        Console.WriteLine("\n===== ПЕРСОНАЖ =====");
        Console.WriteLine($"Имя: {Name}");
        Console.WriteLine($"Класс: {CharacterClass}");
        Console.WriteLine($"Уровень: {Level}");
        Console.WriteLine($"Опыт: {Experience}/100");
        Console.WriteLine($"Здоровье: {Health}/{MaxHealth}");
        Console.WriteLine($"Золото: {Gold}");
        Console.WriteLine($"Сила: {Strength}");
        Console.WriteLine($"Защита: {Defense}");

        Console.WriteLine("\nИнвентарь:");

        if (_inventory.Count == 0)
        {
            Console.WriteLine("Пусто");
        }
        else
        {
            foreach (string item in _inventory)
                Console.WriteLine("- " + item);
        }
    }
}