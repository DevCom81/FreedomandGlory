using Dialogue;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fight
{
    public class EndGameUI : MonoBehaviour
    {
        [field: SerializeField] public GameObject WinGamePanel { get; private set; }
        [field: SerializeField] public GameObject LoseGamePanel { get; private set; }
        
        private Boat _boatPlayer;
        private Boat _boatEnnemy;
        
        [field: SerializeField] public SO_BattleResult BattleResult { get; private set; }
        
        public void Initialize(Boat boatPlayer, Boat boatEnnemy)
        {
            WinGamePanel.SetActive(false);
            LoseGamePanel.SetActive(false);

            _boatPlayer = boatPlayer;
            _boatEnnemy = boatEnnemy;

            _boatPlayer.HitPointsChanged += _ => { OnBoatDamaged(_boatPlayer); };
            _boatEnnemy.HitPointsChanged += _ => { OnBoatDamaged(_boatEnnemy); };
            _boatPlayer.FloodPointsChanged += _ => { OnBoatFlooded(_boatPlayer); };
            _boatEnnemy.FloodPointsChanged += _ => { OnBoatFlooded(_boatEnnemy); };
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

            SceneManager.LoadScene(1);//Scene Dialogue
        }
    }
}