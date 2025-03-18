using Health;
using Stat;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Effects;
using UnityEngine.UI;
using MyNameSpace;
using Effects_Legacy;
using Spawner_Legacy;


namespace Managers_Legacy
{
    public class GameManager : MonoBehaviour
    {
        private static GameManager instance;
        public static GameManager Instance {get => instance; }


        //INSPECTOR NOT PUBLIC
        [SerializeField] ShipStat _scriptablePlayerHealth;
        [SerializeField] SpawnManager _boatSpawner;
        [SerializeField] FireWorks _fireworks;
        [Header("Events")]
        [SerializeField]  GameObject _victoryEvent;
        [SerializeField]  GameObject _defeatEvent;
        [SerializeField] UnityEvent _deathPlayerEvent;
        [SerializeField] UnityEvent _deathEnemyEvent;
        [SerializeField] Button _TakeOverButton;
        [SerializeField] MinimapManager _minimapManager;
        //PRIVATE
        BoatHealth _enemyBoatHealthScript;
        ShipStat _scriptableEnemyShipStat;
        [SerializeField] bool _isVictory;
        bool _isDefeat;
        float _scriptableEnemyCurrentHealth;

        public bool IsVictory { get => _isVictory; set => _isVictory = value; }

        private void Awake()
        {
            if(Instance == null)
            {
                instance = this;
            }
        }
        private void Start()
        {

            InitializeEnemyHealth();
            _isVictory = false;
            _isDefeat = false;
            _TakeOverButton.onClick.AddListener(TakeOver);
            _TakeOverButton.gameObject.SetActive(false); 
        }

        void InitializeEnemyHealth()
        {
            _enemyBoatHealthScript = _boatSpawner.GetComponentInChildren<BoatHealth>();
            if (_enemyBoatHealthScript != null)
            {
                //_scriptableEnemyCurrentHealth = _scriptableEnemyShipStat.CurrentHealth;
                _scriptableEnemyCurrentHealth = _enemyBoatHealthScript.ScriptableBoat.CurrentHealth;
            }
            else
            {
                Debug.LogError("No BoatHealth component found in BoatSpawner's children.");
            }
        }

        // Update is called once per frame
        void Update()
        {
            if (_minimapManager != null)
            {
                if ((_minimapManager.Distance < 20) &&
                    (_enemyBoatHealthScript.ScriptableBoat.CurrentHealth < _scriptablePlayerHealth.CurrentHealth) &&
                    (_enemyBoatHealthScript.ScriptableBoat.CurrentHealth < _enemyBoatHealthScript.ScriptableBoat.MaxHealth/2))
                {
                    _TakeOverButton.gameObject.SetActive(true);                
                }
            }
            CheckVictoryConditions();
        }

        private void CheckVictoryConditions()
        {
            //Debug.Log("Player Health: " + _scriptablePlayerHealth.CurrentHealth);
            //Debug.Log("Enemy Boat Health: " + _enemyBoatHealthScript.ScriptableBoat.CurrentHealth);

            if (_scriptablePlayerHealth.CurrentHealth <= 0 && _enemyBoatHealthScript.ScriptableBoat.CurrentHealth > 0)
            {
                //Debug.Log("You LOOSE");
                _deathPlayerEvent.Invoke();
                HandleDefeat();
            }
            else if (_enemyBoatHealthScript.ScriptableBoat.CurrentHealth <= 0 && _scriptablePlayerHealth.CurrentHealth > 0)
            {
                //Debug.Log("You WIN");
                _deathEnemyEvent.Invoke();
                HandleVictory();
            }
            else if (_enemyBoatHealthScript.ScriptableBoat.CurrentHealth <= 0 && _scriptablePlayerHealth.CurrentHealth <= 0)
            {
                //Debug.Log("You WIN");
                _deathEnemyEvent.Invoke();
                _scriptablePlayerHealth.CurrentHealth += 5f;
                HandleVictory();
                
            }
        }

        private void HandleVictory()
        {
            //Debug.Log("Victory! The enemy boat has been destroyed.");
            _victoryEvent.SetActive(_isVictory = true);
            _fireworks.IsVicory(_isVictory);
        }

        private void HandleDefeat()
        {
            //Debug.Log("Defeat! Your boat has been destroyed.");
            _defeatEvent.SetActive(_isDefeat = true);
        }

        public void RestartScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        public void TakeOver()
        {
            _enemyBoatHealthScript.ScriptableBoat.CurrentHealth = 0;
        }
    }
}