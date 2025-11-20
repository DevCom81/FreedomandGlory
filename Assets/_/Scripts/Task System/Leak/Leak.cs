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

    private Coroutine _upgradeRoutine;

    public int CurrentTier => currentTier;
    private void OnEnable()
    {
        StartUpgradeCycle();
    }

    private void OnDisable()
    {
        if (_upgradeRoutine != null) StopCoroutine(_upgradeRoutine);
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
        Debug.Log($"Fuite montée au tier {currentTier}");
    }

    public void Repair()
    {
        if (currentTier <= 0)
            return;

        currentTier--;
        transform.localScale /= tierScaleMultiplier;

        Debug.Log($"Réparation fuite: tier restant {currentTier}");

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