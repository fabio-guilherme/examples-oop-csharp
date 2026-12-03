namespace SectorSimulation.Entities;
using SectorSimulation.Patterns;

public class Enemy
{
    public string Name { get; }
    public string Type { get; }
    private IEnemyState currentState;

    public Enemy(string name, string type)
    {
        Name = name;
        Type = type;
        currentState = new PatrollingState();
    }

    public void ChangeState(IEnemyState newState)
    {
        currentState = newState;
        Console.WriteLine(Name + " changes state to " + currentState.Name + ".");
    }

    public void Update() { currentState.Execute(this); }
    public void Move(string action) { Console.WriteLine(Name + " (" + Type + "): " + action); }
}
