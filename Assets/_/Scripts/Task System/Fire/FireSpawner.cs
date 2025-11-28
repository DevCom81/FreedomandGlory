using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FireSpawner : MonoBehaviour
{
    // Instance facultative pour compatibilit� (ne bloque plus les duplicatas)
    public static FireSpawner Instance;

    [Header("Camp")]
    [SerializeField] private BoatSide side = BoatSide.Player;
    public BoatSide Side => side;

    [System.Serializable]
    public class ZoneGroup
    {
        [Tooltip("Zone principale o� un feu peut appara�tre initialement.")]
        public BoxCollider mainZone;
        [Tooltip("Zones annexes reli�es � cette zone. Utilis�es lors de la propagation (tier 5).")]
        public List<BoxCollider> annexZones = new List<BoxCollider>();
    }

    [Header("Groupes de zones")]
    [SerializeField] private List<ZoneGroup> groups = new List<ZoneGroup>();

    [Header("Prefabs / Param�tres")]
    [SerializeField] private GameObject firePrefab;
    [SerializeField] private int maxActiveFires = 12;

    [Header("Propagation (fallback)")]
    [Tooltip("Distance max autour du feu source pour propagation locale si aucune zone annexe n'est disponible.")]
    [SerializeField] private float localSpreadRadius = 2.5f;

    [Header("Anti-chevauchement")]
    [Tooltip("Couches d'objets/personnages � �viter au spawn.")]
    [SerializeField] private LayerMask spawnBlockLayers = ~0;
    [Tooltip("Rayon de v�rification de d�gagement autour du point de spawn.")]
    [SerializeField] private float spawnClearRadius = 0.35f;
    [Tooltip("Nombre max d'essais pour trouver un point libre dans une zone.")]
    [SerializeField] private int maxClearPointAttempts = 12;

    private readonly List<Fire> _activeFires = new List<Fire>();
    private readonly Dictionary<Fire, ZoneGroup> _fireToGroup = new Dictionary<Fire, ZoneGroup>();
    // Zone occupancy mapping
    private readonly Dictionary<BoxCollider, Fire> _zoneOccupancy = new Dictionary<BoxCollider, Fire>();
    // Rapide inverse mapping
    private readonly Dictionary<Fire, BoxCollider> _fireToZone = new Dictionary<Fire, BoxCollider>();

    private readonly Collider[] _overlapBuffer = new Collider[8];

    public IReadOnlyList<Fire> ActiveFires => _activeFires;

    // --- Dégâts cumulés ---
    // Accumulateurs pour convertir les dégâts/s flottants en entiers transmis à BoatStateManager
    private float _playerDamageAccumulator = 0f;
    private float _enemyDamageAccumulator = 0f;

    private void Awake()
    {
        // Ne d�truit plus les duplicatas; conserve la premi�re instance pour compatibilit� �ventuelle
        if (Instance == null) Instance = this;
    }

    private void Update()
    {
        if (_activeFires.Count == 0) return;

        float playerDps = 0f;
        float enemyDps = 0f;

        CleanNullFires();

        for (int i = 0; i < _activeFires.Count; i++)
        {
            var fire = _activeFires[i];
            if (fire == null) continue;

            int tier = Mathf.Max(1, fire.CurrentTier);
            float dpsForFire = 0.5f * tier; // number of damage per second per tier

            if (fire.Side == BoatSide.Player)
                playerDps += dpsForFire;
            else if (fire.Side == BoatSide.Enemy)
                enemyDps += dpsForFire;
        }

        float delta = Time.deltaTime;
        _playerDamageAccumulator += playerDps * delta;
        _enemyDamageAccumulator += enemyDps * delta;

        if (BoatStateManager.Instance != null)
        {
            int playerWhole = (int)_playerDamageAccumulator;
            if (playerWhole > 0)
            {
                BoatStateManager.Instance.Damage(BoatSide.Player, playerWhole);
                _playerDamageAccumulator -= playerWhole;
            }

            int enemyWhole = (int)_enemyDamageAccumulator;
            if (enemyWhole > 0)
            {
                BoatStateManager.Instance.Damage(BoatSide.Enemy, enemyWhole);
                _enemyDamageAccumulator -= enemyWhole;
            }
        }
    }

    // Clean up null references from active fires and mapping
    private void CleanNullFires()
    {
        for (int i = _activeFires.Count - 1; i >= 0; i--)
        {
            if (_activeFires[i] == null) _activeFires.RemoveAt(i);
        }

        var deadFires = new List<Fire>();
        foreach (var kvp in _fireToGroup)
            if (kvp.Key == null) deadFires.Add(kvp.Key);
        foreach (var f in deadFires) _fireToGroup.Remove(f);

        var deadZones = new List<BoxCollider>();
        foreach (var kvp in _zoneOccupancy)
            if (kvp.Value == null) deadZones.Add(kvp.Key);
        foreach (var z in deadZones) _zoneOccupancy.Remove(z);

        var deadInverse = new List<Fire>();
        foreach (var kvp in _fireToZone)
            if (kvp.Key == null) deadInverse.Add(kvp.Key);
        foreach (var f in deadInverse) _fireToZone.Remove(f);
    }

    private bool IsZoneFree(BoxCollider zone) => zone != null && !_zoneOccupancy.ContainsKey(zone);

    /// <summary>
    /// Crée un feu à la position spécifiée.
    /// </summary>
    public void SpawnFireAtPosition(Vector3 position)
    {
        CleanNullFires();
        if (_activeFires.Count >= maxActiveFires) return;

        // Trouver la zone qui contient cette position
        BoxCollider containingZone = FindContainingFreeZone(position);
        
        // Si aucune zone trouvée, essayer de trouver une zone proche
        if (containingZone == null)
        {
            // Chercher dans tous les groupes pour trouver une zone proche
            float closestDist = float.MaxValue;
            BoxCollider closestZone = null;
            
            foreach (var g in groups)
            {
                if (g == null) continue;
                
                if (g.mainZone != null)
                {
                    float dist = Vector3.Distance(position, g.mainZone.bounds.center);
                    if (dist < closestDist && IsZoneFree(g.mainZone))
                    {
                        closestDist = dist;
                        closestZone = g.mainZone;
                    }
                }
                
                if (g.annexZones != null)
                {
                    foreach (var annex in g.annexZones)
                    {
                        if (annex == null) continue;
                        float dist = Vector3.Distance(position, annex.bounds.center);
                        if (dist < closestDist && IsZoneFree(annex))
                        {
                            closestDist = dist;
                            closestZone = annex;
                        }
                    }
                }
            }
            
            containingZone = closestZone;
        }

        // Find the corresponding group
        ZoneGroup targetGroup = null;
        if (containingZone != null)
        {
            foreach (var g in groups)
            {
                if (g == null) continue;
                if (g.mainZone == containingZone)
                {
                    targetGroup = g;
                    break;
                }
                if (g.annexZones != null && g.annexZones.Contains(containingZone))
                {
                    targetGroup = g;
                    break;
                }
            }
        }

        // Spawn position adjustment
        Vector3 spawnPos = position;
        if (containingZone != null)
        {
            Vector3 randomPos;
            if (TryFindClearPointInBox(containingZone, out randomPos))
            {
                spawnPos = randomPos;
            }
            else
            {
                // If the original position is outside the zone, use the center
                if (!PointInsideBox(containingZone, position))
                {
                    spawnPos = containingZone.bounds.center;
                }
            }
        }

        CreateFire(spawnPos, targetGroup, containingZone);
    }

    // Create a fire at the given position, associated with the given group and zone
    private void CreateFire(Vector3 position, ZoneGroup group, BoxCollider zoneUsed)
    {
        if (_activeFires.Count >= maxActiveFires) return;
        if (zoneUsed != null && !IsZoneFree(zoneUsed)) return;

        // if no zone specified, try to find one
        if (zoneUsed == null)
        {
            zoneUsed = FindContainingFreeZone(position);
        }

        // If we have a zone, pick a clear point inside it
        if (zoneUsed != null)
        {
            Vector3 randomPos;
            if (TryFindClearPointInBox(zoneUsed, out randomPos))
            {
                position = randomPos;
            }
        }

        GameObject go = Instantiate(firePrefab, position, Quaternion.identity);

        // Parent to zone if applicable
        if (zoneUsed != null)
            go.transform.SetParent(zoneUsed.transform, true);

        Fire fire = go.GetComponent<Fire>();
        if (fire != null)
        {
            // Initialiser le feu avec le côté du spawner
            fire.Initialize(side);
            
            _activeFires.Add(fire);
            _fireToGroup[fire] = group;
            if (zoneUsed != null)
            {
                _zoneOccupancy[zoneUsed] = fire;
                _fireToZone[fire] = zoneUsed;
            }
        }
    }

    // Get a random point inside the given BoxCollider
    private static Vector3 RandomPointInBox(BoxCollider box)
    {
        Vector3 size = box.size;
        Vector3 half = size * 0.5f;
        Vector3 local = new Vector3(
            Random.Range(-half.x, half.x),
            Random.Range(-half.y, half.y),
            Random.Range(-half.z, half.z)
        );
        return box.transform.TransformPoint(box.center + local);
    }

    // Attempt to spread fire from the given source fire
    public void TrySpreadFromFire(Fire source)
    {
        CleanNullFires();
        if (_activeFires.Count >= maxActiveFires || source == null) return;

        ZoneGroup group = null;
        _fireToGroup.TryGetValue(source, out group);

        BoxCollider sourceZone = null;
        _fireToZone.TryGetValue(source, out sourceZone);

        if (group != null && group.annexZones != null && group.annexZones.Count > 0)
        {
            var freeAnnexes = new List<BoxCollider>();
            foreach (var a in group.annexZones)
            {
                if (a != null && IsZoneFree(a))
                    freeAnnexes.Add(a);
            }

            while (freeAnnexes.Count > 0)
            {
                int idx = Random.Range(0, freeAnnexes.Count);
                var annex = freeAnnexes[idx];

                Vector3 pos;
                if (TryFindClearPointInBox(annex, out pos))
                {
                    CreateFire(pos, group, annex);
                    return;
                }
                freeAnnexes.RemoveAt(idx);
            }
        }

        // None of the annex zones are free, abort if source is already in a zone
        if (sourceZone != null)
        {
            return;
        }

        // Fallback local : tente plusieurs positions autour de la source, libres et non-occupant une zone d�j� occup�e.
        Vector3 localPos;
        BoxCollider containing;
        if (TryFindClearLocalAround(source.transform.position, localSpreadRadius, out localPos, out containing))
        {
            CreateFire(localPos, group, containing);
        }
    }

    public void NotifyFireDestroyed(Fire fire)
    {
        if (fire == null) return;
        _activeFires.Remove(fire);
        _fireToGroup.Remove(fire);

        BoxCollider zone;
        if (_fireToZone.TryGetValue(fire, out zone))
        {
            _fireToZone.Remove(fire);
            if (zone != null && _zoneOccupancy.ContainsKey(zone))
                _zoneOccupancy.Remove(zone);
        }
        else
        {
            // Slow path: find zone by value
            BoxCollider zoneToRemove = null;
            foreach (var kvp in _zoneOccupancy)
            {
                if (kvp.Value == fire)
                {
                    zoneToRemove = kvp.Key;
                    break;
                }
            }
            if (zoneToRemove != null)
                _zoneOccupancy.Remove(zoneToRemove);
        }
    }

    // --- Fire Slider ---
    public int GetTotalZoneCount()
    {
        int count = 0;
        foreach (var g in groups)
        {
            if (g == null) continue;
            if (g.mainZone != null) count++;
        }
        return count;
    }

    // All active fires' tier sum
    public int GetActiveFireTierSum()
    {
        CleanNullFires();
        int sum = 0;
        foreach (var f in _activeFires)
        {
            if (f != null) sum += f.CurrentTier;
        }
        return sum;
    }

    // -------------------------------------------------
    // Detect zone containing a world position that is free
    // -------------------------------------------------
    private BoxCollider FindContainingFreeZone(Vector3 worldPos)
    {
        BoxCollider candidate = null;
        foreach (var g in groups)
        {
            if (g == null) continue;
            // Main
            if (g.mainZone != null && PointInsideBox(g.mainZone, worldPos))
            {
                candidate = g.mainZone;
                if (IsZoneFree(candidate)) return candidate;
                return candidate; // occupied
            }
            // Annexes
            if (g.annexZones != null)
            {
                foreach (var a in g.annexZones)
                {
                    if (a == null) continue;
                    if (PointInsideBox(a, worldPos))
                    {
                        candidate = a;
                        if (IsZoneFree(candidate)) return candidate;
                        return candidate;
                    }
                }
            }
        }
        return null;
    }

    private bool PointInsideBox(BoxCollider box, Vector3 worldPos)
    {
        Vector3 local = box.transform.InverseTransformPoint(worldPos) - box.center;
        Vector3 half = box.size * 0.5f;
        return Mathf.Abs(local.x) <= half.x &&
               Mathf.Abs(local.y) <= half.y &&
               Mathf.Abs(local.z) <= half.z;
    }

    // ---------------- New anti-overlap methods ----------------

    // Check if a position is clear of blocking objects
    private bool IsPositionClear(Vector3 position)
    {
        int hits = Physics.OverlapSphereNonAlloc(
            position,
            spawnClearRadius,
            _overlapBuffer,
            spawnBlockLayers,
            QueryTriggerInteraction.Ignore
        );
        return hits == 0;
    }

    // Try to find a clear point inside a BoxCollider
    private bool TryFindClearPointInBox(BoxCollider box, out Vector3 pos)
    {
        for (int i = 0; i < maxClearPointAttempts; i++)
        {
            var candidate = RandomPointInBox(box);
            if (IsPositionClear(candidate))
            {
                pos = candidate;
                return true;
            }
        }
        pos = Vector3.zero;
        return false;
    }

    private bool TryFindClearLocalAround(Vector3 origin, float radius, out Vector3 pos, out BoxCollider zoneUsed)
    {
        for (int i = 0; i < maxClearPointAttempts; i++)
        {
            Vector2 circle = Random.insideUnitCircle * radius;
            Vector3 candidate = origin + new Vector3(circle.x, 0f, circle.y);

            // Ne pas choisir un point qui tomberait dans une zone d�j� occup�e
            var containing = FindContainingFreeZone(candidate);
            if (containing != null && !IsZoneFree(containing))
                continue;

            if (IsPositionClear(candidate))
            {
                pos = candidate;
                zoneUsed = containing;
                return true;
            }
        }
        pos = Vector3.zero;
        zoneUsed = null;
        return false;
    }
}