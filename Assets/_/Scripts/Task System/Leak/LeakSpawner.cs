using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class LeakSpawner : MonoBehaviour
{
    [Header("Zones de spawn (BoxCollider + LeakZone requis)")]
    [SerializeField] private List<BoxCollider> zones = new List<BoxCollider>();

    [Header("Spawn")]
    [SerializeField] private GameObject leakPrefab;
    [SerializeField] private float spawnIntervalMin = 4f;
    [SerializeField] private float spawnIntervalMax = 9f;

    private readonly List<Leak> _activeLeaks = new List<Leak>();
    private readonly Dictionary<BoxCollider, Leak> _zoneToLeak = new Dictionary<BoxCollider, Leak>();
    private Coroutine _spawnRoutine;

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

            CleanNullLeaks();

            SpawnLeak();
        }
    }

    // Clean up null references from active leaks and zone mappings
    private void CleanNullLeaks()
    {
        for (int i = _activeLeaks.Count - 1; i >= 0; i--)
        {
            if (_activeLeaks[i] == null) _activeLeaks.RemoveAt(i);
        }

        if (_zoneToLeak.Count > 0)
        {
            var zonesToClear = new List<BoxCollider>();
            foreach (var kvp in _zoneToLeak)
            {
                if (kvp.Value == null)
                {
                    zonesToClear.Add(kvp.Key);
                }
            }
            for (int i = 0; i < zonesToClear.Count; i++)
            {
                _zoneToLeak.Remove(zonesToClear[i]);
            }
        }
    }

    // Spawn a leak in a random free zone
    private void SpawnLeak()
    {
        if (leakPrefab == null || zones.Count == 0) return;

        List<BoxCollider> freeZones = new List<BoxCollider>();
        for (int i = 0; i < zones.Count; i++)
        {
            var z = zones[i];
            if (!_zoneToLeak.TryGetValue(z, out var existingLeak) || existingLeak == null)
            {
                freeZones.Add(z);
            }
        }

        if (freeZones.Count == 0) return;

        BoxCollider zone = freeZones[Random.Range(0, freeZones.Count)];
        Vector3 pos = RandomPointInBox(zone);
        GameObject go = Instantiate(leakPrefab, pos, Quaternion.identity);
        Leak leak = go.GetComponent<Leak>();
        if (leak != null)
        {
            // Initialize leak side from LeakZone component
            var leakZone = zone.GetComponent<LeakZone>();
            if (leakZone != null)
            {
                leak.Initialize(leakZone.Side);
            }

            _activeLeaks.Add(leak);
            _zoneToLeak[zone] = leak;
        }
    }

    // Get a random point inside a BoxCollider
    private static Vector3 RandomPointInBox(BoxCollider box)
    {
        Vector3 size = box.size;
        Vector3 half = size * 0.5f;

        Vector3 localPoint = new Vector3(
            Random.Range(-half.x, half.x),
            Random.Range(-half.y, half.y),
            Random.Range(-half.z, half.z)
        );
        return box.transform.TransformPoint(box.center + localPoint);
    }
}