using System;

public static class TreeBuilder
{
    private static int _lineIndex;
    private static int _depth;
    private static string[] _lines = Array.Empty<string>();

    public static DirectoryNode Build(string[] lines)
    {
        if (lines == null || lines.Length == 0)
            throw new ArgumentException("Файл дерева пуст.");

        _lines = lines;
        _lineIndex = 0;
        _depth = 0;

        while (_lineIndex < _lines.Length &&
               string.IsNullOrWhiteSpace(_lines[_lineIndex]))
            _lineIndex++;

        if (_lineIndex >= _lines.Length)
            throw new ArgumentException("Не найден корневой каталог.");

        string rootName = _lines[_lineIndex].Trim();

        if (rootName.StartsWith("BEGIN ") || rootName == "END")
            throw new FormatException("Некорректное имя корневого каталога.");

        DirectoryNode root = new DirectoryNode(rootName);
        _lineIndex++;

        ParseChildren(root, false);
        return root;
    }

    private static void ParseChildren(DirectoryNode parent, bool expectEnd)
    {
        while (_lineIndex < _lines.Length)
        {
            string line = _lines[_lineIndex].Trim();

            if (string.IsNullOrWhiteSpace(line))
            {
                _lineIndex++;
                continue;
            }

            if (line == "END")
            {
                if (!expectEnd)
                    throw new FormatException("Обнаружен лишний END.");

                _lineIndex++;
                return;
            }

            if (line.StartsWith("BEGIN "))
            {
                string name = line.Substring(6).Trim();

                if (string.IsNullOrWhiteSpace(name))
                    throw new FormatException("Не указано имя каталога.");

                DirectoryNode child = new DirectoryNode(name);
                parent.Children.Add(child);

                _lineIndex++;
                _depth++;

                ParseChildren(child, true);

                _depth--;
                continue;
            }

            throw new FormatException(
                $"Некорректная строка {_lineIndex + 1}: {line}"
            );
        }

        if (expectEnd)
            throw new FormatException(
                "Не найден END для вложенного каталога."
            );
    }
}