using UnityEngine;
using System.Collections;

public class TutorialIncidentHelper : MonoBehaviour
{
    [Header("Leak Prefab")]
    [SerializeField] private GameObject leakPrefab;
    
    [Header("Fire Prefab")]
    [SerializeField] private GameObject firePrefab;
    
    [Header("Spawn Settings")]
    [SerializeField] private Vector3 leakSpawnPosition = Vector3.zero;
    [SerializeField] private Vector3 fireSpawnPosition = Vector3.zero;
    [SerializeField] private Transform spawnParent;

    private GameObject currentLeak;
    private GameObject currentFire;

    public void SpawnLeak()
    {
        TutorialManager tm = FindAnyObjectByType<TutorialManager>();
        if (tm != null && tm.TutorialActive && tm.GetCurrentStepName() != "RepairLeak")
        {
            Debug.LogWarning($"[TutorialIncidentHelper] SpawnLeak blocked because current step is '{tm.GetCurrentStepName()}'");
            return;
        }

        // Calculate spawn position once
        Vector3 spawnPos = spawnParent != null ? spawnParent.TransformPoint(leakSpawnPosition) : leakSpawnPosition;
        
        // Try to use LeakSpawner if available (preferred method)
        LeakSpawner[] spawners = FindObjectsByType<LeakSpawner>(FindObjectsSortMode.None);
        LeakSpawner playerSpawner = System.Array.Find(spawners, s => s != null && s.Side == BoatSide.Player);
        
        if (playerSpawner != null)
        {
            Debug.Log("[TutorialIncidentHelper] Using LeakSpawner to spawn leak");
            playerSpawner.SpawnLeakAtPosition(spawnPos);
            
            // Find the newly created leak
            StartCoroutine(FindSpawnedLeak());
            return;
        }
        
        // Fallback: direct instantiation if no LeakSpawner found
        if (leakPrefab == null)
        {
            Debug.LogWarning("[TutorialIncidentHelper] Leak prefab not assigned and no LeakSpawner found!");
            return;
        }

        Debug.Log("[TutorialIncidentHelper] No LeakSpawner found, using direct instantiation");

        // Clean up existing leak
        if (currentLeak != null)
        {
            Destroy(currentLeak);
        }

        currentLeak = Instantiate(leakPrefab, spawnPos, Quaternion.identity, spawnParent);
        
        // Initialize leak if it has Leak component
        Leak leak = currentLeak.GetComponent<Leak>();
        if (leak != null)
        {
            leak.Initialize(BoatSide.Player);
        }

        Debug.Log($"[TutorialIncidentHelper] Leak spawned at {spawnPos}");
        
        // Update tutorial highlight target if tutorial is active
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null && tutorialManager.TutorialActive)
        {
            tutorialManager.UpdateCurrentStepHighlightTarget(currentLeak);
        }
    }
    
    private IEnumerator FindSpawnedLeak()
    {
        // Wait a frame for the leak to be created
        yield return null;
        
        // Find the most recent leak on the player side
        Leak[] leaks = FindObjectsByType<Leak>(FindObjectsSortMode.None);
        Leak playerLeak = null;
        
        foreach (var leak in leaks)
        {
            if (leak != null && leak.gameObject.activeInHierarchy && leak.Side == BoatSide.Player)
            {
                // If we don't have a leak yet, or if this one is different from currentLeak, use it
                if (playerLeak == null || (currentLeak == null || leak.gameObject != currentLeak))
                {
                    playerLeak = leak;
                    currentLeak = leak.gameObject;
                }
            }
        }
        
        if (playerLeak != null)
        {
            Debug.Log($"[TutorialIncidentHelper] Found spawned leak: {playerLeak.name}");
            currentLeak = playerLeak.gameObject;
            
            // Update tutorial highlight target if tutorial is active
            TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
            if (tutorialManager != null && tutorialManager.TutorialActive)
            {
                tutorialManager.UpdateCurrentStepHighlightTarget(currentLeak);
            }
        }
        else
        {
            Debug.LogWarning("[TutorialIncidentHelper] Could not find spawned leak!");
        }
    }

    public void SpawnFire()
    {
        TutorialManager tm = FindAnyObjectByType<TutorialManager>();
        if (tm != null && tm.TutorialActive && tm.GetCurrentStepName() != "ExtinguishFire")
        {
            Debug.LogWarning($"[TutorialIncidentHelper] SpawnFire blocked because current step is '{tm.GetCurrentStepName()}'");
            return;
        }

        // Calculate spawn position once
        Vector3 spawnPos = spawnParent != null ? spawnParent.TransformPoint(fireSpawnPosition) : fireSpawnPosition;
        
        // Try to use FireSpawner if available (preferred method)
        FireSpawner[] spawners = FindObjectsByType<FireSpawner>(FindObjectsSortMode.None);
        FireSpawner playerSpawner = System.Array.Find(spawners, s => s != null && s.Side == BoatSide.Player);
        
        if (playerSpawner != null)
        {
            Debug.Log("[TutorialIncidentHelper] Using FireSpawner to spawn fire");
            playerSpawner.SpawnFireAtPosition(spawnPos);
            
            // Find the newly created fire
            StartCoroutine(FindSpawnedFire());
            return;
        }
        
        // Fallback: direct instantiation if no FireSpawner found
        if (firePrefab == null)
        {
            Debug.LogWarning("[TutorialIncidentHelper] Fire prefab not assigned and no FireSpawner found!");
            return;
        }

        Debug.Log("[TutorialIncidentHelper] No FireSpawner found, using direct instantiation");

        // Clean up existing fire
        if (currentFire != null)
        {
            Destroy(currentFire);
        }

        currentFire = Instantiate(firePrefab, spawnPos, Quaternion.identity, spawnParent);
        
        // Initialize fire if it has Fire component
        Fire fire = currentFire.GetComponent<Fire>();
        if (fire != null)
        {
            fire.Initialize(BoatSide.Player);
        }

        Debug.Log($"[TutorialIncidentHelper] Fire spawned at {spawnPos}");
        
        // Update tutorial highlight target if tutorial is active
        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null && tutorialManager.TutorialActive)
        {
            tutorialManager.UpdateCurrentStepHighlightTarget(currentFire);
        }
    }
    
    private IEnumerator FindSpawnedFire()
    {
        // Wait a frame for the fire to be created
        yield return null;
        
        // Find the most recent fire on the player side
        Fire[] fires = FindObjectsByType<Fire>(FindObjectsSortMode.None);
        Fire playerFire = null;
        
        foreach (var fire in fires)
        {
            if (fire != null && fire.gameObject.activeInHierarchy && fire.Side == BoatSide.Player)
            {
                // If we don't have a fire yet, or if this one is different from currentFire, use it
                if (playerFire == null || (currentFire == null || fire.gameObject != currentFire))
                {
                    playerFire = fire;
                    currentFire = fire.gameObject;
                }
            }
        }
        
        if (playerFire != null)
        {
            Debug.Log($"[TutorialIncidentHelper] Found spawned fire: {playerFire.name}");
            currentFire = playerFire.gameObject;
            
            // Update tutorial highlight target if tutorial is active
            TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
            if (tutorialManager != null && tutorialManager.TutorialActive)
            {
                tutorialManager.UpdateCurrentStepHighlightTarget(currentFire);
            }
        }
        else
        {
            Debug.LogWarning("[TutorialIncidentHelper] Could not find spawned fire!");
        }
    }

    public void CleanupIncidents()
    {
        if (currentLeak != null)
        {
            Destroy(currentLeak);
            currentLeak = null;
        }

        if (currentFire != null)
        {
            Destroy(currentFire);
            currentFire = null;
        }
    }
}

