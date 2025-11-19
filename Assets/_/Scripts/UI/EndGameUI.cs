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
        
        private Boat _boatPlayer;
        private Boat _boatEnnemy;
        private bool _gameEnded = false;
        
        [field: SerializeField] public SO_BattleResult BattleResult { get; private set; }
        
        public void Initialize(Boat boatPlayer, Boat boatEnnemy)
        {
            WinGamePanel.SetActive(false);
            LoseGamePanel.SetActive(false);
            ClickToContinueText.gameObject.SetActive(false);
            _gameEnded = false;

            _boatPlayer = boatPlayer;
            _boatEnnemy = boatEnnemy;

            _boatPlayer.HitPointsChanged += _ => { OnBoatDamaged(_boatPlayer); };
            _boatEnnemy.HitPointsChanged += _ => { OnBoatDamaged(_boatEnnemy); };
            _boatPlayer.FloodPointsChanged += _ => { OnBoatFlooded(_boatPlayer); };
            _boatEnnemy.FloodPointsChanged += _ => { OnBoatFlooded(_boatEnnemy); };

            if (ContinueButton != null)
            {
                ContinueButton.onClick.AddListener(OnContinueClicked);
            }
        }
        
        private void OnBoatDamaged(Boat boat)
        {
            if (boat.HitPoints.Value <= boat.HitPoints.Min)
            {
                OnBoatDestroyed(boat);
            }
        }

        private void OnBoatFlooded(Boat boat)
        {
            if (boat.FloodPoints.Value >= boat.FloodPoints.Max)
            {
                OnBoatDestroyed(boat);
            }
        }

        private void OnBoatDestroyed(Boat boatDestroyed)
        {
            if (_gameEnded) return; // Évite les appels multiples

            _gameEnded = true;

            if (boatDestroyed == _boatPlayer)
            {
                LoseGamePanel.SetActive(true);
                BattleResult.Result = EBattleResult.DEFEAT;
            }
            else if (boatDestroyed == _boatEnnemy)
            {
                WinGamePanel.SetActive(true);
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
                SceneManager.LoadScene(1); // Scene Dialogue
            }
        }

        private void OnDestroy()
        {
            if (ContinueButton != null)
            {
                ContinueButton.onClick.RemoveListener(OnContinueClicked);
            }
        }
    }
}