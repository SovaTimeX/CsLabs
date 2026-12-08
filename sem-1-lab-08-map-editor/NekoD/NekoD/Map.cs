using System;
using System.Collections.Generic;

public class Map
{
    private Cell[,] _cells;
    private Player _player;

    private readonly Dictionary<string, Cell[,]> _snapshots
        = new Dictionary<string, Cell[,]>();

    public int Width { get; private set; }
    public int Height { get; private set; }

    public Map(int width, int height)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentException("Размеры карты должны быть больше нуля.");

        Width = width;
        Height = height;

        _cells = new Cell[height, width];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                _cells[y, x] = new Cell(CellType.Ground);
            }
        }

        _player = new Player(new Position(1, 1));
    }

    public void SetCell(Position position, CellType type)
    {
        if (!IsInside(position))
            throw new ArgumentOutOfRangeException(nameof(position));

        _cells[position.Y, position.X] = new Cell(type);
    }

    public void PlacePlayer(Position position)
    {
        if (!IsInside(position))
            throw new ArgumentOutOfRangeException(nameof(position));

        if (_cells[position.Y, position.X].Type == CellType.Wall)
            throw new InvalidOperationException("Нельзя поставить игрока на стену.");

        _player = new Player(position);
    }

    public void MovePlayer(Position newPosition)
    {
        PlacePlayer(newPosition);
    }

    public void Display()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (_player.Position.X == x &&
                    _player.Position.Y == y)
                {
                    Console.Write('P');
                }
                else
                {
                    Console.Write(_cells[y, x].GetSymbol());
                }
            }

            Console.WriteLine();
        }
    }

    public void CreateSnapshot(string name)
    {
        Cell[,] copy = new Cell[Height, Width];

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                copy[y, x] = _cells[y, x];
            }
        }

        _snapshots[name] = copy;
    }

    public void RestoreSnapshot(string name)
    {
        if (!_snapshots.ContainsKey(name))
            throw new ArgumentException("Снимок не найден.");

        Cell[,] snapshot = _snapshots[name];

        _cells = new Cell[Height, Width];

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                _cells[y, x] = snapshot[y, x];
            }
        }
    }

    public string[] GetSnapshotNames()
    {
        string[] names = new string[_snapshots.Count];
        _snapshots.Keys.CopyTo(names, 0);
        return names;
    }

    private bool IsInside(Position position)
    {
        return position.X >= 0 &&
               position.X < Width &&
               position.Y >= 0 &&
               position.Y < Height;
    }
}