
using System;
using System.IO;

internal class Program
{
    private static Inventory _inventory = new Inventory();

    private static void Main()
    {
        // Загружаем начальные стопки
        try
        {
            string path = Path.Combine(
                AppContext.BaseDirectory,
                "stacks.txt"
            );

            _inventory.LoadFromFile(path);

            Console.WriteLine("Инвентарь успешно загружен!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка загрузки: " + ex.Message);
            return;
        }

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== INVENTORY SYSTEM =====");
            Console.WriteLine("1 - Показать инвентарь");
            Console.WriteLine("2 - Создать новую стопку");
            Console.WriteLine("3 - Объединить стопки");
            Console.WriteLine("4 - Разделить стопку");
            Console.WriteLine("5 - Сравнить стопки");
            Console.WriteLine("6 - Показать информацию о стопке");
            Console.WriteLine("0 - Выход");

            Console.Write("\nВыберите действие: ");

            string command = Console.ReadLine() ?? "";

            try
            {
                switch (command)
                {
                    case "1":
                        _inventory.ShowAllStacks();
                        break;

                    case "2":
                        AddStack();
                        break;

                    case "3":
                        CombineStacks();
                        break;

                    case "4":
                        SplitStack();
                        break;

                    case "5":
                        CompareStacks();
                        break;

                    case "6":
                        ShowStackInfo();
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

        Console.WriteLine("Программа завершена.");
    }

    // Создание новой стопки
    private static void AddStack()
    {
        Console.Write("Введите название предмета: ");
        string itemName = Console.ReadLine() ?? "";

        Console.Write("Введите количество: ");
        int count = ReadNumber();

        _inventory.AddStack(itemName, count);

        Console.WriteLine("Стопка успешно создана!");
    }

    // Объединение стопок
    private static void CombineStacks()
    {
        _inventory.ShowAllStacks();

        Console.Write("Номер первой стопки: ");
        int first = ReadNumber() - 1;

        Console.Write("Номер второй стопки: ");
        int second = ReadNumber() - 1;

        _inventory.CombineStacks(first, second);

        Console.WriteLine("Стопки успешно объединены!");
    }

    // Разделение стопки
    private static void SplitStack()
    {
        _inventory.ShowAllStacks();

        Console.Write("Номер стопки: ");
        int index = ReadNumber() - 1;

        Console.Write("Количество предметов в первой части: ");
        int count = ReadNumber();

        _inventory.SplitStack(index, count);

        Console.WriteLine("Стопка успешно разделена!");
    }

    // Сравнение стопок
    private static void CompareStacks()
    {
        _inventory.ShowAllStacks();

        Console.Write("Номер первой стопки: ");
        int first = ReadNumber() - 1;

        Console.Write("Номер второй стопки: ");
        int second = ReadNumber() - 1;

        _inventory.CompareStacks(first, second);
    }

    // Информация об одной стопке
    private static void ShowStackInfo()
    {
        _inventory.ShowAllStacks();

        Console.Write("Введите номер стопки: ");
        int index = ReadNumber() - 1;

        ItemStack stack = _inventory.GetStack(index);

        Console.WriteLine("\n===== ИНФОРМАЦИЯ О СТОПКЕ =====");
        Console.WriteLine($"Предмет: {stack.ItemName}");
        Console.WriteLine($"Количество: {stack.Count}");
    }

    // Безопасное чтение целого числа
    private static int ReadNumber()
    {
        string input = Console.ReadLine() ?? "";

        if (!int.TryParse(input, out int number))
            throw new ArgumentException("Введите целое число.");

        return number;
    }
}
