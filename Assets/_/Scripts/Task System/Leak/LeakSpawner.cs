using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class LeakSpawner : MonoBehaviour
{
    [Header("Camp / Cible")]
    [SerializeField] private BoatSide side = BoatSide.Player;
    public BoatSide Side => side;

    [Header("Zones de spawn")]
    [SerializeField] private List<BoxCollider> zones = new List<BoxCollider>();

    [Header("Spawn")]
    [SerializeField] private GameObject leakPrefab;
    [SerializeField] private float spawnIntervalMin = 4f;
    [SerializeField] private float spawnIntervalMax = 9f;

    [Header("Anti-chevauchement")]
    [Tooltip("Couches d'objets/personnages � �viter au spawn.")]
    [SerializeField] private LayerMask spawnBlockLayers = ~0;
    [Tooltip("Rayon de v�rification de d�gagement autour du point de spawn.")]
    [SerializeField] private float spawnClearRadius = 0.35f;
    [Tooltip("Nombre max d'essais pour trouver un point libre dans une zone.")]
    [SerializeField] private int maxClearPointAttempts = 12;

    private readonly List<Leak> _activeLeaks = new List<Leak>();
    private readonly Dictionary<BoxCollider, Leak> _zoneToLeak = new Dictionary<BoxCollider, Leak>();
    private readonly Collider[] _overlapBuffer = new Collider[8];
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

    /// <summary>
    /// Crée une fuite à la position spécifiée (appelé depuis l'extérieur, par exemple par un boulet de canon).
    /// </summary>
    public void SpawnLeakAtPosition(Vector3 position)
    {
        CleanNullLeaks();

        // Trouver la zone la plus proche qui est libre
        BoxCollider closestZone = null;
        float closestDist = float.MaxValue;

        foreach (var zone in zones)
        {
            if (zone == null) continue;
            
            // Vérifier si la zone est libre
            if (!_zoneToLeak.TryGetValue(zone, out var existingLeak) || existingLeak == null)
            {
                float dist = Vector3.Distance(position, zone.bounds.center);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    closestZone = zone;
                }
            }
        }

        if (closestZone == null) return;

        // Trouver un point clair dans la zone
        Vector3 spawnPos;
        if (PointInsideBox(closestZone, position))
        {
            spawnPos = position;
        }
        else
        {
            // Si la position n'est pas dans la zone, utiliser le centre de la zone
            if (!TryFindClearPointInBox(closestZone, out spawnPos))
            {
                spawnPos = closestZone.bounds.center;
            }
        }

        // Créer la fuite
        GameObject go = Instantiate(leakPrefab, spawnPos, Quaternion.identity);
        go.transform.SetParent(closestZone.transform, true);

        Leak leak = go.GetComponent<Leak>();
        if (leak != null)
        {
            leak.Initialize(side);
            _activeLeaks.Add(leak);
            _zoneToLeak[closestZone] = leak;
        }
    }

    // Vérifie si un point est dans une BoxCollider
    private bool PointInsideBox(BoxCollider box, Vector3 worldPos)
    {
        Vector3 local = box.transform.InverseTransformPoint(worldPos) - box.center;
        Vector3 half = box.size * 0.5f;
        return Mathf.Abs(local.x) <= half.x &&
               Mathf.Abs(local.y) <= half.y &&
               Mathf.Abs(local.z) <= half.z;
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
                freeZones.Add(z);
        }

        if (freeZones.Count == 0) return;

        // Shuffle free zones
        for (int i = 0; i < freeZones.Count; i++)
        {
            int idx = Random.Range(i, freeZones.Count);
            var tmp = freeZones[i];
            freeZones[i] = freeZones[idx];
            freeZones[idx] = tmp;
        }

        BoxCollider chosenZone = null;
        Vector3 pos = Vector3.zero;

        for (int i = 0; i < freeZones.Count; i++)
        {
            if (TryFindClearPointInBox(freeZones[i], out pos))
            {
                chosenZone = freeZones[i];
                break;
            }
        }

        if (chosenZone == null) return;

        GameObject go = Instantiate(leakPrefab, pos, Quaternion.identity);

        // Parent to the chosen zone for organization
        go.transform.SetParent(chosenZone.transform, true);

        Leak leak = go.GetComponent<Leak>();
        if (leak != null)
        {
            // Initialise la fuite avec le camp du spawner
            leak.Initialize(side);

            _activeLeaks.Add(leak);
            _zoneToLeak[chosenZone] = leak;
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
}