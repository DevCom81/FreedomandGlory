using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(ClickableObject))]
public class Fire : MonoBehaviour
{
    [Header("Tiers")]
    [SerializeField] private int currentTier = 1;          // 1 à 5
    [SerializeField] private float upgradeDelayMin = 5f;
    [SerializeField] private float upgradeDelayMax = 10f;

    [Header("Sous-feux (instances de Fire)")]
    [Tooltip("Rayon de placement des sous-feux autour du feu parent.")]
    [SerializeField] private float subFireRadius = 0.6f;
    [Tooltip("Décalage vertical (évite de clipper dans le sol).")]
    [SerializeField] private float subFireHeightOffset = 0.0f;
    [Tooltip("Seul le feu parent crée des sous-feux. Les sous-feux ne créent pas d'autres sous-feux.")]
    [SerializeField] private bool spawnSubFires = true;

    [Header("Propagation")]
    [Tooltip("Chance (0-1) de tenter une propagation à tier 5.")]
    [SerializeField] private float spreadChanceAtTier5 = 0.4f;

    [Header("VFX Prefabs par Tier")]
    [Tooltip("Prefab utilisé aux tiers 1 et 2.")]
    [SerializeField] private GameObject vfxTierLowPrefab;
    [Tooltip("Prefab utilisé aux tiers 3 et 4.")]
    [SerializeField] private GameObject vfxTierMidPrefab;
    [Tooltip("Prefab utilisé au tier 5.")]
    [SerializeField] private GameObject vfxTierHighPrefab;
    [Tooltip("Point d'attache")]
    [SerializeField] private Transform vfxAnchor;

    private GameObject _currentVfxInstance;

    private Coroutine _upgradeRoutine;
    private ClickableObject _clickable;

    private Fire _root;
    private readonly List<Fire> _children = new List<Fire>();
    private bool IsRoot => _root == this || _root == null;

    public int CurrentTier => currentTier;

    private void Awake()
    {
        // Setup ClickableObject
        _clickable = GetComponent<ClickableObject>();
        if (_clickable != null)
        {
            _clickable.action = ObjectAction.ExtinguishFire;
        }

        if (_root == null) _root = this;

        // Initialisation visuelle
        UpdateVisualForTier();
    }

    private void OnEnable()
    {
        // Start tier upgrade cycle if root
        StartTierCycle();
    }

    private void OnDisable()
    {
        // Stop upgrade routine
        if (_upgradeRoutine != null) StopCoroutine(_upgradeRoutine);
        _upgradeRoutine = null;
    }

    private void OnDestroy()
    {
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
            float wait = Random.Range(upgradeDelayMin, upgradeDelayMax);
            yield return new WaitForSeconds(wait);
            UpgradeTier();
        }
        _upgradeRoutine = null;
    }

    // Upgrades the fire to the next tier
    private void UpgradeTier()
    {
        if (currentTier >= 5) return;

        currentTier++;
        Debug.Log($"Feu monté au tier {currentTier}");

        UpdateVisualForTier();

        if (spawnSubFires)
        {
            SpawnSubFireAdjacent();
        }

        if (currentTier == 5)
        {
            TrySpread();
        }
    }

    // Spawns a sub-fire adjacent to this fire
    private void SpawnSubFireAdjacent()
    {
        Vector2 circle = Random.insideUnitCircle * subFireRadius;
        Vector3 newPos = transform.position + new Vector3(circle.x, subFireHeightOffset, circle.y);

        GameObject clone = Instantiate(gameObject, newPos, transform.rotation);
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

        spawnSubFires = false;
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

        currentTier--;
        Debug.Log($"Feu éteint d'un tier. Nouveau tier: {currentTier}");

        if (currentTier <= 0)
        {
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
}