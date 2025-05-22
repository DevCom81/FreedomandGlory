public class SystemManager : BaseManager<SystemGameManager>
{
    public SystemGameManager GameManager { get; private set; }

    public override void Initialize(SystemGameManager gameManager)
    {
        GameManager = gameManager;
    }
}