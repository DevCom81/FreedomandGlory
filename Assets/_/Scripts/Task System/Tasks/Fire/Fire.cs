using UnityEngine;
using System.Collections;
using UnityEngine.VFX;
using System.Collections.Generic;

[RequireComponent(typeof(TaskClickableObject))]
public class Fire : MonoBehaviour
{
    private const float INCIDENT_SPREAD_DELAY_SECONDS = 10f;
    [Header("Tiers")]
    [SerializeField] private int currentTier = 1;          // 1 � 5
    [SerializeField] private float upgradeDelayMin = 5f;
    [SerializeField] private float upgradeDelayMax = 10f;

    [Header("Sous-feux (instances de Fire)")]
    [Tooltip("Rayon de placement des sous-feux autour du feu parent.")]
    [SerializeField] private float subFireRadius = 0.6f;
    [Tooltip("D�calage vertical (�vite de clipper dans le sol).")]
    [SerializeField] private float subFireHeightOffset = 0.0f;

    [Header("Propagation")]
    [Tooltip("Chance (0-1) de tenter une propagation � tier 5.")]
    [SerializeField] private float spreadChanceAtTier5 = 0.4f;

    [Header("VFX Prefabs par Tier")]
    [Tooltip("Prefab utilis� aux tiers 1 et 2.")]
    [SerializeField] private GameObject vfxTierLowPrefab;
    [Tooltip("Prefab utilis� aux tiers 3 et 4.")]
    [SerializeField] private GameObject vfxTierMidPrefab;
    [Tooltip("Prefab utilis� au tier 5.")]
    [SerializeField] private GameObject vfxTierHighPrefab;
    [Tooltip("Point d'attache")]
    [SerializeField] private Transform vfxAnchor;

    [Header("Upgrade Burst VFX")]
    [SerializeField] private GameObject upgradeBurstPrefab;
    [SerializeField] private float upgradeBurstDuration = 2f;

    private GameObject _currentVfxInstance;

    private Coroutine _upgradeRoutine;
    private TaskClickableObject _clickable;

    private Fire _root;
    private readonly List<Fire> _children = new List<Fire>();
    private bool IsRoot => _root == this || _root == null;

    public int CurrentTier => currentTier;
    
    [Header("Dégâts")]
    [Tooltip("Dégâts par seconde au tier 1.")]
    [SerializeField] private float baseDamagePerSecond = 0.5f;
    [Tooltip("Augmentation des dégâts par tier supplémentaire.")]
    [SerializeField] private float additionalDamagePerTier = 0.5f;
    
    private BoatSide _side = BoatSide.Player;
    public BoatSide Side => _side;
    
    // Events for HUD notifications
    public static event System.Action<Fire> OnFireStarted;
    public static event System.Action<Fire> OnFireDestroyed;
    public static event System.Action<Fire, int> OnFireTierChanged;

    private void Awake()
    {
        // Setup ClickableObject
        _clickable = GetComponent<TaskClickableObject>();

        if (_root == null) _root = this;

        // Initialisation visuelle
        UpdateVisualForTier();
    }

    private void OnEnable()
    {
        // Start tier upgrade cycle if root
        StartTierCycle();
        
        // Notify that a fire incident has started
        if (IsRoot && currentTier > 0)
        {
            OnFireStarted?.Invoke(this);
        }
    }
    
    private void Update()
    {
        if (BoatStateManager.Instance == null)
        {
            Debug.LogWarning($"[Fire] BoatStateManager.Instance est null ! Les dégâts ne peuvent pas être appliqués. (Fire: {gameObject.name}, Side: {_side})");
            return;
        }
        
        if (!IsRoot) return; // Seul le feu racine applique des dégâts pour éviter les doublons

        // Calculer les dégâts par seconde en fonction du tier
        float damagePerSecond = baseDamagePerSecond;
        if (currentTier > 1)
        {
            damagePerSecond += additionalDamagePerTier * (currentTier - 1);
        }
        
        // Ajouter les dégâts des enfants (chaque enfant ajoute aussi des dégâts)
        foreach (var child in _children)
        {
            if (child != null && child.currentTier > 0)
            {
                float childDamage = baseDamagePerSecond;
                if (child.currentTier > 1)
                {
                    childDamage += additionalDamagePerTier * (child.currentTier - 1);
                }
                damagePerSecond += childDamage;
            }
        }

        // Appliquer les dégâts au bateau correspondant au côté
        if (damagePerSecond > 0f)
        {
            float damageThisFrame = damagePerSecond * Time.deltaTime;
            int damageAmount = Mathf.RoundToInt(damageThisFrame);
            if (damageAmount > 0)
            {
                // Appliquer les dégâts au bateau du côté spécifié (_side)
                // Si _side == BoatSide.Player, les dégâts sont appliqués au bateau du joueur
                // Si _side == BoatSide.Enemy, les dégâts sont appliqués au bateau ennemi
                BoatStateManager.Instance.Damage(_side, damageAmount);
            }
        }
    }
    
    public void Initialize(BoatSide side)
    {
        _side = side;
        
        // Notify that a fire incident has started when initialized
        if (IsRoot && currentTier > 0 && gameObject.activeInHierarchy)
        {
            OnFireStarted?.Invoke(this);
        }
    }

    private void OnDisable()
    {
        // Stop upgrade routine
        if (_upgradeRoutine != null) StopCoroutine(_upgradeRoutine);
        _upgradeRoutine = null;
    }

    private void OnDestroy()
    {
        // Notify that fire is destroyed before destroying
        if (IsRoot)
        {
            OnFireDestroyed?.Invoke(this);
        }
        
        if (FireSpawner.Instance != null)
            FireSpawner.Instance.NotifyFireDestroyed(this);
    }

    // Starts the tier upgrade cycle if this fire is the root fire
    private void StartTierCycle()
    {
        if (_upgradeRoutine != null) StopCoroutine(_upgradeRoutine);

        if (!IsRoot)
        {
            _upgradeRoutine = null;
            return;
        }

        _upgradeRoutine = StartCoroutine(TierLoop());
    }

    // Coroutine that handles tier upgrades over time
    private IEnumerator TierLoop()
    {
        while (currentTier < 5)
        {
            // Design rule: incidents must always take 10 seconds before extending (tier up).
            yield return new WaitForSeconds(INCIDENT_SPREAD_DELAY_SECONDS);
            UpgradeTier();
        }
        _upgradeRoutine = null;
    }

    // Upgrades the fire to the next tier
    private void UpgradeTier()
    {
        if (currentTier >= 5) return;

        // Prevent fire escalation during tutorial
        var tm = FindAnyObjectByType<TutorialManager>();
        if (tm != null && tm.TutorialActive)
            return;

        currentTier++;
        PlayUpgradeBurst();

        // Notify tier change
        if (IsRoot)
        {
            OnFireTierChanged?.Invoke(this, currentTier);
        }

        UpdateVisualForTier();

        if (currentTier == 5)
        {
            // Design rule: even at max tier, spreading happens after a fixed delay.
            StartCoroutine(DelayedSpread());
        }
    }

    private IEnumerator DelayedSpread()
    {
        yield return new WaitForSeconds(INCIDENT_SPREAD_DELAY_SECONDS);
        TrySpread();
    }

    // Spawns a sub-fire adjacent to this fire
    private void SpawnSubFireAdjacent()
    {
        Vector2 circle = Random.insideUnitCircle * subFireRadius;
        Vector3 newPos = transform.position + new Vector3(circle.x, subFireHeightOffset, circle.y);

        GameObject clone = Instantiate(gameObject, newPos, transform.rotation);

        if (transform.parent != null)
        {
            clone.transform.SetParent(transform.parent, true);
        }

        var fire = clone.GetComponent<Fire>();
        if (fire != null)
        {
            fire.InitAsChildFire(this);
            _children.Add(fire);
        }
    }

    // Initializes this fire as a child fire of the given root fire
    public void InitAsChildFire()
    {
        InitAsChildFire(this);
    }

    // Initializes this fire as a child fire of the specified root fire
    public void InitAsChildFire(Fire root)
    {
        if (_upgradeRoutine != null)
        {
            StopCoroutine(_upgradeRoutine);
            _upgradeRoutine = null;
        }

        currentTier = 1;

        _root = root != null ? root : this;

        UpdateVisualForTier();
    }

    // Attempts to spread the fire if at tier 5
    private void TrySpread()
    {
        if (FireSpawner.Instance == null) return;
        if (Random.value <= spreadChanceAtTier5)
        {
            FireSpawner.Instance.TrySpreadFromFire(this);
        }
    }

    // Extinguishes one tier of the fire
    public void ExtinguishOneTier()
    {
        if (!IsRoot && _root != null && _root != this)
        {
            _root.ExtinguishOneTier();
            return;
        }

        if (currentTier <= 0) return;

        int oldTier = currentTier;
        currentTier--;

        // Notify tier change
        if (IsRoot && oldTier != currentTier)
        {
            OnFireTierChanged?.Invoke(this, currentTier);
        }

        if (currentTier <= 0)
        {
            // Notify that fire is destroyed before destroying
            if (IsRoot)
            {
                OnFireDestroyed?.Invoke(this);
                
                // Tutorial trigger
                if (StepTriggers.Instance != null)
                {
                    StepTriggers.Instance.OnFireExtinguished();
                }
            }
            DestroyAllChildren();
            Destroy(gameObject);
            return;
        }

        RemoveOneChildVisual();
        UpdateVisualForTier();

        if (_upgradeRoutine == null && currentTier < 5)
        {
            StartTierCycle();
        }
    }

    // Removes one child fire visual without destroying the child fire logic
    private void RemoveOneChildVisual()
    {
        for (int i = _children.Count - 1; i >= 0; i--)
        {
            if (_children[i] == null) _children.RemoveAt(i);
        }

        if (_children.Count > 0)
        {
            var last = _children[_children.Count - 1];
            _children.RemoveAt(_children.Count - 1);
            if (last != null) Destroy(last.gameObject);
        }
    }

    // Destroys all child fires
    private void DestroyAllChildren()
    {
        for (int i = _children.Count - 1; i >= 0; i--)
        {
            var f = _children[i];
            if (f != null) Destroy(f.gameObject);
        }
        _children.Clear();
    }

    // Gets the appropriate VFX prefab for the given tier
    private GameObject GetPrefabForTier(int tier)
    {
        if (tier <= 2) return vfxTierLowPrefab;
        if (tier <= 4) return vfxTierMidPrefab;
        return vfxTierHighPrefab;
    }

    // Updates the visual effect based on the current tier
    private void UpdateVisualForTier()
    {
        if (_currentVfxInstance != null)
        {
            Destroy(_currentVfxInstance);
            _currentVfxInstance = null;
        }

        if (currentTier <= 0)
        {
            return;
        }

        GameObject prefab = GetPrefabForTier(currentTier);
        if (prefab == null)
        {
            return;
        }

        Transform anchor = vfxAnchor != null ? vfxAnchor : transform;
        _currentVfxInstance = Instantiate(prefab, anchor);
        _currentVfxInstance.transform.localRotation = Quaternion.identity;
        _currentVfxInstance.transform.localScale = Vector3.one;
    }

    private void PlayUpgradeBurst()
    {
        if (!upgradeBurstPrefab) return;

        Transform anchor = vfxAnchor != null ? vfxAnchor : transform;

        Vector3 pos = anchor.position;
        Quaternion rot = anchor.rotation;

        Transform parent = anchor.gameObject.activeInHierarchy ? anchor : null;

        GameObject burst = Instantiate(upgradeBurstPrefab, pos, rot, parent);

        if (parent != null)
        {
            burst.transform.localPosition = Vector3.zero;
            burst.transform.localRotation = Quaternion.identity;
            burst.transform.localScale = Vector3.one;
        }

        foreach (var vfx in burst.GetComponentsInChildren<VisualEffect>(true))
        {
            vfx.Reinit();
            vfx.Play();
        }

        Destroy(burst, upgradeBurstDuration);
    }
}