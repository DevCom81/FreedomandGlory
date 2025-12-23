public static class GameState
{
    public static Town CurrentTown { get; private set; } = Town.Palos;

    public static void SetCurrentTown(Town town)
    {
        CurrentTown = town;
    }
}