namespace SectorSimulation.Components;

public interface IGameComponent { string Describe(); }

public class GameEntity
{
    private List<IGameComponent> components = new List<IGameComponent>();
    public string Name { get; }
    public GameEntity(string name) { Name = name; }
    public void AddComponent(IGameComponent component) { components.Add(component); }

    public void Describe()
    {
        Console.WriteLine(Name + " consists of:");
        foreach (IGameComponent component in components)
            Console.WriteLine("- " + component.Describe());
    }
}

public class HealthComponent : IGameComponent
{
    private int health;
    public HealthComponent(int health) { this.health = health; }
    public string Describe() { return "Health (" + health + ")"; }
}

public class WeaponComponent : IGameComponent
{
    private string weaponName;
    public WeaponComponent(string weaponName) { this.weaponName = weaponName; }
    public string Describe() { return "Weapon (" + weaponName + ")"; }
}
