using UnityEngine;
using System.Collections;
using UnityEngine.VFX;

[RequireComponent(typeof(TaskClickableObject))]
public class Leak : MonoBehaviour
{
    private const float INCIDENT_SPREAD_DELAY_SECONDS = 20f;
    [Header("Tiers")]
    [Tooltip("Tier actuel (1 � 3).")]
    [SerializeField] private int currentTier = 1;
    [Tooltip("Taille multipli�e par 1.5 � chaque mont�e de tier.")]
    [SerializeField] private float tierScaleMultiplier = 1.5f;
    [Tooltip("D�lai min avant mont�e au tier suivant.")]
    [SerializeField] private float upgradeDelayMin = 5f;
    [Tooltip("D�lai max avant mont�e au tier suivant.")]
    [SerializeField] private float upgradeDelayMax = 10f;

    [Header("D�bit d'eau")]
    [Tooltip("D�bit d'eau (unit�s/seconde) au tier 1.")]
    [SerializeField] private float baseWaterRate = 2f;
    [Tooltip("Augmentation fixe (+1) par tier suppl�mentaire")]
    [SerializeField] private float additionalWaterPerTier = 1f;

    [Header("Upgrade Burst VFX")]
    [SerializeField] private GameObject upgradeBurstPrefab;
    [SerializeField] private float upgradeBurstDuration = 2f;
    [SerializeField] private Transform vfxAnchor;

    private Coroutine _upgradeRoutine;
    private BoatSide _side = BoatSide.Player;
    private LeakSpawner _spawner;

    public int CurrentTier => currentTier;
    public BoatSide Side => _side;
    
    // Events for HUD notifications
    public static event System.Action<Leak> OnLeakStarted;
    public static event System.Action<Leak> OnLeakDestroyed;
    public static event System.Action<Leak, int> OnLeakTierChanged;

    private void OnEnable()
    {
        StartUpgradeCycle();
        
        // Notify that a leak incident has started
        if (currentTier > 0)
        {
            OnLeakStarted?.Invoke(this);
        }
    }

    private void OnDisable()
    {
        if (_upgradeRoutine != null) StopCoroutine(_upgradeRoutine);
    }

    private void Update()
    {
        if (BoatStateManager.Instance == null)
        {
            Debug.LogWarning($"[Leak] BoatStateManager.Instance est null ! L'eau ne peut pas être ajoutée. (Leak: {gameObject.name}, Side: {_side})");
            return;
        }

        float ratePerSecond = baseWaterRate;
        if (currentTier > 1)
            ratePerSecond += additionalWaterPerTier;

        // Ajouter de l'eau au bateau correspondant au côté
        if (ratePerSecond > 0f)
        {
            // Si _side == BoatSide.Player, l'eau est ajoutée au bateau du joueur
            // Si _side == BoatSide.Enemy, l'eau est ajoutée au bateau ennemi
            BoatStateManager.Instance.AddWater(_side, ratePerSecond * Time.deltaTime);
        }
    }

    public void Initialize(BoatSide side, LeakSpawner spawner)
    {
        _side = side;
        _spawner = spawner;

        if (currentTier > 0 && gameObject.activeInHierarchy)
        {
            OnLeakStarted?.Invoke(this);
        }
    }

    private void OnDestroy()
    {
        OnLeakDestroyed?.Invoke(this);
        _spawner?.NotifyLeakDestroyed(this);
    }

    private void StartUpgradeCycle()
    {
        if (_upgradeRoutine != null) StopCoroutine(_upgradeRoutine);
        _upgradeRoutine = StartCoroutine(UpgradeLoop());
    }

    private IEnumerator UpgradeLoop()
    {
        while (currentTier < 3)
        {
            // Design rule: incidents must always take 10 seconds before extending (tier up).
            yield return new WaitForSeconds(INCIDENT_SPREAD_DELAY_SECONDS);
            UpgradeTier();
        }
        _upgradeRoutine = null;
    }

    private void UpgradeTier()
    {
        if (currentTier >= 3) return;

        // Prevent fire escalation during tutorial
        var tm = FindAnyObjectByType<TutorialManager>();
        if (tm != null && tm.TutorialActive)
            return;

        currentTier++;
        PlayUpgradeBurst();
        transform.localScale *= tierScaleMultiplier;
        OnLeakTierChanged?.Invoke(this, currentTier);
    }

    public void Repair()
    {
        if (currentTier <= 0)
            return;

        int oldTier = currentTier;
        currentTier--;
        transform.localScale /= tierScaleMultiplier;
        
        // Notify tier change
        if (oldTier != currentTier)
        {
            OnLeakTierChanged?.Invoke(this, currentTier);
        }

        if (currentTier <= 0)
        {
            // Tutorial trigger
            if (StepTriggers.Instance != null)
                StepTriggers.Instance.OnLeakRepaired();

            Destroy(gameObject); // OnLeakDestroyed + NotifyLeakDestroyed appelés dans OnDestroy()
            return;
        }

        if (_upgradeRoutine == null && currentTier < 3)
        {
            StartUpgradeCycle();
        }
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

        foreach (var ps in burst.GetComponentsInChildren<ParticleSystem>(true))
        {
            var main = ps.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            ps.Play(true);
        }

        Destroy(burst, upgradeBurstDuration);
    }
}