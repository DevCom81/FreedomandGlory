using System.Collections;
using System.Resources;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [Header("Références spawner joueur")]
    [SerializeField] private FireSpawner playerFireSpawner; // Assignez le spawner du bateau joueur dans l’Inspector
    [SerializeField] private LeakSpawner playerLeakSpawner; // Optionnel si vous voulez afficher des fuites plus tard

    [Header("Sliders PV")]
    [SerializeField] private Slider playerHPSlider;
    [SerializeField] private Slider enemyHPSlider;

    [Header("Slider Eau Joueur")]
    [SerializeField] private Slider playerWaterSlider;
    [SerializeField] private Slider playerFireSlider;

    [Header("Text Ressources")]
    [SerializeField] private TMP_Text cannonballText;
    [SerializeField] private TMP_Text plankText;
    [SerializeField] private TMP_Text waterText;

    private BoatStateManager _boatManager;
    private ResourceManager _resourceManager;

    private Coroutine _fireRefreshRoutine;

    private void Start()
    {
        _boatManager = BoatStateManager.Instance;
        _resourceManager = ResourceManager.Instance;

        if (_boatManager != null)
        {
            var playerBoat = _boatManager.GetBoat(BoatSide.Player);
            var enemyBoat = _boatManager.GetBoat(BoatSide.Enemy);

            if (playerHPSlider != null)
            {
                playerHPSlider.minValue = 0;
                playerHPSlider.maxValue = playerBoat.maxHP;
                playerHPSlider.value = playerBoat.currentHP;
            }

            if (enemyHPSlider != null)
            {
                enemyHPSlider.minValue = 0;
                enemyHPSlider.maxValue = enemyBoat.maxHP;
                enemyHPSlider.value = enemyBoat.currentHP;
            }

            if (playerWaterSlider != null)
            {
                playerWaterSlider.minValue = 0f;
                playerWaterSlider.maxValue = playerBoat.maxWater;
                playerWaterSlider.value = playerBoat.waterAmount;
            }

            _boatManager.OnHPChanged += HandleHPChanged;
            _boatManager.OnWaterChanged += HandleWaterChanged;
        }

        InitFireSlider();

        if (_resourceManager != null)
            StartCoroutine(ResourceRefreshLoop());
        else
            UpdateResourceTexts();
    }

    private void OnDestroy()
    {
        if (_boatManager != null)
        {
            _boatManager.OnHPChanged -= HandleHPChanged;
            _boatManager.OnWaterChanged -= HandleWaterChanged;
        }

        if (_fireRefreshRoutine != null)
            StopCoroutine(_fireRefreshRoutine);
    }

    // ---------------- Slider PV ----------------
    private void HandleHPChanged(BoatSide side, int hp)
    {
        if (_boatManager == null) return;
        var boat = _boatManager.GetBoat(side);
        if (side == BoatSide.Player && playerHPSlider != null)
        {
            if (playerHPSlider.maxValue != boat.maxHP) playerHPSlider.maxValue = boat.maxHP;
            playerHPSlider.value = hp;
        }
        else if (side == BoatSide.Enemy && enemyHPSlider != null)
        {
            if (enemyHPSlider.maxValue != boat.maxHP) enemyHPSlider.maxValue = boat.maxHP;
            enemyHPSlider.value = hp;
        }
    }

    // Update the water slider when water amount changes
    private void HandleWaterChanged(BoatSide side, float water)
    {
        if (side != BoatSide.Player || playerWaterSlider == null || _boatManager == null) return;
        var boat = _boatManager.GetBoat(side);
        if (playerWaterSlider.maxValue != boat.maxWater) playerWaterSlider.maxValue = boat.maxWater;
        playerWaterSlider.value = water;
    }

    // ---------------- Text Ressources ----------------
    private IEnumerator ResourceRefreshLoop()
    {
        while (true)
        {
            UpdateResourceTexts();
            yield return new WaitForSeconds(0.5f);
        }
    }

    // Update the resource texts with current amounts
    private void UpdateResourceTexts()
    {
        if (_resourceManager == null) return;

        if (cannonballText != null)
            cannonballText.text = _resourceManager.boatCannonballs.ToString();
        if (plankText != null)
            plankText.text = _resourceManager.boatPlanks.ToString();
        if (waterText != null)
            waterText.text = _resourceManager.boatWaterBuckets.ToString();
    }

    // ---------------- Slider Feu ----------------

    private void InitFireSlider()
    {
        if (playerFireSlider == null) return;

        playerFireSlider.minValue = 0;
        UpdateFireSliderMax();

        _fireRefreshRoutine = StartCoroutine(FireSliderRefreshLoop());
    }

    // Loop for refreshing the fire slider value periodically
    private IEnumerator FireSliderRefreshLoop()
    {
        while (true)
        {
            RefreshFireSliderValue();
            yield return new WaitForSeconds(0.5f);
        }
    }

    private void UpdateFireSliderMax()
    {
        if (playerFireSlider == null) return;

        // Utilise le spawner du joueur (assigné dans l’Inspector)
        var spawner = playerFireSpawner;
        if (spawner == null)
        {
            playerFireSlider.maxValue = 0;
            return;
        }

        int zoneCount = spawner.GetTotalZoneCount();
        playerFireSlider.maxValue = zoneCount * 5;
        if (playerFireSlider.value > playerFireSlider.maxValue)
            playerFireSlider.value = playerFireSlider.maxValue;
    }

    // Refresh the fire slider value based on active fires' tiers
    private void RefreshFireSliderValue()
    {
        if (playerFireSlider == null) return;

        UpdateFireSliderMax();

        var spawner = playerFireSpawner;
        if (spawner == null)
        {
            playerFireSlider.value = 0;
            return;
        }

        int totalTierSum = spawner.GetActiveFireTierSum();
        playerFireSlider.value = totalTierSum;
    }
}