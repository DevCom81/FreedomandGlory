using UnityEngine;
using CrewManagement;

namespace UI
{
    /// <summary>
    /// Script à ajouter à une page du journal pour afficher les récompenses de combat
    /// </summary>
    public class CombatRewardsJournalPage : MonoBehaviour
    {
        [Header("Combat Rewards UI")]
        [SerializeField] private CombatRewardsUI combatRewardsUI;

        private void OnEnable()
        {
            // Rafraîchir l'affichage quand la page est activée
            if (combatRewardsUI != null)
            {
                combatRewardsUI.RefreshRewardsDisplay();
            }
        }

        /// <summary>
        /// Méthode publique pour rafraîchir manuellement l'affichage
        /// </summary>
        public void RefreshDisplay()
        {
            if (combatRewardsUI != null)
            {
                combatRewardsUI.RefreshRewardsDisplay();
            }
        }
    }
}
