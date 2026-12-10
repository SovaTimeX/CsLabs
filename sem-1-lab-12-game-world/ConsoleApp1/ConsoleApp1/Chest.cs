
public class Chest : GameObject
{
    private bool _isOpened;

    public Chest(int x, int y) : base(x, y)
    {
        _isOpened = false;
    }

    public override char MapSymbol => _isOpened ? 'c' : 'C';

    public override string Interact(Player player)
    {
        if (_isOpened)
        {
            return "Этот сундук уже открыт.";
        }

        _isOpened = true;

        return "Игрок открыл сундук!";
    }
}
