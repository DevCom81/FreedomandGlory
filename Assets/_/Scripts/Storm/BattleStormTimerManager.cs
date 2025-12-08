using UnityEngine;
using System;
using System.Collections;
using UnityEngine.Events;

/// <summary>
/// UnityEvent avec un paramètre float pour le timer.
/// </summary>
[System.Serializable]
public class FloatUnityEvent : UnityEvent<float>
{
}

/// <summary>
/// Gère le timer et les conditions de victoire/défaite pour la scène BattleStorm.
/// Spawne des Leaks et Fire périodiquement sur le bateau du joueur.
/// Le joueur gagne s'il survit jusqu'à la fin du timer.
/// Le joueur perd si son bateau est détruit (HP <= 0 ou eau >= 100%).
/// </summary>
public class BattleStormTimerManager : MonoBehaviour
{
    [Header("Timer Settings")]
    [Tooltip("Durée du timer en secondes (ex: 120 = 2 minutes, 300 = 5 minutes)")]
    [SerializeField] private float timerDuration = 120f; // 120 secondes = 2 minutes par défaut
    
    [Tooltip("Temps restant actuel")]
    [SerializeField] private float timeRemaining;
    
    [Header("Spawn Settings")]
    [Tooltip("Référence au LeakSpawner pour le bateau du joueur")]
    [SerializeField] private LeakSpawner leakSpawner;
    
    [Tooltip("Référence au FireSpawner pour le bateau du joueur")]
    [SerializeField] private FireSpawner fireSpawner;
    
    [Header("Spawn Timing")]
    [Tooltip("Délai initial avant le premier spawn (en secondes)")]
    [SerializeField] private float initialSpawnDelay = 5f;
    
    [Tooltip("Intervalle entre chaque spawn de leak (en secondes)")]
    [SerializeField] private float leakSpawnInterval = 15f;
    
    [Tooltip("Intervalle entre chaque spawn de fire (en secondes)")]
    [SerializeField] private float fireSpawnInterval = 20f;
    
    [Header("Spawn Position Reference")]
    [Tooltip("Transform de référence pour le spawn (ex: transform du bateau). Si null, utilise le transform du spawner.")]
    [SerializeField] private Transform boatTransform;
    
    [Tooltip("Rayon autour du bateau pour spawner aléatoirement (si aucune position spécifique n'est fournie)")]
    [SerializeField] private float spawnRadius = 5f;
    
    [Header("Difficulty Scaling")]
    [Tooltip("Réduit les intervalles de spawn au fil du temps pour augmenter la difficulté")]
    [SerializeField] private bool enableDifficultyScaling = true;
    
    [Tooltip("Réduction de l'intervalle par minute écoulée (en secondes)")]
    [SerializeField] private float spawnIntervalReductionPerMinute = 2f;
    
    [Tooltip("Intervalle minimum (ne descendra pas en dessous)")]
    [SerializeField] private float minSpawnInterval = 5f;
    
    [Header("Defeat Conditions")]
    [Tooltip("Pourcentage d'eau maximum avant défaite (0-100)")]
    [SerializeField] private float maxWaterPercentage = 100f;
    
    [Tooltip("Points de vie minimum avant défaite")]
    [SerializeField] private int minHP = 0;
    
    [Header("Events")]
    [Tooltip("Appelé quand le timer démarre")]
    [SerializeField] private UnityEvent onTimerStarted;
    
    [Tooltip("Appelé chaque seconde avec le temps restant")]
    [SerializeField] private FloatUnityEvent onTimerTick;
    
    [Tooltip("Appelé quand le joueur gagne (survit jusqu'à la fin)")]
    [SerializeField] private UnityEvent onVictory;
    
    [Tooltip("Appelé quand le joueur perd (bateau détruit)")]
    [SerializeField] private UnityEvent onDefeat;
    
    [Header("Auto Start")]
    [Tooltip("Démarre automatiquement le timer au Start()")]
    [SerializeField] private bool autoStartOnPlay = true;
    
    [Header("Debug")]
    [SerializeField] private bool debugMode = true;
    
    // État interne
    private bool isTimerRunning = false;
    private bool gameEnded = false;
    private Coroutine leakSpawnCoroutine;
    private Coroutine fireSpawnCoroutine;
    private float currentLeakInterval;
    private float currentFireInterval;
    
    // Propriétés publiques
    public float TimeRemaining => timeRemaining;
    public float TimerDuration => timerDuration;
    public bool IsTimerRunning => isTimerRunning;
    public bool GameEnded => gameEnded;
    
    // Événements statiques pour UI
    public static event Action<float> OnTimeRemainingChanged;
    public static event Action OnGameVictory;
    public static event Action OnGameDefeat;
    
    private void Awake()
    {
        // Chercher les spawners si non assignés
        // IMPORTANT: Filtrer par BoatSide.Player pour éviter de prendre le spawner ennemi
        if (leakSpawner == null)
        {
            LeakSpawner[] allLeakSpawners = FindObjectsByType<LeakSpawner>(FindObjectsSortMode.None);
            leakSpawner = System.Array.Find(allLeakSpawners, s => s != null && s.Side == BoatSide.Player);
            
            if (leakSpawner == null)
            {
                if (debugMode)
                {
                    Debug.LogWarning($"[BattleStormTimerManager] LeakSpawner pour Player non trouvé ! " +
                                   $"Spawners trouvés: {allLeakSpawners.Length}. " +
                                   "Assurez-vous qu'un LeakSpawner avec Side=Player est présent dans la scène.");
                }
            }
            else if (debugMode)
            {
                Debug.Log($"[BattleStormTimerManager] LeakSpawner trouvé pour Player: {leakSpawner.name}");
            }
        }
        
        if (fireSpawner == null)
        {
            FireSpawner[] allFireSpawners = FindObjectsByType<FireSpawner>(FindObjectsSortMode.None);
            fireSpawner = System.Array.Find(allFireSpawners, s => s != null && s.Side == BoatSide.Player);
            
            if (fireSpawner == null)
            {
                if (debugMode)
                {
                    Debug.LogWarning($"[BattleStormTimerManager] FireSpawner pour Player non trouvé ! " +
                                   $"Spawners trouvés: {allFireSpawners.Length}. " +
                                   "Assurez-vous qu'un FireSpawner avec Side=Player est présent dans la scène.");
                }
            }
            else if (debugMode)
            {
                Debug.Log($"[BattleStormTimerManager] FireSpawner trouvé pour Player: {fireSpawner.name}");
            }
        }
        
        // Vérifier que BoatStateManager existe
        if (BoatStateManager.Instance == null && debugMode)
        {
            Debug.LogWarning("[BattleStormTimerManager] BoatStateManager.Instance est null ! Assurez-vous qu'il est présent dans la scène.");
        }
    }
    
    private void Start()
    {
        // S'abonner aux événements de BoatStateManager
        if (BoatStateManager.Instance != null)
        {
            BoatStateManager.Instance.OnHPChanged += OnBoatHPChanged;
            BoatStateManager.Instance.OnWaterChanged += OnBoatWaterChanged;
        }
        
        // Initialiser les intervalles
        currentLeakInterval = leakSpawnInterval;
        currentFireInterval = fireSpawnInterval;
        
        // Vérifier que les spawners sont valides
        if (leakSpawner == null && debugMode)
        {
            Debug.LogError("[BattleStormTimerManager] LeakSpawner est null ! Les leaks ne pourront pas être spawnés.");
        }
        
        if (fireSpawner == null && debugMode)
        {
            Debug.LogError("[BattleStormTimerManager] FireSpawner est null ! Les fires ne pourront pas être spawnés.");
        }
        
        // Démarrer automatiquement si activé
        if (autoStartOnPlay)
        {
            if (debugMode)
                Debug.Log("[BattleStormTimerManager] Auto-start activé, démarrage du timer...");
            StartTimer();
        }
        else if (debugMode)
        {
            Debug.Log("[BattleStormTimerManager] Auto-start désactivé. Appelez StartTimer() manuellement.");
        }
    }
    
    private void OnDestroy()
    {
        // Se désabonner des événements
        if (BoatStateManager.Instance != null)
        {
            BoatStateManager.Instance.OnHPChanged -= OnBoatHPChanged;
            BoatStateManager.Instance.OnWaterChanged -= OnBoatWaterChanged;
        }
    }
    
    /// <summary>
    /// Démarre le timer et le système de spawn.
    /// </summary>
    public void StartTimer()
    {
        if (isTimerRunning || gameEnded)
        {
            if (debugMode)
                Debug.LogWarning("[BattleStormTimerManager] Le timer est déjà en cours ou la partie est terminée.");
            return;
        }
        
        isTimerRunning = true;
        timeRemaining = timerDuration;
        
        if (debugMode)
            Debug.Log($"[BattleStormTimerManager] Timer démarré ! Durée: {timerDuration}s");
        
        onTimerStarted?.Invoke();
        
        // Démarrer les coroutines de spawn après le délai initial
        StartCoroutine(StartSpawnRoutines());
        
        // Démarrer la coroutine du timer
        StartCoroutine(TimerCoroutine());
    }
    
    /// <summary>
    /// Arrête le timer et les spawns.
    /// </summary>
    public void StopTimer()
    {
        isTimerRunning = false;
        
        if (leakSpawnCoroutine != null)
        {
            StopCoroutine(leakSpawnCoroutine);
            leakSpawnCoroutine = null;
        }
        
        if (fireSpawnCoroutine != null)
        {
            StopCoroutine(fireSpawnCoroutine);
            fireSpawnCoroutine = null;
        }
        
        if (debugMode)
            Debug.Log("[BattleStormTimerManager] Timer arrêté.");
    }
    
    /// <summary>
    /// Réinitialise le timer et l'état du jeu.
    /// </summary>
    public void ResetTimer()
    {
        StopTimer();
        gameEnded = false;
        timeRemaining = timerDuration;
        currentLeakInterval = leakSpawnInterval;
        currentFireInterval = fireSpawnInterval;
        
        if (debugMode)
            Debug.Log("[BattleStormTimerManager] Timer réinitialisé.");
    }
    
    private IEnumerator StartSpawnRoutines()
    {
        if (debugMode)
            Debug.Log($"[BattleStormTimerManager] StartSpawnRoutines démarré. Délai initial: {initialSpawnDelay}s");
        
        // Attendre le délai initial
        yield return new WaitForSeconds(initialSpawnDelay);
        
        if (debugMode)
            Debug.Log("[BattleStormTimerManager] Délai initial écoulé, démarrage des coroutines de spawn...");
        
        // Vérifier que les spawners sont valides avant de démarrer
        if (leakSpawner == null)
        {
            Debug.LogError("[BattleStormTimerManager] LeakSpawner est null ! Impossible de démarrer la coroutine de spawn de leaks.");
        }
        else
        {
            leakSpawnCoroutine = StartCoroutine(LeakSpawnCoroutine());
            if (debugMode)
                Debug.Log($"[BattleStormTimerManager] Coroutine de spawn de leaks démarrée. Intervalle: {currentLeakInterval}s");
        }
        
        if (fireSpawner == null)
        {
            Debug.LogError("[BattleStormTimerManager] FireSpawner est null ! Impossible de démarrer la coroutine de spawn de fires.");
        }
        else
        {
            fireSpawnCoroutine = StartCoroutine(FireSpawnCoroutine());
            if (debugMode)
                Debug.Log($"[BattleStormTimerManager] Coroutine de spawn de fires démarrée. Intervalle: {currentFireInterval}s");
        }
    }
    
    private IEnumerator TimerCoroutine()
    {
        while (isTimerRunning && timeRemaining > 0f && !gameEnded)
        {
            yield return new WaitForSeconds(1f);
            
            if (!gameEnded)
            {
                timeRemaining -= 1f;
                onTimerTick?.Invoke(timeRemaining);
                OnTimeRemainingChanged?.Invoke(timeRemaining);
                
                if (debugMode && timeRemaining <= 5f)
                {
                    Debug.Log($"[BattleStormTimerManager] Temps restant: {timeRemaining:F1}s");
                }
                
                // Mettre à jour les intervalles de spawn si le scaling est activé
                if (enableDifficultyScaling)
                {
                    float minutesElapsed = (timerDuration - timeRemaining) / 60f;
                    float leakReduction = minutesElapsed * spawnIntervalReductionPerMinute;
                    float fireReduction = minutesElapsed * spawnIntervalReductionPerMinute;
                    
                    currentLeakInterval = Mathf.Max(minSpawnInterval, leakSpawnInterval - leakReduction);
                    currentFireInterval = Mathf.Max(minSpawnInterval, fireSpawnInterval - fireReduction);
                }
                
                // Vérifier la défaite
                CheckDefeatConditions();
                
                // Vérifier la victoire (si le timer arrive à 0)
                if (timeRemaining <= 0f && !gameEnded)
                {
                    if (debugMode)
                        Debug.Log("[BattleStormTimerManager] Timer arrivé à 0 ! Déclenchement de la victoire...");
                    TriggerVictory();
                    yield break; // Sortir de la coroutine
                }
            }
        }
        
        // Si on sort de la boucle et que le timer est à 0 ou moins, déclencher la victoire
        if (isTimerRunning && timeRemaining <= 0f && !gameEnded)
        {
            if (debugMode)
                Debug.Log("[BattleStormTimerManager] Timer terminé en dehors de la boucle. Déclenchement de la victoire...");
            TriggerVictory();
        }
    }
    
    private IEnumerator LeakSpawnCoroutine()
    {
        if (debugMode)
            Debug.Log("[BattleStormTimerManager] LeakSpawnCoroutine démarrée");
        
        while (isTimerRunning && !gameEnded)
        {
            yield return new WaitForSeconds(currentLeakInterval);
            
            if (isTimerRunning && !gameEnded)
            {
                if (leakSpawner != null)
                {
                    if (debugMode)
                        Debug.Log($"[BattleStormTimerManager] Tentative de spawn leak (intervalle: {currentLeakInterval}s)");
                    SpawnLeak();
                }
                else
                {
                    Debug.LogWarning("[BattleStormTimerManager] LeakSpawner est null, impossible de spawner un leak.");
                }
            }
        }
        
        if (debugMode)
            Debug.Log("[BattleStormTimerManager] LeakSpawnCoroutine terminée");
    }
    
    private IEnumerator FireSpawnCoroutine()
    {
        if (debugMode)
            Debug.Log("[BattleStormTimerManager] FireSpawnCoroutine démarrée");
        
        while (isTimerRunning && !gameEnded)
        {
            yield return new WaitForSeconds(currentFireInterval);
            
            if (isTimerRunning && !gameEnded)
            {
                if (fireSpawner != null)
                {
                    if (debugMode)
                        Debug.Log($"[BattleStormTimerManager] Tentative de spawn fire (intervalle: {currentFireInterval}s)");
                    SpawnFire();
                }
                else
                {
                    Debug.LogWarning("[BattleStormTimerManager] FireSpawner est null, impossible de spawner un fire.");
                }
            }
        }
        
        if (debugMode)
            Debug.Log("[BattleStormTimerManager] FireSpawnCoroutine terminée");
    }
    
    /// <summary>
    /// Spawne un leak en utilisant LeakSpawner.SpawnLeakAtPosition().
    /// La méthode publique du spawner gère automatiquement la recherche de zone et le placement.
    /// </summary>
    private void SpawnLeak()
    {
        if (leakSpawner == null)
        {
            if (debugMode)
                Debug.LogWarning("[BattleStormTimerManager] LeakSpawner est null, impossible de spawner un leak.");
            return;
        }
        
        // Obtenir une position de spawn aléatoire
        Vector3 spawnPosition = GetRandomSpawnPosition();
        
        if (debugMode)
            Debug.Log($"[BattleStormTimerManager] Appel de LeakSpawner.SpawnLeakAtPosition() avec position: {spawnPosition}");
        
        // Utiliser la méthode publique du spawner qui gère automatiquement :
        // - La recherche de la zone la plus proche
        // - La vérification que la zone est libre
        // - Le placement optimal dans la zone
        try
        {
            leakSpawner.SpawnLeakAtPosition(spawnPosition);
            if (debugMode)
                Debug.Log($"[BattleStormTimerManager] LeakSpawner.SpawnLeakAtPosition() appelé avec succès");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[BattleStormTimerManager] Erreur lors du spawn de leak: {e.Message}\n{e.StackTrace}");
        }
    }
    
    /// <summary>
    /// Spawne un fire en utilisant FireSpawner.SpawnFireAtPosition().
    /// La méthode publique du spawner gère automatiquement la recherche de zone et le placement.
    /// </summary>
    private void SpawnFire()
    {
        if (fireSpawner == null)
        {
            if (debugMode)
                Debug.LogWarning("[BattleStormTimerManager] FireSpawner est null, impossible de spawner un fire.");
            return;
        }
        
        // Obtenir une position de spawn aléatoire
        Vector3 spawnPosition = GetRandomSpawnPosition();
        
        if (debugMode)
            Debug.Log($"[BattleStormTimerManager] Appel de FireSpawner.SpawnFireAtPosition() avec position: {spawnPosition}");
        
        // Utiliser la méthode publique du spawner qui gère automatiquement :
        // - La recherche de la zone contenant la position ou la plus proche
        // - La vérification que la zone est libre
        // - Le placement optimal dans la zone
        try
        {
            fireSpawner.SpawnFireAtPosition(spawnPosition);
            if (debugMode)
                Debug.Log($"[BattleStormTimerManager] FireSpawner.SpawnFireAtPosition() appelé avec succès");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[BattleStormTimerManager] Erreur lors du spawn de fire: {e.Message}\n{e.StackTrace}");
        }
    }
    
    /// <summary>
    /// Obtient une position aléatoire pour le spawn.
    /// Utilise le transform de référence du bateau ou le transform du spawner comme point de départ.
    /// </summary>
    private Vector3 GetRandomSpawnPosition()
    {
        // Déterminer le point de référence (bateau ou spawner)
        Transform referenceTransform = boatTransform;
        
        // Si pas de transform de bateau, utiliser le transform du leakSpawner comme référence
        if (referenceTransform == null && leakSpawner != null)
        {
            referenceTransform = leakSpawner.transform;
        }
        
        // Si toujours pas de référence, utiliser le transform du fireSpawner
        if (referenceTransform == null && fireSpawner != null)
        {
            referenceTransform = fireSpawner.transform;
        }
        
        // Si aucune référence trouvée, retourner Vector3.zero
        // Les spawners géreront la recherche de zone même avec cette position
        if (referenceTransform == null)
        {
            if (debugMode)
                Debug.LogWarning("[BattleStormTimerManager] Aucune référence de transform trouvée pour le spawn. Utilisation de Vector3.zero.");
            return Vector3.zero;
        }
        
        // Générer une position aléatoire autour du point de référence
        // Utiliser un cercle 2D (X, Z) pour rester au niveau du bateau
        Vector2 randomCircle = UnityEngine.Random.insideUnitCircle * spawnRadius;
        Vector3 randomOffset = new Vector3(randomCircle.x, 0f, randomCircle.y);
        Vector3 spawnPosition = referenceTransform.position + randomOffset;
        
        return spawnPosition;
    }
    
    private void OnBoatHPChanged(BoatSide side, int currentHP)
    {
        if (side == BoatSide.Player && !gameEnded)
        {
            CheckDefeatConditions();
        }
    }
    
    private void OnBoatWaterChanged(BoatSide side, float waterAmount)
    {
        if (side == BoatSide.Player && !gameEnded)
        {
            CheckDefeatConditions();
        }
    }
    
    private void CheckDefeatConditions()
    {
        if (gameEnded || BoatStateManager.Instance == null) return;
        
        var playerBoat = BoatStateManager.Instance.GetBoat(BoatSide.Player);
        
        // Vérifier les HP
        if (playerBoat.currentHP <= minHP)
        {
            if (debugMode)
                Debug.Log($"[BattleStormTimerManager] Défaite ! HP trop bas: {playerBoat.currentHP} <= {minHP}");
            TriggerDefeat();
            return;
        }
        
        // Vérifier l'eau
        float waterPercentage = (playerBoat.waterAmount / playerBoat.maxWater) * 100f;
        if (waterPercentage >= maxWaterPercentage)
        {
            if (debugMode)
                Debug.Log($"[BattleStormTimerManager] Défaite ! Eau trop élevée: {waterPercentage:F1}% >= {maxWaterPercentage}%");
            TriggerDefeat();
            return;
        }
    }
    
    private void TriggerVictory()
    {
        if (gameEnded) return;
        
        gameEnded = true;
        StopTimer();
        
        if (debugMode)
            Debug.Log("[BattleStormTimerManager] VICTOIRE ! Le joueur a survécu à la tempête !");
        
        onVictory?.Invoke();
        OnGameVictory?.Invoke();
    }
    
    private void TriggerDefeat()
    {
        if (gameEnded) return;
        
        gameEnded = true;
        StopTimer();
        
        if (debugMode)
            Debug.Log("[BattleStormTimerManager] DÉFAITE ! Le bateau a été détruit.");
        
        onDefeat?.Invoke();
        OnGameDefeat?.Invoke();
    }
    
    /// <summary>
    /// Retourne le temps restant formaté (MM:SS).
    /// </summary>
    public string GetFormattedTimeRemaining()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        return $"{minutes:00}:{seconds:00}";
    }
    
    /// <summary>
    /// Retourne le pourcentage de progression du timer (0-1).
    /// </summary>
    public float GetTimerProgress()
    {
        if (timerDuration <= 0f) return 0f;
        return Mathf.Clamp01(timeRemaining / timerDuration);
    }
}

