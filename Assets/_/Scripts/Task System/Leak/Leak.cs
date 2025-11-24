using UnityEngine;
using System.Collections;

[RequireComponent(typeof(TaskClickableObject))]
public class Leak : MonoBehaviour
{
    [Header("Tiers")]
    [Tooltip("Tier actuel (1 à 3).")]
    [SerializeField] private int currentTier = 1;
    [Tooltip("Taille multipliée par 1.5 à chaque montée de tier.")]
    [SerializeField] private float tierScaleMultiplier = 1.5f;
    [Tooltip("Délai min avant montée au tier suivant.")]
    [SerializeField] private float upgradeDelayMin = 5f;
    [Tooltip("Délai max avant montée au tier suivant.")]
    [SerializeField] private float upgradeDelayMax = 10f;

    [Header("Débit d'eau")]
    [Tooltip("Débit d'eau (unités/seconde) au tier 1.")]
    [SerializeField] private float baseWaterRate = 2f;
    [Tooltip("Augmentation fixe (+1) par tier supplémentaire")]
    [SerializeField] private float additionalWaterPerTier = 1f;

    private Coroutine _upgradeRoutine;
    private BoatSide _side = BoatSide.Player;

    public int CurrentTier => currentTier;
    public BoatSide Side => _side;

    private void OnEnable()
    {
        StartUpgradeCycle();
    }

    private void OnDisable()
    {
        if (_upgradeRoutine != null) StopCoroutine(_upgradeRoutine);
    }

    private void Update()
    {
        if (BoatStateManager.Instance == null) return;

        float ratePerSecond = baseWaterRate;
        if (currentTier > 1)
            ratePerSecond += additionalWaterPerTier;

        if (ratePerSecond > 0f)
            BoatStateManager.Instance.AddWater(_side, ratePerSecond * Time.deltaTime);
    }

    public void Initialize(BoatSide side)
    {
        _side = side;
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
            float wait = Random.Range(upgradeDelayMin, upgradeDelayMax);
            yield return new WaitForSeconds(wait);
            UpgradeTier();
        }
        _upgradeRoutine = null;
    }

    private void UpgradeTier()
    {
        if (currentTier >= 3) return;
        currentTier++;
        transform.localScale *= tierScaleMultiplier;
    }

    public void Repair()
    {
        if (currentTier <= 0)
            return;

        currentTier--;
        transform.localScale /= tierScaleMultiplier;

        if (currentTier <= 0)
        {
            Destroy(gameObject);
            return;
        }

        if (_upgradeRoutine == null && currentTier < 3)
        {
            StartUpgradeCycle();
        }
    }
}