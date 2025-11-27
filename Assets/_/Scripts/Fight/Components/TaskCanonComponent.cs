using System.Linq;
using Fight;
using UnityEngine;

public class TaskCanonComponent : TaskComponent
{
    public Vector2 ShootDirection { get; private set; } = Vector2.zero;

    [field: SerializeField] public Vector2 MinRotation { get; private set; }
    [field: SerializeField] public Vector2 MaxRotation { get; private set; }
    private Vector2 _initialRotation;

    [SerializeField] private Transform _horizontalPivot;
    [SerializeField] private Transform _verticalPivot;
    [field: SerializeField] public Transform ShootingPoint { get; private set; }
    [field: SerializeField] public GameObject VFXFire { get; private set; }

    private ZoneComponent[] _enemyZones;

    public float ShootingSpeed => SystemGameManager.GameData.CanonBallInitSpeed;

    [SerializeField] private float _damage = 10f;
    public float FixedDamage => _damage;

    public override void Initialize(Task task, Second second, SystemGameManager gameManager, Fight.Boat boat)
    {
        base.Initialize(task, second, gameManager, boat);
        task.TaskCompleted += Fire;

        _initialRotation.y = _horizontalPivot.localEulerAngles.y;
        _initialRotation.x = _verticalPivot.localEulerAngles.x;
        float shootDirY = 2f * (_initialRotation.y - (_initialRotation.y + MinRotation.y)) / (MaxRotation.y - MinRotation.y) - 1f;
        float shootDirX = 2f * (_initialRotation.x - (_initialRotation.x + MinRotation.x)) / (MaxRotation.x - MinRotation.x) - 1f;
        ShootDirection = new Vector2(shootDirX, shootDirY);
        UpdateModelRotation();

        // Déterminer les zones ennemies : si on est le joueur, on tire sur l'ennemi, et vice versa
        if (boat == gameManager.GameState.BoatPlayer)
            _enemyZones = gameManager.GetManager<BoatsManager>().BoatComponentEnemy.ZoneComponents;
        else
            _enemyZones = gameManager.GetManager<BoatsManager>().BoatComponentPlayer.ZoneComponents;

        if (VFXFire) VFXFire.SetActive(false);
    }

    public void Fire()
    {
        Debug.Log("[TaskCanonComponent] Fire() appelé !");
        
        if (VFXFire) VFXFire.SetActive(false);

        var boatsManager = SystemGameManager.GetManager<BoatsManager>();
        // BoatOponent contient le bateau qui possède ce canon (celui qui tire), pas l'ennemi
        // Il faut déterminer l'ennemi en fonction du bateau qui tire
        Fight.Boat enemyBoat = null;
        
        if (SystemGameManager != null && SystemGameManager.GameState != null)
        {
            Fight.Boat myBoat = BoatOponent; // Le bateau qui possède ce canon
            
            // Si mon bateau est le joueur, l'ennemi est BoatEnnemy, sinon c'est BoatPlayer
            if (myBoat == SystemGameManager.GameState.BoatPlayer)
            {
                enemyBoat = SystemGameManager.GameState.BoatEnnemy;
            }
            else if (myBoat == SystemGameManager.GameState.BoatEnnemy)
            {
                enemyBoat = SystemGameManager.GameState.BoatPlayer;
            }
        }

        if (enemyBoat == null)
        {
            Debug.LogWarning("[TaskCanonComponent] Aucun bateau adverse trouv�, aucun d�g�t appliqu�.");
            return;
        }

        if (_enemyZones == null || _enemyZones.Length == 0)
        {
            Debug.LogWarning("[TaskCanonComponent] _enemyZones vide, d�g�ts tout de m�me appliqu�s.");
        }

        ZoneComponent shootingZone = null;

        if (_enemyZones != null && _enemyZones.Length > 0)
        {
            Vector3 boxHalfExtents = new Vector3(0.25f, 1.5f, 0.25f);
            Vector3 boxCenter = _horizontalPivot.position;
            Vector3 direction = _horizontalPivot.forward;
            float maxDistance = 200f;

            if (Physics.BoxCast(boxCenter, boxHalfExtents, direction, out var hit, _horizontalPivot.rotation, maxDistance))
            {
                shootingZone = _enemyZones.FirstOrDefault(e => e.ZoneCollider == hit.collider);
            }

            if (!shootingZone)
            {
                shootingZone = _enemyZones[Random.Range(0, _enemyZones.Length)];
            }
        }

        // Utiliser BoatStateManager pour appliquer les dégâts
        if (BoatStateManager.Instance != null)
        {
            // Déterminer le côté ennemi : si on tire depuis le joueur, on touche l'ennemi, et vice versa
            BoatSide enemySide = BoatSide.Enemy;
            
            // Vérifier quel bateau possède ce canon
            if (BoatOponent != null)
            {
                if (BoatOponent == SystemGameManager.GameState.BoatEnnemy)
                {
                    enemySide = BoatSide.Player; // Si on tire depuis l'ennemi, on touche le joueur
                }
                else if (BoatOponent == SystemGameManager.GameState.BoatPlayer)
                {
                    enemySide = BoatSide.Enemy; // Si on tire depuis le joueur, on touche l'ennemi
                }
                else
                {
                    Debug.LogWarning($"[TaskCanonComponent] BoatOponent ne correspond ni à BoatPlayer ni à BoatEnnemy ! BoatOponent: {BoatOponent}");
                }
            }
            else
            {
                Debug.LogWarning("[TaskCanonComponent] BoatOponent est null ! Impossible de déterminer le côté ennemi.");
                return;
            }
            
            int damageAmount = Mathf.RoundToInt(_damage);
            int hpBefore = BoatStateManager.Instance.GetBoat(enemySide).currentHP;
            
            Debug.Log($"[TaskCanonComponent] === TIR EFFECTUÉ === Dégâts: {damageAmount} sur {enemySide}. HP avant: {hpBefore}");
            BoatStateManager.Instance.Damage(enemySide, damageAmount);
            int hpAfter = BoatStateManager.Instance.GetBoat(enemySide).currentHP;
            Debug.Log($"[TaskCanonComponent] HP après: {hpAfter} (différence: {hpBefore - hpAfter})");
        }
        else
        {
            Debug.LogError("[TaskCanonComponent] BoatStateManager.Instance est null ! Les dégâts ne peuvent pas être appliqués. Vérifiez que BoatStateManager est présent dans la scène.");
        }

        // Créer des incidents (feu/fuite) via les spawners
        CreateIncidents();

        if (VFXFire) VFXFire.SetActive(true);
    }
    
    private void CreateIncidents()
    {
        // Déterminer le côté touché
        BoatSide targetSide = BoatSide.Enemy;
        if (BoatOponent != null)
        {
            if (BoatOponent == SystemGameManager.GameState.BoatEnnemy)
            {
                targetSide = BoatSide.Player; // Si on tire depuis l'ennemi, on touche le joueur
            }
            else if (BoatOponent == SystemGameManager.GameState.BoatPlayer)
            {
                targetSide = BoatSide.Enemy; // Si on tire depuis le joueur, on touche l'ennemi
            }
        }
        
        // Probabilité de créer un incident (70%)
        float incidentChance = 0.7f;
        float roll = Random.Range(0f, 1f);
        Debug.Log($"[TaskCanonComponent] Roll pour probabilité d'incident: {roll} (seuil: {incidentChance})");
        
        if (roll > incidentChance)
        {
            Debug.Log($"[TaskCanonComponent] Pas d'incident cette fois (probabilité: {incidentChance}, roll: {roll})");
            return;
        }
        
        // Choisir aléatoirement entre feu et fuite
        bool createFire = Random.Range(0f, 1f) < 0.5f;
        Debug.Log($"[TaskCanonComponent] Type d'incident choisi: {(createFire ? "Feu" : "Fuite")}");
        
        // Trouver une position sur le bateau ennemi (utiliser le point de tir ou une position aléatoire)
        Vector3 incidentPosition = _horizontalPivot != null ? _horizontalPivot.position : transform.position;
        
        if (createFire)
        {
            // Trouver le FireSpawner correspondant au côté touché
            FireSpawner[] spawners = FindObjectsOfType<FireSpawner>();
            Debug.Log($"[TaskCanonComponent] FireSpawners trouvés: {spawners.Length}");
            
            FireSpawner targetSpawner = System.Array.Find(spawners, s => s != null && s.Side == targetSide);
            
            if (targetSpawner != null)
            {
                Debug.Log($"[TaskCanonComponent] Création d'un feu sur {targetSide} à la position {incidentPosition}");
                targetSpawner.SpawnFireAtPosition(incidentPosition);
            }
            else
            {
                Debug.LogWarning($"[TaskCanonComponent] Aucun FireSpawner trouvé pour le côté {targetSide}. Spawners disponibles: {spawners.Length}");
            }
        }
        else
        {
            // Trouver le LeakSpawner correspondant au côté touché
            LeakSpawner[] spawners = FindObjectsOfType<LeakSpawner>();
            Debug.Log($"[TaskCanonComponent] LeakSpawners trouvés: {spawners.Length}");
            
            LeakSpawner targetSpawner = System.Array.Find(spawners, s => s != null && s.Side == targetSide);
            
            if (targetSpawner != null)
            {
                Debug.Log($"[TaskCanonComponent] Création d'une fuite sur {targetSide} à la position {incidentPosition}");
                targetSpawner.SpawnLeakAtPosition(incidentPosition);
            }
            else
            {
                Debug.LogWarning($"[TaskCanonComponent] Aucun LeakSpawner trouvé pour le côté {targetSide}. Spawners disponibles: {spawners.Length}");
            }
        }
    }

    public void OnShootDirectionHorizontalChanged(float value)
    {
        ShootDirection = new Vector2(ShootDirection.x, value);
        UpdateModelRotation();
    }

    public void OnShootDirectionVerticalChanged(float value)
    {
        ShootDirection = new Vector2(value, ShootDirection.y);
        UpdateModelRotation();
    }

    private void UpdateModelRotation()
    {
        float targetY = Mathf.LerpUnclamped(_initialRotation.y + MinRotation.y, _initialRotation.y + MaxRotation.y, (ShootDirection.y + 1f) / 2f);
        float targetX = Mathf.LerpUnclamped(_initialRotation.x + MinRotation.x, _initialRotation.x + MaxRotation.x, (ShootDirection.x + 1f) / 2f);

        _horizontalPivot.localEulerAngles = Vector3.up * targetY;
        _verticalPivot.localEulerAngles = Vector3.right * targetX;
    }
}