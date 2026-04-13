using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace Fight
{
    public class EndGameUI : MonoBehaviour
    {
        [field: SerializeField] public GameObject WinGamePanel { get; private set; }
        [field: SerializeField] public GameObject LoseGamePanel { get; private set; }
        [field: SerializeField] public Button[] ContinueButton { get; private set; }
        [SerializeField] private Inventory playerInventory;

        [Header("Rewards")]
        [SerializeField] private SO_TreasureDatabase treasureDatabase;
        [SerializeField] private Transform[] treasureContent;
        [SerializeField] private GameObject treasureItemPrefab;

        [SerializeField] private int minTreasure = 3;
        [SerializeField] private int maxTreasure = 6;

        [SerializeField] private TextMeshProUGUI[] plankRewardText;
        [SerializeField] private TextMeshProUGUI[] cannonballRewardText;
        [SerializeField] private TextMeshProUGUI[] goldRewardText;

        [Header("Crew XP Settings")]
        [SerializeField] private Transform[] crewXPContent;
        [SerializeField] private GameObject crewXPItemPrefab;

        [Header("Stat Points From Battle Performance")]
        [Tooltip("XP gained per completed repair action (per tier repaired).")]
        [SerializeField] private int xpPerRepair = 12;
        [Tooltip("XP gained per completed extinguish action (per tier extinguished).")]
        [SerializeField] private int xpPerExtinguish = 12;

        [Header("Morale Settings")]
        [SerializeField] private int moraleGainOnVictory = 5;
        [SerializeField] private int moraleLossOnDefeat = 3;

        private ResourceManager _resourceManager;

        private bool _gameEnded = false;

        [field: SerializeField] public SO_BattleResult BattleResult { get; private set; }

        private float _rewardMultiplier = 1f;

        private void Start()
        {
            // New battle => reset per-battle performance counters
            BattleTaskPerformanceTracker.Reset();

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
                _rewardMultiplier = 0.5f;

                LoseGamePanel.SetActive(true);
                Time.timeScale = 0.0f;
                BattleResult.Result = EBattleResult.DEFEAT;

                ApplyCrewMorale(false);
                Object.FindObjectOfType<SaveSystem.BoatSaveAdapter>()?.RecordBattle(false);
            }
            else if (side == BoatSide.Enemy)
            {
                _rewardMultiplier = 1.0f;

                WinGamePanel.SetActive(true);
                Time.timeScale = 0.0f;
                BattleResult.Result = EBattleResult.VICTORY;

                ApplyCrewMorale(true);
                Object.FindObjectOfType<SaveSystem.BoatSaveAdapter>()?.RecordBattle(true);
            }

            GenerateVictoryTreasures();
            GenerateVictoryResource();
            GrantCrewExperience();
            GenerateCrewXPUI();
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

            Object.FindObjectOfType<SaveSystem.BoatSaveAdapter>()?.RecordBattle(true);

            GenerateVictoryTreasures();
            GenerateVictoryResource();
            GrantCrewExperience();
            GenerateCrewXPUI();
        }

        /// <summary>
        /// Appelé quand le joueur perd via le timer (bateau détruit pendant la tempête).
        /// </summary>
        private void OnTimerDefeat()
        {
            if (_gameEnded) return;

            _gameEnded = true;

            _rewardMultiplier = 0.5f;

            LoseGamePanel.SetActive(true);
            Time.timeScale = 0.0f;

            if (BattleResult != null)
            {
                BattleResult.Result = EBattleResult.DEFEAT;
            }

            Object.FindObjectOfType<SaveSystem.BoatSaveAdapter>()?.RecordBattle(false);

            GenerateVictoryTreasures();
            GenerateVictoryResource();
            GrantCrewExperience();
            GenerateCrewXPUI();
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

        private Transform GetTargetContainer(Transform[] containers, bool isVictory)
        {
            if (containers == null || containers.Length == 0) return null;

            if (containers.Length == 1) return containers[0];

            int index = isVictory ? 0 : 1;
            if (index < containers.Length) return containers[index];

            for (int i = 0; i < containers.Length; i++)
                if (containers[i] != null) return containers[i];

            return null;
        }

        private bool IsVictoryResult()
        {
            if (BattleResult != null)
                return BattleResult.Result == EBattleResult.VICTORY;

            return WinGamePanel != null && WinGamePanel.activeSelf;
        }

        private void GenerateVictoryTreasures()
        {
            if (treasureContent == null || treasureContent.Length == 0) return;

            foreach (var container in treasureContent)
            {
                if (container == null) continue;
                foreach (Transform child in container)
                    Destroy(child.gameObject);
            }

            bool isVictory = IsVictoryResult();
            Transform targetContainer = GetTargetContainer(treasureContent, isVictory);
            if (targetContainer == null) return;

            int count = Random.Range(minTreasure, maxTreasure + 1);
            count = Mathf.Max(0, Mathf.FloorToInt(count * _rewardMultiplier));

            for (int i = 0; i < count; i++)
            {
                SO_Treasure treasure = treasureDatabase.GetRandomTreasure(ItemType.Treasure);
                if (treasure == null) continue;

                GameObject go = Instantiate(treasureItemPrefab, targetContainer);
                TreasureItemUI ui = go.GetComponent<TreasureItemUI>();
                ui.Init(treasure);

                InventoryManager.Instance.AddItem(treasure.id);
            }
        }

        private void GenerateVictoryResource()
        {
            int planksAmount = Random.Range(10, 20);
            int cannonballsAmount = Random.Range(10, 20);
            int moneyAmount = Random.Range(50, 100);

            planksAmount = Mathf.FloorToInt(planksAmount * _rewardMultiplier);
            cannonballsAmount = Mathf.FloorToInt(cannonballsAmount * _rewardMultiplier);
            moneyAmount = Mathf.FloorToInt(moneyAmount * _rewardMultiplier);

            _resourceManager.AddResource(ResourceType.Plank, planksAmount);
            _resourceManager.AddResource(ResourceType.Cannonball, cannonballsAmount);

            Money.AddMoney(moneyAmount);

            if (plankRewardText != null)
            {
                for (int i = 0; i < plankRewardText.Length; i++)
                {
                    if (plankRewardText[i] != null)
                        plankRewardText[i].text = planksAmount.ToString();
                }
            }

            if (cannonballRewardText != null)
            {
                for (int i = 0; i < cannonballRewardText.Length; i++)
                {
                    if (cannonballRewardText[i] != null)
                        cannonballRewardText[i].text = cannonballsAmount.ToString();
                }
            }

            if (goldRewardText != null)
            {
                for (int i = 0; i < goldRewardText.Length; i++)
                {
                    if (goldRewardText[i] != null)
                        goldRewardText[i].text = moneyAmount.ToString();
                }
            }
        }

        private void GrantCrewExperience()
        {
            // Progression is based on actions performed during the battle (not automatic point distribution).
            foreach (var kvp in BattleTaskPerformanceTracker.Repairs)
            {
                var crew = kvp.Key;
                if (crew == null) continue;
                if (crew.TeamAffiliation != BoatSide.Player) continue;
                if (crew.StatsCharacter == Character.None) continue;

                int count = Mathf.Max(0, kvp.Value);
                if (count == 0) continue;

                Levels levels = StatsManager.GetLevels(crew.StatsCharacter);
                int xp = Mathf.FloorToInt(count * xpPerRepair * _rewardMultiplier);
                if (xp > 0) levels.AddExperience(Stats.Carpenter, xp, raw: true);
            }

            foreach (var kvp in BattleTaskPerformanceTracker.Extinguishes)
            {
                var crew = kvp.Key;
                if (crew == null) continue;
                if (crew.TeamAffiliation != BoatSide.Player) continue;
                if (crew.StatsCharacter == Character.None) continue;

                int count = Mathf.Max(0, kvp.Value);
                if (count == 0) continue;

                Levels levels = StatsManager.GetLevels(crew.StatsCharacter);
                int xp = Mathf.FloorToInt(count * xpPerExtinguish * _rewardMultiplier);
                if (xp > 0) levels.AddExperience(Stats.Firefighter, xp, raw: true);
            }
        }

        private void GenerateCrewXPUI()
        {
            if (crewXPContent == null || crewXPContent.Length == 0) return;

            foreach (var container in crewXPContent)
            {
                if (container == null) continue;
                foreach (Transform child in container)
                    Destroy(child.gameObject);
            }

            bool isVictory = IsVictoryResult();
            Transform targetContainer = GetTargetContainer(crewXPContent, isVictory);
            if (targetContainer == null) return;

            foreach (var crewStats in CrewManagerSelection.Instance.selectedCrew)
            {
                if (crewStats == null) continue;
                if (crewStats.statEntries == null || crewStats.statEntries.Count == 0) continue;

                // Display performance-based XP for the stat that was most used (repair vs extinguish).
                int repairs = 0;
                int extinguishes = 0;

                foreach (var kvp in BattleTaskPerformanceTracker.Repairs)
                    if (kvp.Key != null && kvp.Key.StatsCharacter == crewStats.character) repairs += Mathf.Max(0, kvp.Value);

                foreach (var kvp in BattleTaskPerformanceTracker.Extinguishes)
                    if (kvp.Key != null && kvp.Key.StatsCharacter == crewStats.character) extinguishes += Mathf.Max(0, kvp.Value);

                Stats stat = repairs >= extinguishes ? Stats.Carpenter : Stats.Firefighter;
                int xpGained = repairs >= extinguishes
                    ? Mathf.FloorToInt(repairs * xpPerRepair * _rewardMultiplier)
                    : Mathf.FloorToInt(extinguishes * xpPerExtinguish * _rewardMultiplier);

                GameObject go = Instantiate(crewXPItemPrefab, targetContainer);
                CrewXPItemUI ui = go.GetComponent<CrewXPItemUI>();
                ui.Init(crewStats, stat, xpGained);
            }
        }

        private void ApplyCrewMorale(bool isVictory)
        {
            int moraleDelta = isVictory ? moraleGainOnVictory : -moraleLossOnDefeat;

            foreach (var crewStats in CrewManagerSelection.Instance.selectedCrew)
            {
                if (crewStats == null) continue;

                StatsSO stats = StatsUtils.GetStats(crewStats.character);
                if (stats == null) continue;

                stats.moral += moraleDelta;

                stats.moral = Mathf.Clamp(stats.moral, 0, 100);
            }
        }

    }
}