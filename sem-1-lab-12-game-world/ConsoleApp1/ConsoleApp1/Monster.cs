
public class Monster : GameObject
{
    private const int Damage = 10;

    public Monster(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol => 'M';

    public override string Interact(Player player)
    {
        player.TakeDamage(Damage);

        return $"Монстр атаковал игрока и нанёс {Damage} урона.";
    }
}
