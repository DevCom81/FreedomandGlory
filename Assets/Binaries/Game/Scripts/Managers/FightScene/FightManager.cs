using Boat;
using CrewManagement;
using Effects;
using Spawner_Legacy;
using System.Collections.Generic;
using System.Linq;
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
        //[SerializeField] private BoatSpawner boatSpawner;
        [SerializeField] private GameObject boatSpawner;

        [SerializeField] bool isVictory;

        [Header("Events")]
        [SerializeField] private UnityEvent deathPlayerEvent = new UnityEvent();
        [SerializeField] private UnityEvent deathEnemyEvent = new UnityEvent();

        [Header("UI")]
        [SerializeField] private GameObject victoryEvent;
        [SerializeField] private GameObject defeatEvent;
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


        private BoatHealth enemyBoatHealthScript;
        private BoatStats scriptableEnemyShipStat;

        private bool isDefeat;
        private float scriptableEnemyCurrentHealth;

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

            needDontDestroyOnLoad = false;
            SpawnBoats();
        }

        protected override void StartInitialize()
        {
            base.StartInitialize();

            InitializeEnemyHealth();
            isVictory = false;
            isDefeat = false;
            //TakeOverButton.onClick.AddListener(TakeOver);
            //TakeOverButton.gameObject.SetActive(false);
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
            Boat.Boat player_boat =  Instantiate(BoatPrefabs.Find(boat => boat.boatType == playerStats.BoatStatsData.type), playerBoatSpawner.transform);
            player_boat.Stats = playerStats;
            player_boat.Crew = playerCrew;

            Boat.Boat enemy_boat = Instantiate(BoatPrefabs.Find(boat => boat.boatType == enemyStats.BoatStatsData.type), enemyBoatSpawner.transform);
            enemy_boat.Stats = enemyStats;
            enemy_boat.Crew = enemyCrew;
            enemy_boat.BotCaptain = enemyBotCaptain;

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
            enemyBoatHealthScript = boatSpawner.GetComponentInChildren<BoatHealth>();
            if (enemyBoatHealthScript != null)
            {
                //scriptableEnemyCurrentHealth = scriptableEnemyShipStat.CurrentHealth;
                scriptableEnemyCurrentHealth = enemyBoatHealthScript.Stats.CurrentHealth;
            }
            else
            {
                Debug.LogError("No BoatHealth component found in BoatSpawner's children.");
            }
        }

        // A ne pas appeler a toutes les frames, seulement quand le bateau perd des pvs
        private void CheckVictoryConditions()
        {
            //Debug.Log("Player Health: " + scriptablePlayerHealth.CurrentHealth);
            //Debug.Log("Enemy Boat Health: " + enemyBoatHealthScript.ScriptableBoat.CurrentHealth);

            if (playerStats.CurrentHealth <= 0 && enemyBoatHealthScript.Stats.CurrentHealth > 0)
            {
                //Debug.Log("You LOOSE");
                deathPlayerEvent.Invoke();
                HandleDefeat();
            }
            else if (enemyBoatHealthScript.Stats.CurrentHealth <= 0 && playerStats.CurrentHealth > 0)
            {
                //Debug.Log("You WIN");
                deathEnemyEvent.Invoke();
                HandleVictory();
            }
            else if (enemyBoatHealthScript.Stats.CurrentHealth <= 0 && playerStats.CurrentHealth <= 0)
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
            victoryEvent.SetActive(isVictory = true);
        }

        private void HandleDefeat()
        {
            //Debug.Log("Defeat! Your boat has been destroyed.");
            defeatEvent.SetActive(isDefeat = true);
        }

        public void TakeOver()
        {
            enemyBoatHealthScript.Stats.CurrentHealth = 0;
        }

        public void Continue()
        {
            Save();
            SceneTransitionManager.Instance.StartScene(SceneKey.SceneKeyTag.DIALOGUE);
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
