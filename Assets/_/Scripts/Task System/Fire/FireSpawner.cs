using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FireSpawner : MonoBehaviour
{
    public static FireSpawner Instance;

    [System.Serializable]
    public class ZoneGroup
    {
        [Tooltip("Zone principale où un feu peut apparaître initialement.")]
        public BoxCollider mainZone;
        [Tooltip("Zones annexes reliées à cette zone. Utilisées lors de la propagation (tier 5).")]
        public List<BoxCollider> annexZones = new List<BoxCollider>();
    }

    [Header("Groupes de zones")]
    [SerializeField] private List<ZoneGroup> groups = new List<ZoneGroup>();

    [Header("Prefabs / Paramètres")]
    [SerializeField] private GameObject firePrefab;
    [SerializeField] private int maxActiveFires = 12;
    [SerializeField] private float spawnIntervalMin = 6f;
    [SerializeField] private float spawnIntervalMax = 12f;

    [Header("Propagation (fallback)")]
    [Tooltip("Distance max autour du feu source pour propagation locale si aucune zone annexe n'est disponible.")]
    [SerializeField] private float localSpreadRadius = 2.5f;

    private readonly List<Fire> _activeFires = new List<Fire>();
    private readonly Dictionary<Fire, ZoneGroup> _fireToGroup = new Dictionary<Fire, ZoneGroup>();
    // Zone occupancy mapping
    private readonly Dictionary<BoxCollider, Fire> _zoneOccupancy = new Dictionary<BoxCollider, Fire>();
    // Rapide inverse mapping
    private readonly Dictionary<Fire, BoxCollider> _fireToZone = new Dictionary<Fire, BoxCollider>();

    private Coroutine _spawnRoutine;

    public IReadOnlyList<Fire> ActiveFires => _activeFires;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void OnEnable()
    {
        // Start spawn loop
        _spawnRoutine = StartCoroutine(SpawnLoop());
    }

    private void OnDisable()
    {
        // Stop spawn loop
        if (_spawnRoutine != null) StopCoroutine(_spawnRoutine);
    }

    // Spawn loop coroutine
    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            float wait = Random.Range(spawnIntervalMin, spawnIntervalMax);
            yield return new WaitForSeconds(wait);

            CleanNullFires();

            if (_activeFires.Count >= maxActiveFires) continue;
            SpawnFireInRandomGroup();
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

    private void SpawnFireInRandomGroup()
    {
        if (firePrefab == null || groups.Count == 0) return;

        // Gather available groups with free main zones
        var available = new List<ZoneGroup>();
        foreach (var g in groups)
        {
            if (g != null && g.mainZone != null && IsZoneFree(g.mainZone))
                available.Add(g);
        }
        if (available.Count == 0) return;

        ZoneGroup group = available[Random.Range(0, available.Count)];
        Vector3 pos = RandomPointInBox(group.mainZone);
        CreateFire(pos, group, group.mainZone);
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
            // if found zone is occupied, abort
            if (zoneUsed != null && !IsZoneFree(zoneUsed))
                return;
        }

        GameObject go = Instantiate(firePrefab, position, Quaternion.identity);
        Fire fire = go.GetComponent<Fire>();
        if (fire != null)
        {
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

            if (freeAnnexes.Count > 0)
            {
                var annex = freeAnnexes[Random.Range(0, freeAnnexes.Count)];
                Vector3 pos = RandomPointInBox(annex);
                CreateFire(pos, group, annex);
                return;
            }
        }

        // None of the annex zones are free, abort if source is already in a zone
        if (sourceZone != null)
        {
            return;
        }

        // Fallback local : seulement si position hors de toute zone occupée détectable.
        Vector2 circle = Random.insideUnitCircle * localSpreadRadius;
        Vector3 localPos = source.transform.position + new Vector3(circle.x, 0f, circle.y);

        // Check if inside any occupied zone
        var containing = FindContainingFreeZone(localPos);
        if (containing != null && !IsZoneFree(containing))
        {
            return;
        }

        CreateFire(localPos, group, containing);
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

    // --- Slider Feu ---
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
}