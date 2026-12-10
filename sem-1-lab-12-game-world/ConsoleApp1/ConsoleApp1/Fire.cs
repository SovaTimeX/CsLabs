
public class Fire : GameObject
{
    private const int HealAmount = 5;

    public Fire(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol => 'F';

    public override string Interact(Player player)
    {
        int restored = player.Heal(HealAmount);

        if (restored == 0)
        {
            return "Костёр не восстановил здоровье: " +
                   "здоровье игрока уже максимальное.";
        }

        return $"Костёр восстановил {restored} здоровья.";
    }
}
