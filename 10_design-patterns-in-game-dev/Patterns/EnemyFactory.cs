using SectorSimulation.Entities;
namespace SectorSimulation.Patterns;

public static class EnemyFactory
{
    public static Enemy CreateEnemy(string type, string name)
    {
        if (type == "scout") return new Enemy(name, "Scout");
        if (type == "sentry") return new Enemy(name, "Sentry");
        throw new ArgumentException("Unknown enemy type: " + type);
    }
}
