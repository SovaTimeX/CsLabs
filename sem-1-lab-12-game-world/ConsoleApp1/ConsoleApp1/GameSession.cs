
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameReplay;

public class GameSession : IReplaySession
{
    private readonly World _world;
    private readonly List<ReplayCell> _targets;
    private readonly StringBuilder _log;

    private int _completedSteps;
    private ReplayCell? _lastTarget;

    public GameSession(string worldPath, string interactionsPath)
    {
        _world = World.Load(worldPath);
        _targets = LoadInteractions(interactionsPath);
        _log = new StringBuilder();

        _completedSteps = 0;
        _lastTarget = null;
    }

    private static List<ReplayCell> LoadInteractions(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                "Файл interactions.txt не найден.", path);
        }

        string[] lines = File.ReadAllLines(path);
        List<ReplayCell> targets = new List<ReplayCell>();

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] data = line.Split('|');

            if (data.Length != 2 ||
                !int.TryParse(data[0].Trim(), out int x) ||
                !int.TryParse(data[1].Trim(), out int y))
            {
                throw new FormatException(
                    $"Неверный формат координат: {line}");
            }

            targets.Add(new ReplayCell(x, y));
        }

        return targets;
    }

    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(
            _world.GetMapRows(),
            _world.Player.Health,
            _completedSteps,
            _targets.Count,
            _lastTarget,
            _log.ToString()
        );
    }

    public void Step()
    {
        if (_completedSteps >= _targets.Count)
            return;

        ReplayCell target = _targets[_completedSteps];

        int x = target.X;
        int y = target.Y;

        _lastTarget = target;

        int oldHealth = _world.Player.Health;

        GameObject? gameObject = _world.GetObjectAt(x, y);

        string message;

        if (gameObject == null)
        {
            message = "Объект для взаимодействия отсутствует.";
        }
        else
        {
            message = gameObject.Interact(_world.Player);

            if (_world.Player.Health != oldHealth)
            {
                message +=
                    $" Новое здоровье: {_world.Player.Health}.";
            }
        }

        _completedSteps++;

        _log.AppendGameEvent(
            _completedSteps,
            x,
            y,
            message
        );

        if (_completedSteps == _targets.Count)
        {
            _log.AppendLine(
                $"Сценарий завершён. Итоговое здоровье: " +
                $"{_world.Player.Health}."
            );

            SaveLog();
        }
    }

    private void SaveLog()
    {
        string path = Path.Combine(
            AppContext.BaseDirectory,
            "game.log"
        );

        File.WriteAllText(path, _log.ToString());
    }
}
