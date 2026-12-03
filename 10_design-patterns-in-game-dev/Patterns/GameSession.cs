namespace SectorSimulation.Patterns;

// Minimal teaching example; not thread-safe and not a universal recommendation.
public class GameSession
{
    private static GameSession? instance;
    private GameSession() { }

    public static GameSession Instance
    {
        get
        {
            if (instance == null) 
            {
                instance = new GameSession();
            }
            return instance;
        }
    }
}
