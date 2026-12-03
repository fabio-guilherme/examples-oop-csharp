namespace SectorSimulation.Entities;

public class Player
{
    public string Name { get; }
    public int Health { get; private set; }
    public event Action<string>? HealthChanged;

    public Player(string name, int initialHealth)
    {
        Name = name;
        Health = initialHealth;
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || Health == 0) return;
        Health -= amount;
        if (Health < 0) Health = 0;
        HealthChanged?.Invoke(Name + " health is now " + Health + ".");
    }

    public void Dodge() { Console.WriteLine(Name + " performs a dodge."); }
    public void Attack(Enemy target) { Console.WriteLine(Name + " attacks " + target.Name + "."); }
}
