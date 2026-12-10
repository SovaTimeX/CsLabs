
using System.Text;

public static class StringBuilderExtensions
{
    // Добавление записи об игровом событии
    public static void AppendGameEvent(
        this StringBuilder builder,
        int step,
        int x,
        int y,
        string message)
    {
        builder.AppendLine(
            $"Ход {step} | Координаты: ({x}, {y}) | {message}"
        );
    }
}
