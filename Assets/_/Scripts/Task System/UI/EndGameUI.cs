using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Fight
{
    public class EndGameUI : MonoBehaviour
    {
        [field: SerializeField] public GameObject WinGamePanel { get; private set; }
        [field: SerializeField] public GameObject LoseGamePanel { get; private set; }
        [field: SerializeField] public Button[] ContinueButton { get; private set; }
        [SerializeField] private Inventory playerInventory;

        [Header("Victory Rewards")]
        [SerializeField] private SO_TreasureDatabase treasureDatabase;
        [SerializeField] private Transform treasureContent;
        [SerializeField] private GameObject treasureItemPrefab;

        [SerializeField] private int minTreasure = 3;
        [SerializeField] private int maxTreasure = 6;

        [SerializeField] private TextMeshProUGUI plankRewardText;
        [SerializeField] private TextMeshProUGUI cannonballRewardText;
        [SerializeField] private TextMeshProUGUI goldRewardText;

        [Header("Crew XP Settings")]
        [SerializeField] private Transform crewXPContent;
        [SerializeField] private GameObject crewXPItemPrefab;
        [SerializeField] private int minXP = 10;
        [SerializeField] private int maxXP = 35;

        private ResourceManager _resourceManager;

        private bool _gameEnded = false;

        [field: SerializeField] public SO_BattleResult BattleResult { get; private set; }

        private void Start()
        {
            // S'abonner aux événements de BoatStateManager
            if (BoatStateManager.Instance != null)
            {
                BoatStateManager.Instance.OnHPChanged += OnHPChanged;
                BoatStateManager.Instance.OnWaterChanged += OnWaterChanged;
            }
            else
            {
                Debug.LogWarning("[EndGameUI] BoatStateManager.Instance est null ! La détection de fin de jeu ne fonctionnera pas.");
            }

            WinGamePanel.SetActive(false);
            LoseGamePanel.SetActive(false);
            _gameEnded = false;

            if (ContinueButton != null)
            {
                foreach (var button in ContinueButton)
                {
                    button.onClick.AddListener(OnContinueClicked);
                }
            }

            _resourceManager = ResourceManager.Instance;

            // S'abonner aux événements de BattleStormTimerManager pour la victoire/défaite par timer
            BattleStormTimerManager.OnGameVictory += OnTimerVictory;
            BattleStormTimerManager.OnGameDefeat += OnTimerDefeat;

            // Vérifier immédiatement si un bateau est déjà détruit (HP = 0 ou inondation pleine)
            CheckBoatStatus(BoatSide.Player);
            CheckBoatStatus(BoatSide.Enemy);
        }

        private void OnHPChanged(BoatSide side, int newHP)
        {
            // Vérifier si les HP sont à 0
            var boat = BoatStateManager.Instance.GetBoat(side);
            if (boat.currentHP <= 0)
            {
                OnBoatDestroyed(side);
            }
        }

        private void OnWaterChanged(BoatSide side, float newWater)
        {
            // Vérifier si l'inondation est pleine
            var boat = BoatStateManager.Instance.GetBoat(side);
            if (boat.waterAmount >= boat.maxWater)
            {
                OnBoatDestroyed(side);
            }
        }

        private void CheckBoatStatus(BoatSide side)
        {
            if (BoatStateManager.Instance == null) return;

            var boat = BoatStateManager.Instance.GetBoat(side);

            // Vérifier si les HP sont à 0
            if (boat.currentHP <= 0)
            {
                OnBoatDestroyed(side);
                return;
            }

            // Vérifier si l'inondation est pleine
            if (boat.waterAmount >= boat.maxWater)
            {
                OnBoatDestroyed(side);
                return;
            }
        }

        private void OnBoatDestroyed(BoatSide side)
        {
            if (_gameEnded) return; // Évite les appels multiples

            _gameEnded = true;

            if (side == BoatSide.Player)
            {
                LoseGamePanel.SetActive(true);
                Time.timeScale = 0.0f;
                BattleResult.Result = EBattleResult.DEFEAT;
            }
            else if (side == BoatSide.Enemy)
            {
                WinGamePanel.SetActive(true);
                Time.timeScale = 0.0f;
                BattleResult.Result = EBattleResult.VICTORY;

                GenerateVictoryTreasures();
                GenerateVictoryResource();
                GrantCrewExperience();
                GenerateCrewXPUI();
            }
        }

        private void OnContinueClicked()
        {
            if (_gameEnded)
            {
                Time.timeScale = 1.0f;
                SceneLoader.Load(SceneLoader.Scene.Narration); // Scene Dialogue
            }
        }

        /// <summary>
        /// Appelé quand le joueur gagne via le timer (survit à la tempête).
        /// </summary>
        private void OnTimerVictory()
        {
            if (_gameEnded) return;

            _gameEnded = true;
            WinGamePanel.SetActive(true);
            Time.timeScale = 0.0f;

            if (BattleResult != null)
            {
                BattleResult.Result = EBattleResult.VICTORY;
            }

            GenerateVictoryTreasures();
            GenerateVictoryResource();
            GrantCrewExperience();
            GenerateCrewXPUI();

            Debug.Log("[EndGameUI] Victoire ! Le joueur a survécu à la tempête.");
        }

        /// <summary>
        /// Appelé quand le joueur perd via le timer (bateau détruit pendant la tempête).
        /// </summary>
        private void OnTimerDefeat()
        {
            if (_gameEnded) return;

            _gameEnded = true;
            LoseGamePanel.SetActive(true);
            Time.timeScale = 0.0f;

            if (BattleResult != null)
            {
                BattleResult.Result = EBattleResult.DEFEAT;
            }

            Debug.Log("[EndGameUI] Défaite ! Le bateau a été détruit pendant la tempête.");
        }

        private void OnDestroy()
        {
            // Se désabonner des événements
            if (BoatStateManager.Instance != null)
            {
                BoatStateManager.Instance.OnHPChanged -= OnHPChanged;
                BoatStateManager.Instance.OnWaterChanged -= OnWaterChanged;
            }

            // Se désabonner des événements de BattleStormTimerManager
            BattleStormTimerManager.OnGameVictory -= OnTimerVictory;
            BattleStormTimerManager.OnGameDefeat -= OnTimerDefeat;

            if (ContinueButton != null)
            {
                foreach (var button in ContinueButton)
                {
                    button.onClick.RemoveListener(OnContinueClicked);
                }
            }
        }

        private void GenerateVictoryTreasures()
        {
            foreach (Transform child in treasureContent)
                Destroy(child.gameObject);

            int count = Random.Range(minTreasure, maxTreasure + 1);

            for (int i = 0; i < count; i++)
            {
                SO_Treasure treasure = treasureDatabase.GetRandomTreasure();
                if (treasure == null) continue;

                GameObject go = Instantiate(treasureItemPrefab, treasureContent);
                TreasureItemUI ui = go.GetComponent<TreasureItemUI>();
                ui.Init(treasure);

                InventoryManager.Instance.AddItem(treasure.id);
            }
        }

        private void GenerateVictoryResource()
        {
            int planksAmount = Random.Range(10, 20);
            int cannonballsAmount = Random.Range(10, 20);

            _resourceManager.AddResource(ResourceType.Plank, planksAmount);
            _resourceManager.AddResource(ResourceType.Cannonball, cannonballsAmount);

            int moneyAmount = Random.Range(50, 100);
            Money.AddMoney(moneyAmount);

            if (plankRewardText != null)
                plankRewardText.text = planksAmount.ToString();

            if (cannonballRewardText != null)
                cannonballRewardText.text = cannonballsAmount.ToString();

            if (goldRewardText != null)
                goldRewardText.text = moneyAmount.ToString();

            Debug.Log($"Récompenses : +{planksAmount} planches, +{cannonballsAmount} boulets, +{moneyAmount} or.");
        }

        private void GrantCrewExperience()
        {
            foreach (var crewStats in CrewManagerSelection.Instance.selectedCrew)
            {
                if (crewStats == null) continue;

                Levels levels = StatsManager.GetLevels(crewStats.character);

                foreach (var entry in crewStats.statEntries)
                {
                    int xp = Random.Range(minXP, maxXP + 1);
                    levels.AddExperience(entry.type, xp);
                }
            }
        }

        private void GenerateCrewXPUI()
        {
            foreach (Transform child in crewXPContent)
                Destroy(child.gameObject);

            foreach (var crewStats in CrewManagerSelection.Instance.selectedCrew)
            {
                if (crewStats == null) continue;

                var statEntry = crewStats.statEntries[0];
                int xpGained = Random.Range(minXP, maxXP + 1);

                GameObject go = Instantiate(crewXPItemPrefab, crewXPContent);
                CrewXPItemUI ui = go.GetComponent<CrewXPItemUI>();
                ui.Init(crewStats, statEntry.type, xpGained);
            }
        }
    }
}