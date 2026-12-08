
using System;
using System.IO;

internal class Program
{
    private static Character _character = null!;

    private static void Main()
    {
        try
        {
            LoadCharacter();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===== RPG CHARACTER =====");
                Console.WriteLine("1 - Показать информацию");
                Console.WriteLine("2 - Получить урон");
                Console.WriteLine("3 - Восстановить здоровье");
                Console.WriteLine("4 - Получить опыт");
                Console.WriteLine("5 - Получить золото");
                Console.WriteLine("6 - Потратить золото");
                Console.WriteLine("7 - Повысить уровень");
                Console.WriteLine("8 - Добавить предмет");
                Console.WriteLine("9 - Удалить предмет");
                Console.WriteLine("0 - Выход");

                Console.Write("\nВыберите команду: ");
                string? command = Console.ReadLine();

                try
                {
                    switch (command)
                    {
                        case "1":
                            _character.ShowInfo();
                            break;

                        case "2":
                            Console.Write("Введите количество урона: ");
                            _character.TakeDamage(ReadNumber());
                            Console.WriteLine("Урон получен!");
                            break;

                        case "3":
                            Console.Write("Введите количество лечения: ");
                            _character.Heal(ReadNumber());
                            Console.WriteLine("Здоровье восстановлено!");
                            break;

                        case "4":
                            Console.Write("Введите количество опыта: ");
                            _character.AddExperience(ReadNumber());
                            Console.WriteLine("Опыт получен!");
                            break;

                        case "5":
                            Console.Write("Введите количество золота: ");
                            _character.AddGold(ReadNumber());
                            Console.WriteLine("Золото получено!");
                            break;

                        case "6":
                            Console.Write("Сколько золота потратить: ");
                            _character.SpendGold(ReadNumber());
                            Console.WriteLine("Золото потрачено!");
                            break;

                        case "7":
                            _character.LevelUp();
                            Console.WriteLine("Уровень повышен!");
                            break;

                        case "8":
                            Console.Write("Название предмета: ");
                            _character.AddItem(Console.ReadLine()!);
                            Console.WriteLine("Предмет добавлен!");
                            break;

                        case "9":
                            Console.Write("Название предмета: ");
                            _character.RemoveItem(Console.ReadLine()!);
                            Console.WriteLine("Предмет удалён!");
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
            Console.WriteLine("Ошибка запуска: " + ex.Message);
        }

        Console.WriteLine("Программа завершена.");
    }

    private static int ReadNumber()
    {
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int number))
            throw new ArgumentException("Введите целое число.");

        return number;
    }

    private static void LoadCharacter()
    {
        string path = Path.Combine(
            AppContext.BaseDirectory,
            "character.txt"
        );

        if (!File.Exists(path))
            throw new FileNotFoundException("Файл character.txt не найден.");

        string[] data = File.ReadAllText(path).Trim().Split('|');

        if (data.Length != 8)
            throw new FormatException("Неверный формат character.txt.");

        _character = new Character(
            data[0],
            data[1],
            int.Parse(data[2]),
            int.Parse(data[3]),
            int.Parse(data[4]),
            int.Parse(data[5]),
            int.Parse(data[6]),
            int.Parse(data[7])
        );

        Console.WriteLine("Персонаж успешно загружен!");
    }
}
