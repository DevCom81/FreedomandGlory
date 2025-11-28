using Dialogue;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Fight
{
    public class EndGameUI : MonoBehaviour
    {
        [field: SerializeField] public GameObject WinGamePanel { get; private set; }
        [field: SerializeField] public GameObject LoseGamePanel { get; private set; }
        [field: SerializeField] public TextMeshProUGUI ClickToContinueText { get; private set; }
        [field: SerializeField] public Button ContinueButton { get; private set; }
        
        private bool _gameEnded = false;
        
        [field: SerializeField] public SO_BattleResult BattleResult { get; private set; }
        
        // Méthode Initialize pour compatibilité avec GameUI (ne fait plus rien car on utilise BoatStateManager maintenant)
        public void Initialize(Fight.Boat boatPlayer, Fight.Boat boatEnnemy)
        {
            // Cette méthode est conservée pour la compatibilité mais ne fait plus rien
            // L'initialisation se fait maintenant dans Start() avec BoatStateManager
        }
        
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
            ClickToContinueText.gameObject.SetActive(false);
            _gameEnded = false;

            if (ContinueButton != null)
            {
                ContinueButton.onClick.AddListener(OnContinueClicked);
            }
            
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
            }

            // Afficher le texte "cliquez pour sortir"
            ClickToContinueText.text = "Cliquez pour sortir";
            ClickToContinueText.gameObject.SetActive(true);
        }

        private void Update()
        {
            // Permet de cliquer n'importe où pour continuer
            if (_gameEnded && Input.GetMouseButtonDown(0))
            {
                OnContinueClicked();
            }
        }

        private void OnContinueClicked()
        {
            if (_gameEnded)
            {
                Time.timeScale = 1.0f;
                SceneManager.LoadScene(2); // Scene Dialogue
            }
        }

        private void OnDestroy()
        {
            // Se désabonner des événements
            if (BoatStateManager.Instance != null)
            {
                BoatStateManager.Instance.OnHPChanged -= OnHPChanged;
                BoatStateManager.Instance.OnWaterChanged -= OnWaterChanged;
            }
            
            if (ContinueButton != null)
            {
                ContinueButton.onClick.RemoveListener(OnContinueClicked);
            }
        }
    }
}
