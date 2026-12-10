
public class Player
{
    private const int MaxHealth = 30;

    public int Health { get; private set; }

    public Player()
    {
        Health = MaxHealth;
    }

    // Получение урона
    public void TakeDamage(int damage)
    {
        if (damage < 0)
            throw new System.ArgumentException(
                "Урон не может быть отрицательным.");

        Health -= damage;

        if (Health < 0)
            Health = 0;
    }

    // Восстановление здоровья
    public int Heal(int amount)
    {
        if (amount < 0)
            throw new System.ArgumentException(
                "Лечение не может быть отрицательным.");

        int oldHealth = Health;

        Health += amount;

        if (Health > MaxHealth)
            Health = MaxHealth;

        return Health - oldHealth;
    }
}
