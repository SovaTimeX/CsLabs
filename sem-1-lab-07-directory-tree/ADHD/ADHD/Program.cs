using System;
using System.IO;

internal class Program
{
    private static void Main()
    {
        string filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "tree.txt"
        );

        try
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Ошибка: файл tree.txt не найден.");
                return;
            }

            string[] lines = File.ReadAllLines(filePath);
            DirectoryNode tree = TreeBuilder.Build(lines);

            Console.WriteLine("Дерево каталогов:\n");
            Console.WriteLine(tree.Name);
            PrintTree(tree, "");
        }
        catch (FormatException ex)
        {
            Console.WriteLine("Ошибка формата дерева: " + ex.Message);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Ошибка входных данных: " + ex.Message);
        }
        catch (IOException ex)
        {
            Console.WriteLine("Ошибка чтения файла: " + ex.Message);
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Нет доступа к файлу tree.txt.");
        }

        Console.WriteLine("\nНажмите Enter для выхода.");
        Console.ReadLine();
    }

    private static void PrintTree(DirectoryNode node, string prefix)
    {
        for (int i = 0; i < node.Children.Count; i++)
        {
            DirectoryNode child = node.Children[i];
            bool isLast = i == node.Children.Count - 1;
            string connector = isLast ? "└─" : "├─";

            Console.WriteLine(prefix + connector + child.Name);

            string newPrefix = prefix + (isLast ? "  " : "│ ");
            PrintTree(child, newPrefix);
        }
    }
}