using System.Collections;
using UnityEngine;

public class Cannon : MonoBehaviour
{
    [Header("References")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public Transform target;

    [Header("Parametres tir")]
    public float muzzleSpeed = 25f;
    public int trajectorySteps = 40;
    public float trajectoryTimeStep = 0.05f;

    [Header("Projectile")]
    [SerializeField] private float impactRadius = 0.6f;
    [SerializeField] private float projectileLifetime = 10f;

    [Header("Miss Text")]
    [SerializeField] private FloatingCombatText floatingTextPrefab;
    [SerializeField] private Transform missTextSpawnPoint;

    [Header("Animation")]
    [SerializeField] private Animator cannonAnimator;
    [SerializeField] private string fireTrigger = "Fire";
    [SerializeField] private string reloadTrigger = "Reload";

    [Header("VFX")]
    [SerializeField] private GameObject muzzleVfxPrefab;
    [SerializeField] private float vfxAutoDestroy = 3f;

    [Header("SFX")]
    [SerializeField] private AudioClip fireSfx;
    [SerializeField] [Range(0,1)] private float fireSFXVolume;
    [SerializeField] private AudioClip explosionSfx;
    [SerializeField][Range(0, 1)] private float explosionSFXVolume;
    [SerializeField] private AudioClip woodSmashSFX;
    [SerializeField][Range(0, 1)] private float woodSmashSFXVolume;
    [SerializeField] private float explosionSFXDelay;
    [SerializeField] private AudioClip missSplashSfx;
    [SerializeField][Range(0, 1)] private float missSplashSFXVolume;

    [Header("Damage")]
    [SerializeField] private float damage = 1f;
    [SerializeField] private bool isPlayerCannon = true;
    [Tooltip("Chance qu'un tir crée un incident (feu ou fuite) sur le bateau touché")]
    [SerializeField] private float incidentChance = 0.3f;

    // Propriété publique pour accéder à isPlayerCannon depuis l'extérieur
    public bool IsPlayerCannon => isPlayerCannon;
    
    private Coroutine _vfxDisableRoutine;

    private void Awake()
    {
        if (muzzleVfxPrefab)
        {
            muzzleVfxPrefab.SetActive(false);
        }
        
        // Détecter automatiquement si c'est le canon du joueur ou de l'ennemi
        //DetectCannonSide();
    }
    
    //private void DetectCannonSide()
    //{
    //    // Chercher dans la hiérarchie des parents pour trouver un tag, layer ou nom qui indique le côté
    //    Transform current = transform;
    //    int maxDepth = 10; // Limite de profondeur pour éviter les boucles infinies
    //    int depth = 0;
        
    //    while (current != null && depth < maxDepth)
    //    {
    //        string currentName = current.name;
            
    //        // Vérifier le nom du GameObject (priorité haute)
    //        if (currentName.Contains("Enemy Ship") || currentName.Contains("EnemyShip") || currentName.Contains("Enemy"))
    //        {
    //            isPlayerCannon = false;
    //            _isPlayerCannonDetected = true;
    //            Debug.Log($"[Cannon] Côté détecté automatiquement: Enemy (via nom '{currentName}')");
    //            return;
    //        }
    //        else if (currentName.Contains("Player Ship") || currentName.Contains("PlayerShip") || currentName.Contains("Ship Player"))
    //        {
    //            isPlayerCannon = true;
    //            _isPlayerCannonDetected = true;
    //            Debug.Log($"[Cannon] Côté détecté automatiquement: Player (via nom '{currentName}')");
    //            return;
    //        }
            
    //        // Vérifier le tag
    //        if (current.CompareTag("Boat") || current.CompareTag("Enemy"))
    //        {
    //            isPlayerCannon = !current.CompareTag("Enemy");
    //            _isPlayerCannonDetected = true;
    //            Debug.Log($"[Cannon] Côté détecté automatiquement: {(isPlayerCannon ? "Player" : "Enemy")} (via tag sur {currentName})");
    //            return;
    //        }
            
    //        // Vérifier le layer
    //        if (current.gameObject.layer == LayerMask.NameToLayer("BoatPlayer"))
    //        {
    //            isPlayerCannon = true;
    //            _isPlayerCannonDetected = true;
    //            Debug.Log($"[Cannon] Côté détecté automatiquement: Player (via layer sur {currentName})");
    //            return;
    //        }
    //        else if (current.gameObject.layer == LayerMask.NameToLayer("Enemy"))
    //        {
    //            isPlayerCannon = false;
    //            _isPlayerCannonDetected = true;
    //            Debug.Log($"[Cannon] Côté détecté automatiquement: Enemy (via layer sur {currentName})");
    //            return;
    //        }
            
    //        current = current.parent;
    //        depth++;
    //    }
        
    //    // Si aucune détection automatique, utiliser la valeur par défaut
    //    if (!_isPlayerCannonDetected)
    //    {
    //        Debug.LogWarning($"[Cannon] Impossible de détecter automatiquement le côté du canon '{gameObject.name}'. " +
    //                       $"Chemin complet: {GetFullPath(transform)}. " +
    //                       $"Utilisation de la valeur par défaut: {(isPlayerCannon ? "Player" : "Enemy")}. " +
    //                       $"Configurez manuellement 'isPlayerCannon' dans l'inspecteur si nécessaire.");
    //    }
    //}
    
    //private string GetFullPath(Transform t)
    //{
    //    string path = t.name;
    //    while (t.parent != null)
    //    {
    //        t = t.parent;
    //        path = t.name + "/" + path;
    //    }
    //    return path;
    //}

    // Method to fire the cannon
    public void Fire()
    {
        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = projectile.AddComponent<Rigidbody>();
        }

        Cannonball cannonball = projectile.GetComponent<Cannonball>();
        if (!cannonball)
            Debug.LogError("Projectile does not contain component cannonball");
        
        cannonball.target = target;
        cannonball.hitRadius = impactRadius;
        cannonball.maxLifetime = projectileLifetime;
        cannonball.isPlayerCannonball = isPlayerCannon;

        Vector3 velocity;
        // Calculate the initial velocity needed to hit the target
        if (target)
        {
            if (!TryComputeBallisticVelocity(firePoint.position, target.position, muzzleSpeed, Physics.gravity.y, out velocity))
            {
                velocity = (firePoint.forward + Vector3.up * 0.1f).normalized * muzzleSpeed;
            }
        }
        else
        {
            velocity = (Quaternion.AngleAxis(45f, firePoint.right) * firePoint.forward).normalized * muzzleSpeed;
        }

        rb.velocity = velocity;

        PlayShotSFX();
        PlayMuzzleVFX();
        PlayFireAnimation();

        ApplyDamage();
        cannonball.shotDodged = _lastShotDodged;

        if (_lastShotDodged)
        {

            if (floatingTextPrefab != null)
            {
                Vector3 pos = missTextSpawnPoint ? missTextSpawnPoint.position : firePoint.position;
                var txt = Instantiate(floatingTextPrefab, pos, Quaternion.identity);
                txt.Play("MISS");
            }

            PlayMissSFX();
        }
        else
        {
            PlayHitSFX();
        }

        // Tutorial trigger
        if (isPlayerCannon && StepTriggers.Instance != null)
        {
            TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
            if (tutorialManager == null || !tutorialManager.TutorialActive || !tutorialManager.ShouldBlockAction("FireCannon"))
            {
                StepTriggers.Instance.OnCannonFired();
            }
        }
    }

    private bool _lastShotDodged = false;

    private void ApplyDamage()
    {
        _lastShotDodged = false;

        if (!BoatStateManager.Instance)
        {
            Debug.LogWarning("[Cannon] BoatStateManager.Instance est null ! Les dégâts ne peuvent pas être appliqués.");
            return;
        }

        // Boat being targeted by this cannon
        BoatSide targetSide = isPlayerCannon ? BoatSide.Enemy : BoatSide.Player;

        // Roll dodge BEFORE damage
        if (BoatStateManager.Instance.RollDodge(targetSide))
        {
            _lastShotDodged = true;
            float chance = BoatStateManager.Instance.GetDodgeChance(targetSide);
            return;
        }

        int damageAmount = Mathf.RoundToInt(damage);
        damageAmount = Mathf.RoundToInt(BoatStateManager.Instance.ApplyCannonDamageStats(
            isPlayerCannon ? BoatSide.Player : BoatSide.Enemy,
            damageAmount
        ));

        BoatStateManager.Instance.Damage(targetSide, damageAmount);
    }

    //private void CreateIncidents()
    //{
    //    // Déterminer le côté touché
    //    BoatSide targetSide = isPlayerCannon ? BoatSide.Enemy : BoatSide.Player;
        
    //    float roll = Random.Range(0f, 1f);
    //    Debug.Log($"[Cannon] Roll pour probabilité d'incident: {roll} (seuil: {incidentChance})");
        
    //    if (roll > incidentChance)
    //    {
    //        Debug.Log($"[Cannon] Pas d'incident cette fois (probabilité: {incidentChance}, roll: {roll})");
    //        return;
    //    }
        
    //    // Choisir aléatoirement entre feu et fuite
    //    bool createFire = Random.Range(0f, 1f) < 0.5f;
    //    Debug.Log($"[Cannon] Type d'incident choisi: {(createFire ? "Feu" : "Fuite")}");
        
    //    // Trouver une position sur le bateau ennemi (utiliser le target ou une position aléatoire)
    //    Vector3 incidentPosition = target != null ? target.position : Vector3.zero;
        
    //    if (createFire)
    //    {
    //        // Trouver le FireSpawner correspondant au côté touché
    //        FireSpawner[] spawners = FindObjectsByType<FireSpawner>(FindObjectsSortMode.None);
    //        Debug.Log($"[Cannon] FireSpawners trouvés: {spawners.Length}");
            
    //        foreach (var s in spawners)
    //        {
    //            if (s != null)
    //            {
    //                Debug.Log($"[Cannon] FireSpawner trouvé: Side={s.Side}, TargetSide={targetSide}");
    //            }
    //        }
            
    //        FireSpawner targetSpawner = System.Array.Find(spawners, s => s != null && s.Side == targetSide);
            
    //        if (targetSpawner != null)
    //        {
    //            Debug.Log($"[Cannon] Création d'un feu sur {targetSide} à la position {incidentPosition}");
    //            targetSpawner.SpawnFireAtPosition(incidentPosition);
    //        }
    //        else
    //        {
    //            Debug.LogWarning($"[Cannon] Aucun FireSpawner trouvé pour le côté {targetSide}. Spawners disponibles: {spawners.Length}");
    //        }
    //    }
    //    else
    //    {
    //        // Trouver le LeakSpawner correspondant au côté touché
    //        LeakSpawner[] spawners = FindObjectsByType<LeakSpawner>(FindObjectsSortMode.None);
    //        Debug.Log($"[Cannon] LeakSpawners trouvés: {spawners.Length}");
            
    //        foreach (var s in spawners)
    //        {
    //            if (s != null)
    //            {
    //                Debug.Log($"[Cannon] LeakSpawner trouvé: Side={s.Side}, TargetSide={targetSide}");
    //            }
    //        }
            
    //        LeakSpawner targetSpawner = System.Array.Find(spawners, s => s != null && s.Side == targetSide);
            
    //        if (targetSpawner != null)
    //        {
    //            Debug.Log($"[Cannon] Création d'une fuite sur {targetSide} à la position {incidentPosition}");
    //            targetSpawner.SpawnLeakAtPosition(incidentPosition);
    //        }
    //        else
    //        {
    //            Debug.LogWarning($"[Cannon] Aucun LeakSpawner trouvé pour le côté {targetSide}. Spawners disponibles: {spawners.Length}");
    //        }
    //    }
    //}
    

    // Computes the initial velocity required to hit a target at a given position
    private bool TryComputeBallisticVelocity(Vector3 origin, Vector3 targetPos, float speed, float gravityY, out Vector3 result)
    {
        result = Vector3.zero;
        Vector3 diff = targetPos - origin;
        Vector3 diffXZ = new Vector3(diff.x, 0f, diff.z);
        float distXZ = diffXZ.magnitude;
        float height = diff.y;
        float g = -gravityY;

        if (distXZ < 0.01f)
            return false;

        float v2 = speed * speed;
        float insideSqrt = v2 * v2 - g * (g * distXZ * distXZ + 2f * height * v2);

        if (insideSqrt < 0f)
            return false;

        float sqrt = Mathf.Sqrt(insideSqrt);

        float tanTheta = (v2 - sqrt) / (g * distXZ);
        float theta = Mathf.Atan(tanTheta);

        float cos = Mathf.Cos(theta);
        float sin = Mathf.Sin(theta);

        Vector3 dirXZ = diffXZ.normalized;
        result = dirXZ * (speed * cos) + Vector3.up * (speed * sin);
        return true;
    }

    private void PlayFireAnimation()
    {
        if (cannonAnimator == null || string.IsNullOrEmpty(fireTrigger)) return;
        cannonAnimator.SetTrigger(fireTrigger);
    }

    public void StartReload()
    {
        if (cannonAnimator == null || string.IsNullOrEmpty(reloadTrigger)) return;
        cannonAnimator.SetTrigger(reloadTrigger);
    }

    // Plays the muzzle VFX at the fire point
    private void PlayMuzzleVFX()
    {
        if (muzzleVfxPrefab == null || firePoint == null) return;

        // If the VFX prefab is already in the scene, reuse it
        if (muzzleVfxPrefab.scene.IsValid())
        {
            muzzleVfxPrefab.transform.SetPositionAndRotation(firePoint.position, firePoint.rotation);

            if (_vfxDisableRoutine != null) StopCoroutine(_vfxDisableRoutine);

            muzzleVfxPrefab.SetActive(true);

            var systems = muzzleVfxPrefab.GetComponentsInChildren<ParticleSystem>(true);
            foreach (var ps in systems)
            {
                ps.Clear(true);
                ps.Play(true);
            }

            _vfxDisableRoutine = StartCoroutine(DisableVfxAfter(vfxAutoDestroy));
        }
        else
        {
            // Instantiate a new VFX prefab
            var go = Instantiate(muzzleVfxPrefab, firePoint.position, firePoint.rotation, transform);
            var systems = go.GetComponentsInChildren<ParticleSystem>(true);
            foreach (var ps in systems) ps.Play(true);
            Destroy(go, vfxAutoDestroy);
        }
    }

    // Coroutine to disable the VFX after a delay
    private IEnumerator DisableVfxAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (muzzleVfxPrefab != null && muzzleVfxPrefab.scene.IsValid())
        {
            muzzleVfxPrefab.SetActive(false);
        }
        _vfxDisableRoutine = null;
    }

    private void PlayShotSFX()
    {
        if (fireSfx)
            SFXManager.Instance.PlaySFX(fireSfx, firePoint, fireSFXVolume);
    }

    private void PlayHitSFX()
    {
        if (explosionSfx)
            SFXManager.Instance.PlaySFXDelayed(explosionSfx, firePoint, explosionSFXDelay, explosionSFXVolume);

        if (woodSmashSFX)
            SFXManager.Instance.PlaySFXDelayed(woodSmashSFX, firePoint, explosionSFXDelay, woodSmashSFXVolume);
    }

    private void PlayMissSFX()
    {
        if (missSplashSfx)
            SFXManager.Instance.PlaySFXDelayed(missSplashSfx, firePoint, explosionSFXDelay, missSplashSFXVolume);
    }
}
