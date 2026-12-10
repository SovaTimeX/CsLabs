
using System;
using GameReplay;

internal class Program
{
    private static void Main()
    {
        try
        {
            GameSession session = new GameSession(
                "world.txt",
                "interactions.txt"
            );

            ReplayScreen.Run(session);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка запуска игры:");
            Console.WriteLine(ex.Message);

            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}
