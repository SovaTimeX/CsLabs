
using System;
using System.Collections.Generic;
using System.IO;

public class Inventory
{
    private readonly List<ItemStack> _stacks = new List<ItemStack>();

    // Количество стопок в инвентаре
    public int StackCount => _stacks.Count;

    // Получение стопки по индексу
    public ItemStack GetStack(int index)
    {
        if (index < 0 || index >= _stacks.Count)
            throw new ArgumentOutOfRangeException(
                nameof(index), "Стопки с таким номером нет.");

        return _stacks[index];
    }

    // Загрузка стопок из файла
    public void LoadFromFile(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException(
                "Файл stacks.txt не найден.", path);

        string[] lines = File.ReadAllLines(path);

        List<ItemStack> loadedStacks = new List<ItemStack>();

        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            string[] data = lines[i].Split('|');

            if (data.Length != 2)
                throw new FormatException(
                    $"Ошибка в строке {i + 1}: ожидался формат item|count.");

            string itemName = data[0].Trim();

            if (!int.TryParse(data[1].Trim(), out int count))
                throw new FormatException(
                    $"Ошибка количества предметов в строке {i + 1}.");

            loadedStacks.Add(new ItemStack(itemName, count));
        }

        _stacks.Clear();
        _stacks.AddRange(loadedStacks);
    }

    // Добавление новой стопки
    public void AddStack(string itemName, int count)
    {
        ItemStack stack = new ItemStack(itemName, count);
        _stacks.Add(stack);
    }

    // Объединение двух стопок
    public void CombineStacks(int firstIndex, int secondIndex)
    {
        if (firstIndex == secondIndex)
            throw new InvalidOperationException(
                "Нельзя объединить стопку саму с собой.");

        ItemStack first = GetStack(firstIndex);
        ItemStack second = GetStack(secondIndex);

        ItemStack combined = first + second;

        _stacks[firstIndex] = combined;
        _stacks.RemoveAt(secondIndex);
    }

    // Разделение стопки на две части
    public void SplitStack(int index, int firstPartCount)
    {
        ItemStack stack = GetStack(index);

        ItemStack[] parts = stack.Split(firstPartCount);

        _stacks[index] = parts[0];
        _stacks.Insert(index + 1, parts[1]);
    }

    // Вывод всех стопок
    public void ShowAllStacks()
    {
        if (_stacks.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        Console.WriteLine("\n===== ИНВЕНТАРЬ =====");

        for (int i = 0; i < _stacks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_stacks[i]}");
        }
    }

    // Сравнение двух стопок
    public void CompareStacks(int firstIndex, int secondIndex)
    {
        ItemStack first = GetStack(firstIndex);
        ItemStack second = GetStack(secondIndex);

        if (first == second)
        {
            Console.WriteLine("Стопки полностью одинаковые.");
        }
        else if (first > second)
        {
            Console.WriteLine("В первой стопке больше предметов.");
        }
        else if (first < second)
        {
            Console.WriteLine("Во второй стопке больше предметов.");
        }
        else
        {
            Console.WriteLine(
                "Предметы одинаковые, но количество различается.");
        }
    }
}
