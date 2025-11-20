using UnityEngine;

public class BoatsManager : SystemManager
{
    public BoatComponent[] BoatComponents => new[] { BoatComponentPlayer, BoatComponentEnemy };
    [field: SerializeField] public BoatComponent BoatComponentPlayer { get; private set; }
    [field: SerializeField] public BoatComponent BoatComponentEnemy { get; private set; }

    public override void Initialize(SystemGameManager gameManager)
    {
        base.Initialize(gameManager);

        // Auto-assign BoatComponentEnemy if not set
        if (BoatComponentEnemy == null)
        {
            BoatComponentEnemy = FindBoatComponentEnemy();
            if (BoatComponentEnemy == null)
            {
                Debug.LogError("[BoatsManager] BoatComponentEnemy is not assigned and could not be found automatically! Please assign it in the inspector.");
            }
            else
            {
                Debug.Log($"[BoatsManager] BoatComponentEnemy auto-assigned: {BoatComponentEnemy.name}");
            }
        }

        Fight.Boat playerBoat = gameManager.GameState.BoatPlayer;
        Fight.Boat enemyBoat = gameManager.GameState.BoatEnnemy;

        for (int i = 0; i < playerBoat.Zones.Length; i++)
        {
            BoatComponentPlayer.ZoneComponents[i].Initialize(playerBoat.Zones[i], playerBoat.Seconds[0], gameManager, GameManager.GameState.BoatEnnemy);
        }

        for (int i = 0; i < enemyBoat.Zones.Length; i++)
        {
            BoatComponentEnemy.ZoneComponents[i].Initialize(enemyBoat.Zones[i], enemyBoat.Seconds[0], gameManager, GameManager.GameState.BoatPlayer);
        }

        foreach (var boatComponent in BoatComponents)
        {
            boatComponent.Initialize();
            if (boatComponent.AiBoatComponent)
            {
                boatComponent.AiBoatComponent.Initialize(GameManager.GetManager<TimeManager>(), boatComponent);
            }
        }

        GameManager.GetManager<TimeManager>().TimeUpdated += OnTimeUpdated;
    }

    void OnDisable()
    {
        GameManager.GetManager<TimeManager>().TimeUpdated -= OnTimeUpdated;
    }

    private void OnTimeUpdated(float deltaTime)
    {
        foreach (var boat in new[] { GameManager.GameState.BoatPlayer, GameManager.GameState.BoatEnnemy })
        {
            foreach (var zone in boat.Zones)
            {
                foreach (var task in zone.Tasks)
                {
                    if (task.Started && !task.TaskPerformed())
                    {
                        task.ProgressTask(deltaTime);
                    }
                }

                foreach (var incident in zone.Incidents)
                {
                    if (incident.Enable)
                    {
                        incident.ProgressIncident(deltaTime, boat);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Trouve automatiquement le BoatComponent du bateau ennemi dans la scène.
    /// </summary>
    private BoatComponent FindBoatComponentEnemy()
    {
        // Chercher tous les BoatComponent dans la scène
        BoatComponent[] allBoatComponents = FindObjectsOfType<BoatComponent>();
        
        // Si BoatComponentPlayer est assigné, exclure celui-ci
        foreach (var boatComponent in allBoatComponents)
        {
            if (boatComponent != BoatComponentPlayer)
            {
                // Vérifier si c'est probablement le bateau ennemi (nom contient "Enemy" ou "Ennemy")
                if (boatComponent.name.Contains("Enemy") || boatComponent.name.Contains("Ennemy") || 
                    boatComponent.transform.parent != null && 
                    (boatComponent.transform.parent.name.Contains("Enemy") || boatComponent.transform.parent.name.Contains("Ennemy")))
                {
                    return boatComponent;
                }
            }
        }
        
        // Si aucun n'a été trouvé avec le nom, retourner le premier qui n'est pas le joueur
        foreach (var boatComponent in allBoatComponents)
        {
            if (boatComponent != BoatComponentPlayer)
            {
                return boatComponent;
            }
        }
        
        return null;
    }
}