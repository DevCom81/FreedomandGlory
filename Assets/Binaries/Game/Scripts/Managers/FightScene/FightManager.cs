using Boat;
using CrewManagement;
using Effects;
using Spawner_Legacy;
using System.Collections.Generic;
using System.Linq;
using UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static Player.PlayerStateMachine;

namespace Managers
{
    public class FightManager : Manager<FightManager>
    {
        #region Fields

        [Header("Settings")]
        [SerializeField] private List<Boat.Boat> BoatPrefabs = new List<Boat.Boat>();

        [SerializeField] bool isVictory;

        [Header("Events")]
        [SerializeField] private UnityEvent deathPlayerEvent = new UnityEvent();
        [SerializeField] private UnityEvent deathEnemyEvent = new UnityEvent();

        [Header("UI")]
        [SerializeField] private EndScreenFight endScreen;
        //[SerializeField] private Button TakeOverButton;
        [SerializeField] private MinimapManager minimapManager;

        [Header("Boats")]
        [SerializeField] private Crew playerCrew;
        [SerializeField] private Crew enemyCrew;
        [SerializeField] private BoatStats playerStats; // Use this to create the player boat
        [SerializeField] private BoatStats enemyStats; // Use this to create the enemy boat
        [SerializeField] private BotCaptain enemyBotCaptain;
        [SerializeField] private BoatSpawner playerBoatSpawner; 
        [SerializeField] private BoatSpawner enemyBoatSpawner;

        [SerializeField] private Boat.Boat enemyBoat;
        [SerializeField] private Boat.Boat playerBoat;



        #endregion

        #region Properties

        public bool IsVictory { get => isVictory; set => isVictory = value; }

        public Boat.Boat EnemyBoat { get { return enemyBoat; } }
        public Boat.Boat PlayerBoat { get { return playerBoat; } }

        #endregion

        #region Methods

        #region Unity Life Cycle

        protected override void AwakeInitialize()
        {
            base.AwakeInitialize();
            SpawnBoats();
            needDontDestroyOnLoad = false;
        }

        protected override void StartInitialize()
        {
            base.StartInitialize();
            InitializeEnemyHealth();
            isVictory = false;
            
            // Démarrer le tracking des récompenses de combat
            string enemyName = enemyCrew != null ? enemyCrew.data.shipName : "Enemy";
            if (CombatRewardTracker.Instance != null)
            {
                CombatRewardTracker.Instance.StartCombatTracking(enemyName);
            }
        }

        private void Update()
        {
            if (minimapManager == null)
            {
                Debug.LogError("Minimap Manager is missing!");
                /*if ((minimapManager.Distance < 20) &&
                    (enemyBoatHealthScript.ScriptableBoat.CurrentHealth < scriptablePlayerHealth.CurrentHealth) &&
                    (enemyBoatHealthScript.ScriptableBoat.CurrentHealth < enemyBoatHealthScript.ScriptableBoat.MaxHealth / 2))
                {
                    TakeOverButton.gameObject.SetActive(true);
                }*/
            }
            CheckVictoryConditions();
        }

        #endregion


        public void SpawnBoats()
        {
            playerBoat =  Instantiate(BoatPrefabs.Find(boat => boat.boatType == playerStats.BoatStatsData.type), playerBoatSpawner.transform);
            playerBoat.Stats = playerStats;
            playerBoat.Crew = playerCrew;

            enemyBoat = Instantiate(BoatPrefabs.Find(boat => boat.boatType == enemyStats.BoatStatsData.type), enemyBoatSpawner.transform);
            enemyBoat.Stats = enemyStats;
            enemyBoat.Crew = enemyCrew;
            enemyBoat.BotCaptain = enemyBotCaptain;

        }

        public Boat.Boat GetEnemyBoat(Boat.Boat _boat)
        {
            return _boat == PlayerBoat ? EnemyBoat : PlayerBoat;
        }

        public Boat.BoatStats GetEnemyBoatStats(BoatStats _boatStats)
        {
            return _boatStats == PlayerBoat.Stats ? EnemyBoat.Stats : PlayerBoat.Stats;
        }

        private void InitializeEnemyHealth()
        {

        }

        // A ne pas appeler a toutes les frames, seulement quand le bateau perd des pvs
        private void CheckVictoryConditions()
        {
            //Debug.Log("Player Health: " + scriptablePlayerHealth.CurrentHealth);
            //Debug.Log("Enemy Boat Health: " + enemyBoatHealthScript.ScriptableBoat.CurrentHealth);

            if (playerStats.CurrentHealth <= 0 && enemyStats.CurrentHealth > 0)
            {
                //Debug.Log("You LOOSE");
                deathPlayerEvent.Invoke();
                HandleDefeat();
            }
            else if (enemyStats.CurrentHealth <= 0 && playerStats.CurrentHealth > 0)
            {
                //Debug.Log("You WIN");
                deathEnemyEvent.Invoke();
                HandleVictory();
            }
            else if (enemyStats.CurrentHealth <= 0 && playerStats.CurrentHealth <= 0)
            {
                //Debug.Log("You WIN");
                deathEnemyEvent.Invoke();
                playerStats.CurrentHealth += 5f;
                HandleVictory();

            }
            else if (playerStats.BoatStatsData.HasSunk)
            {
                deathPlayerEvent.Invoke();
                HandleDefeat();
            }
        }


        #region Fight State

        private void HandleVictory()
        {
            //Debug.Log("Victory! The enemy boat has been destroyed.");
            isVictory = true;
            
            // Finaliser le tracking des récompenses (victoire)
            if (CombatRewardTracker.Instance != null)
            {
                CombatRewardTracker.Instance.EndCombatTracking(true);
            }
            
            endScreen.ShowEndScreen(true);
        }

        public void HandleDefeat()
        {
            //Debug.Log("Defeat! Your boat has been destroyed.");
            isVictory = false;
            
            // Finaliser le tracking des récompenses (défaite - ne pas sauvegarder)
            if (CombatRewardTracker.Instance != null)
            {
                CombatRewardTracker.Instance.EndCombatTracking(false);
            }
            
            endScreen.ShowEndScreen(false);
        }

        public void BoatSunk(Boat.Boat _boat)
        {
            if (_boat == playerBoat)
            {
                HandleDefeat();
            }
            else
            {
                //HandleVictory(); //Todo : change endscreen message to clarifie the enemy sunk
            }
        }

        public void TakeOver()
        {
            enemyStats.CurrentHealth = 0;
        }

        public void Continue()
        {
            Save();
        }

        #endregion

        #region Save

        public void Save()
        {
            SaveManager.Instance.SaveGame();
        }

        #endregion

        #endregion
    }
}
