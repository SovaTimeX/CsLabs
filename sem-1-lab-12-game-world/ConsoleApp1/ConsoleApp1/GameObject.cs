
public abstract class GameObject
{
    // Координаты объекта на карте
    public int X { get; }
    public int Y { get; }

    // Конструктор базового класса
    protected GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }

    // Символ объекта на карте
    public abstract char MapSymbol { get; }

    // Взаимодействие с игроком
    public abstract string Interact(Player player);
}
