# Sector Simulation
A small text-based C# demonstration project for the OOP class.

## Requirements
- .NET 10 SDK
- VS Code (or another C# editor)

## Run
Open this folder in VS Code and run:
```bash
dotnet run
```

## Concepts demonstrated
- **Simple Factory:** `EnemyFactory` centralises enemy creation.
- **State:** `IEnemyState` and concrete states define state-dependent behaviour.
- **Observer:** `Player.HealthChanged` notifies multiple subscribers when health changes.
- **Command:** `ICommand`, `AttackCommand` and `DodgeCommand` encapsulate actions.
- **Component:** `GameEntity` is assembled from independent `IGameComponent` objects. This is a simplified game-programming example, not Unity ECS.
- **Singleton:** `GameSession.Instance` illustrates a single shared instance. The implementation is intentionally minimal and not thread-safe.

## Teaching sequence
1. Run the complete project.
2. Inspect `EnemyFactory.cs`: discuss centralised construction.
3. Inspect `EnemyStates.cs` and `Enemy.cs`: change state and observe behaviour.
4. Inspect `Player.cs`: subscribe two systems to `HealthChanged`.
5. Inspect `Commands.cs`: execute actions through `ICommand`.
6. Inspect `GameEntity.cs`: discuss independent components.
7. Inspect `GameSession.cs`: discuss the risks of global access.
