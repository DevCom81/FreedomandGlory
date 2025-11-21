using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [Header("Sliders PV")]
    [SerializeField] private Slider playerHPSlider;
    [SerializeField] private Slider enemyHPSlider;

    [Header("Slider Eau Joueur")]
    [SerializeField] private Slider playerWaterSlider;

    [Header("Text Ressources")]
    [SerializeField] private TMP_Text cannonballText;
    [SerializeField] private TMP_Text plankText;

    private BoatStateManager _boatManager;
    private ResourceManager _resourceManager;

    private void Start()
    {
        _boatManager = BoatStateManager.Instance;
        _resourceManager = ResourceManager.Instance;

        if (_boatManager != null)
        {
            // Init sliders avec valeurs actuelles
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
    }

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

    private void HandleWaterChanged(BoatSide side, float water)
    {
        if (side != BoatSide.Player || playerWaterSlider == null || _boatManager == null) return;
        var boat = _boatManager.GetBoat(BoatSide.Player);
        if (playerWaterSlider.maxValue != boat.maxWater) playerWaterSlider.maxValue = boat.maxWater;
        playerWaterSlider.value = water;
    }

    private IEnumerator ResourceRefreshLoop()
    {
        var wait = new WaitForSeconds(0.25f);
        while (true)
        {
            UpdateResourceTexts();
            yield return wait;
        }
    }

    private void UpdateResourceTexts()
    {
        if (_resourceManager == null) return;
        if (cannonballText != null) cannonballText.text = $"{_resourceManager.boatCannonballs}";
        if (plankText != null) plankText.text = $"{_resourceManager.boatPlanks}";
    }
}
