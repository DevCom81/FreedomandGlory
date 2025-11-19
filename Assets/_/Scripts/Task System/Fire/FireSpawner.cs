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
    private Coroutine _spawnRoutine;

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

        var toRemove = new List<Fire>();
        foreach (var kvp in _fireToGroup)
        {
            if (kvp.Key == null) toRemove.Add(kvp.Key);
        }
        foreach (var k in toRemove)
        {
            _fireToGroup.Remove(k);
        }
    }

    // Spawn a fire in a random valid group
    private void SpawnFireInRandomGroup()
    {
        if (firePrefab == null || groups.Count == 0) return;

        ZoneGroup group = null;
        int guard = 0;
        while (guard++ < 50 && group == null)
        {
            var candidate = groups[Random.Range(0, groups.Count)];
            if (candidate != null && candidate.mainZone != null)
                group = candidate;
        }
        if (group == null) return;

        Vector3 pos = RandomPointInBox(group.mainZone);
        CreateFire(pos, group);
    }

    // Create a fire instance at the specified position and associate it with the given group
    private void CreateFire(Vector3 position, ZoneGroup group)
    {
        if (_activeFires.Count >= maxActiveFires) return;
        GameObject go = Instantiate(firePrefab, position, Quaternion.identity);
        Fire fire = go.GetComponent<Fire>();
        if (fire != null)
        {
            _activeFires.Add(fire);
            _fireToGroup[fire] = group;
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

        // Try to use annex zones first
        if (group != null && group.annexZones != null && group.annexZones.Count > 0)
        {
            BoxCollider annex = null;
            int guard = 0;
            while (guard++ < 50 && annex == null && group.annexZones.Count > 0)
            {
                var candidate = group.annexZones[Random.Range(0, group.annexZones.Count)];
                if (candidate != null) annex = candidate;
            }

            if (annex != null)
            {
                Vector3 pos = RandomPointInBox(annex);
                CreateFire(pos, group);
                return;
            }
        }

        Vector2 circle = Random.insideUnitCircle * localSpreadRadius;
        Vector3 localPos = source.transform.position + new Vector3(circle.x, 0f, circle.y);
        CreateFire(localPos, group);
    }
}