using SectorSimulation.Entities;
using SectorSimulation.Patterns;
using SectorSimulation.Components;

namespace SectorSimulation;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== SECTOR SIMULATION ===\n");

        // FACTORY: create enemies without scattering construction decisions.
        Enemy scout = EnemyFactory.CreateEnemy("scout", "Scout-01");
        Enemy sentry = EnemyFactory.CreateEnemy("sentry", "Sentry-01");

        // STATE: the same enemy can behave differently as its state changes.
        scout.ChangeState(new PatrollingState());
        sentry.ChangeState(new ChasingState());
        Console.WriteLine("\n--- Enemy behaviour ---");
        scout.Update();
        sentry.Update();
        sentry.ChangeState(new AttackingState());
        sentry.Update();

        // OBSERVER: multiple independent systems subscribe to health changes.
        Player player = new Player("Explorer", 100);
        player.HealthChanged += message => Console.WriteLine("[HUD] " + message);
        player.HealthChanged += message => Console.WriteLine("[Mission Log] " + message);

        // COMMAND: actions are represented as objects.
        ICommand attack = new AttackCommand(player, sentry);
        ICommand dodge = new DodgeCommand(player);
        Console.WriteLine("\n--- Player actions ---");
        attack.Execute();
        dodge.Execute();

        Console.WriteLine("\n--- Health notifications ---");
        player.TakeDamage(25);
        player.TakeDamage(90);

        // COMPONENT: assemble an entity from independent capabilities.
        Console.WriteLine("\n--- Component-based entity ---");
        GameEntity drone = new GameEntity("Training Drone");
        drone.AddComponent(new HealthComponent(40));
        drone.AddComponent(new WeaponComponent("Pulse Blaster"));
        drone.Describe();

        // SINGLETON: illustrative only; discuss limitations.
        Console.WriteLine("\n--- Singleton ---");
        GameSession first = GameSession.Instance;
        GameSession second = GameSession.Instance;
        Console.WriteLine("Same GameSession instance: " + ReferenceEquals(first, second));
        Console.WriteLine("\nSimulation complete.");
    }
}
