using SectorSimulation.Entities;
namespace SectorSimulation.Patterns;

public interface IEnemyState
{
    string Name { get; }
    void Execute(Enemy enemy);
}

public class PatrollingState : IEnemyState
{
    public string Name => "Patrolling";
    public void Execute(Enemy enemy) { enemy.Move("patrols the area."); }
}
public class ChasingState : IEnemyState
{
    public string Name => "Chasing";
    public void Execute(Enemy enemy) { enemy.Move("moves towards the player."); }
}
public class AttackingState : IEnemyState
{
    public string Name => "Attacking";
    public void Execute(Enemy enemy) { enemy.Move("launches an attack!"); }
}
