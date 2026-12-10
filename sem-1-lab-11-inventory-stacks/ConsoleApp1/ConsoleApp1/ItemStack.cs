
using System;

public class ItemStack
{
    // Название предмета
    public string ItemName { get; }

    // Количество предметов
    public int Count { get; }

    // Конструктор
    public ItemStack(string itemName, int count)
    {
        if (string.IsNullOrWhiteSpace(itemName))
            throw new ArgumentException("Название предмета не может быть пустым.");

        if (count <= 0)
            throw new ArgumentException("Количество предметов должно быть больше нуля.");

        ItemName = itemName;
        Count = count;
    }

    // Перегрузка оператора +
    // Объединение двух стопок
    public static ItemStack operator +(ItemStack first, ItemStack second)
    {
        if (first == null || second == null)
            throw new ArgumentNullException("Стопка не может быть null.");

        if (!string.Equals(first.ItemName, second.ItemName,
            StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Нельзя объединить стопки разных предметов.");
        }

        return new ItemStack(
            first.ItemName,
            checked(first.Count + second.Count)
        );
    }

    // Перегрузка оператора ==
    public static bool operator ==(ItemStack first, ItemStack second)
    {
        if (ReferenceEquals(first, second))
            return true;

        if (first is null || second is null)
            return false;

        return string.Equals(first.ItemName, second.ItemName,
                   StringComparison.OrdinalIgnoreCase)
               && first.Count == second.Count;
    }

    // Перегрузка оператора !=
    public static bool operator !=(ItemStack first, ItemStack second)
    {
        return !(first == second);
    }

    // Перегрузка оператора >
    public static bool operator >(ItemStack first, ItemStack second)
    {
        CheckSameItem(first, second);
        return first.Count > second.Count;
    }

    // Перегрузка оператора <
    public static bool operator <(ItemStack first, ItemStack second)
    {
        CheckSameItem(first, second);
        return first.Count < second.Count;
    }

    // Проверка одинакового типа предметов
    private static void CheckSameItem(ItemStack first, ItemStack second)
    {
        if (first is null || second is null)
            throw new ArgumentNullException("Стопка не может быть null.");

        if (!string.Equals(first.ItemName, second.ItemName,
            StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Нельзя сравнивать количество разных предметов.");
        }
    }

    // Разделение стопки
    public ItemStack[] Split(int firstPartCount)
    {
        if (firstPartCount <= 0 || firstPartCount >= Count)
        {
            throw new ArgumentException(
                "Количество первой части должно быть больше нуля " +
                "и меньше исходной стопки.");
        }

        return new ItemStack[]
        {
            new ItemStack(ItemName, firstPartCount),
            new ItemStack(ItemName, Count - firstPartCount)
        };
    }

    // Переопределение Equals
    public override bool Equals(object? obj)
    {
        return obj is ItemStack other && this == other;
    }

    // Переопределение GetHashCode
    public override int GetHashCode()
    {
        return HashCode.Combine(
            ItemName.ToUpperInvariant(),
            Count
        );
    }

    // Вывод информации
    public override string ToString()
    {
        return $"{ItemName}: {Count} шт.";
    }
}
