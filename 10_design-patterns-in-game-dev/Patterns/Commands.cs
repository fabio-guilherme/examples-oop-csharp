using SectorSimulation.Entities;
namespace SectorSimulation.Patterns;

public interface ICommand { void Execute(); }

public class AttackCommand : ICommand
{
    private Player player;
    private Enemy target;
    public AttackCommand(Player player, Enemy target) { this.player = player; this.target = target; }
    public void Execute() { player.Attack(target); }
}

public class DodgeCommand : ICommand
{
    private Player player;
    public DodgeCommand(Player player) { this.player = player; }
    public void Execute() { player.Dodge(); }
}
