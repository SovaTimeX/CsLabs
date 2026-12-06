using System;

internal class Program
{
    // Размер истории измерений
    const int HistorySize = 20;

    // Массивы для хранения истории
    static double[] cpuHistory = new double[HistorySize];
    static double[] ramHistory = new double[HistorySize];
    static double[] temperatureHistory = new double[HistorySize];

    // Количество полученных измерений
    static int measurementCount = 0;

    // Защита массивов от одновременного изменения
    static readonly object locker = new object();

    static void Main()
    {
        ServerMonitor monitor = new ServerMonitor();

        // Подключаем метод обработки новых данных
        monitor.DataReceived += OnDataReceived;

        Console.WriteLine("Мониторинг сервера запущен.");
        Console.WriteLine("Для остановки нажмите Q.");

        monitor.Start();

        // Ожидаем нажатия клавиши
        while (Console.ReadKey(true).Key != ConsoleKey.Q)
        {
        }

        monitor.Stop();

        Console.CursorVisible = true;
        Console.Clear();

        Console.WriteLine("Мониторинг остановлен.");
    }

    // Обработка новых измерений
    static void OnDataReceived(
        double cpu,
        double ram,
        double temperature)
    {
        lock (locker)
        {
            // Если массив заполнен, сдвигаем значения влево
            if (measurementCount == HistorySize)
            {
                Array.Copy(cpuHistory, 1, cpuHistory, 0, HistorySize - 1);
                Array.Copy(ramHistory, 1, ramHistory, 0, HistorySize - 1);
                Array.Copy(
                    temperatureHistory,
                    1,
                    temperatureHistory,
                    0,
                    HistorySize - 1
                );
            }
            else
            {
                measurementCount++;
            }

            // Записываем новые значения в конец массивов
            int lastIndex = Math.Min(measurementCount - 1, HistorySize - 1);

            cpuHistory[lastIndex] = cpu;
            ramHistory[lastIndex] = ram;
            temperatureHistory[lastIndex] = temperature;

            // Обновляем графики
            DrawMonitor();
        }
    }

    // Отображение всех графиков
    static void DrawMonitor()
    {
        Console.Clear();

        Console.WriteLine("======================================");
        Console.WriteLine("        МОНИТОРИНГ СЕРВЕРА");
        Console.WriteLine("======================================");

        Console.WriteLine(
            "\nCPU: " +
            Math.Round(cpuHistory[measurementCount - 1]) + "%"
        );

        Console.WriteLine(BuildGraph(cpuHistory, 0, 100));

        Console.WriteLine(
            "\nRAM: " +
            Math.Round(ramHistory[measurementCount - 1]) + "%"
        );

        Console.WriteLine(BuildGraph(ramHistory, 0, 100));

        Console.WriteLine(
            "\nТемпература: " +
            Math.Round(temperatureHistory[measurementCount - 1]) + " °C"
        );

        Console.WriteLine(BuildGraph(temperatureHistory, 30, 95));

        Console.WriteLine("\n======================================");
        Console.WriteLine(
            "Измерений в истории: " + measurementCount + "/20"
        );
        Console.WriteLine("Нажмите Q для выхода.");
    }

    // Построение графика шириной 20 символов
    static string BuildGraph(
        double[] history,
        double minValue,
        double maxValue)
    {
        char[] symbols =
        {
            '▁', '▂', '▃', '▄',
            '▅', '▆', '▇', '█'
        };

        char[] graph = new char[HistorySize];

        // Заполняем пустые позиции пробелами
        for (int i = 0; i < HistorySize; i++)
        {
            graph[i] = ' ';
        }

        // Преобразуем значения в символы графика
        int startIndex = HistorySize - measurementCount;

        for (int i = 0; i < measurementCount; i++)
        {
            double value = Math.Round(history[i]);

            int level = (int)Math.Round(
                (value - minValue) / (maxValue - minValue) * 7
            );

            level = Math.Clamp(level, 0, 7);

            graph[startIndex + i] = symbols[level];
        }

        return new string(graph);
    }
}