public class SystemManager : BaseManager<SystemGameManager>
{
    public SystemGameManager GameManager { get; private set; }
    public GameData GameData => GameManager.GameData;
    public GameState GameState => GameManager.GameState;

    public override void Initialize(SystemGameManager gameManager)
    {
        GameManager = gameManager;
    }

    public T GetManager<T>() where T : SystemManager
    {
        return GameManager.GetManager<T>();
    }
}