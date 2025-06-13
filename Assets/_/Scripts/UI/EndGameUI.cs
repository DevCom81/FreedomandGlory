using UnityEngine;

namespace Fight
{
    public class EndGameUI : MonoBehaviour
    {
        [field: SerializeField] public GameObject WinGamePanel { get; private set; }
        [field: SerializeField] public GameObject LoseGamePanel { get; private set; }
        
        private Boat _boatPlayer;
        private Boat _boatEnnemy;
        
        public void Initialize(SystemGameManager gameManager)
        {
            WinGamePanel.SetActive(false);
            LoseGamePanel.SetActive(false);
            
            _boatPlayer = gameManager.GameState.BoatPlayer;
            _boatEnnemy = gameManager.GameState.BoatEnnemy;
            
            _boatPlayer.HitPointsChanged += (_) => { OnBoatDamaged(_boatPlayer); };
            _boatEnnemy.HitPointsChanged += (_) => { OnBoatDamaged(_boatEnnemy); };
            _boatPlayer.FloodPointsChanged += (_) => { OnBoatFlooded(_boatPlayer); };
            _boatEnnemy.FloodPointsChanged += (_) => { OnBoatFlooded(_boatEnnemy); };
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
        
        private void OnBoatDestroyed(Boat boat)
        {
            if (boat == _boatPlayer)
            {
                LoseGamePanel.SetActive(true);
            }
            else if (boat == _boatEnnemy)
            {
                WinGamePanel.SetActive(true);
            }
        }
    }
}