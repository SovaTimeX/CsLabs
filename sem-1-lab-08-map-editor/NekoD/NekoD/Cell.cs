public enum CellType
{
    Ground,
    Wall,
    Water,
    Lava
}

public struct Cell
{
    public CellType Type { get; set; }

    public Cell(CellType type)
    {
        Type = type;
    }

    public char GetSymbol()
    {
        switch (Type)
        {
            case CellType.Ground:
                return '.';

            case CellType.Wall:
                return '#';

            case CellType.Water:
                return '~';

            case CellType.Lava:
                return '^';

            default:
                return '?';
        }
    }
}