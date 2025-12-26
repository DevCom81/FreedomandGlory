using UnityEngine;
using TMPro;

namespace CrewManagement
{
    /// <summary>
    /// Gère l'affichage des informations générales du bateau dans la page du journal
    /// Les stats individuelles sont gérées par des GameObjects avec BoatSkillLevelUI
    /// </summary>
    public class BoatPageManager : MonoBehaviour
    {
        [Header("Boat Info")]
        [SerializeField] private TMP_Text boatNameText;
        [SerializeField] private UnityEngine.UI.Image boatIconImage;

        private void OnEnable()
        {
            RefreshBoatData();
        }

        /// <summary>
        /// Rafraîchit toutes les données du bateau affichées
        /// </summary>
        public void RefreshBoatData()
        {
            LoadBoatInfo();
            RefreshAllStats();
        }

        /// <summary>
        /// Charge les informations générales du bateau (nom, icône)
        /// </summary>
        private void LoadBoatInfo()
        {
            // Charger le BoatStatsSO depuis Resources
            BoatStatsSO boatStatsSO = Resources.Load<BoatStatsSO>("BoatStats/BasicBoat");
            
            if (boatStatsSO != null)
            {
                if (boatNameText != null)
                    boatNameText.text = boatStatsSO.boatName;

                if (boatIconImage != null && boatStatsSO.boatIcon != null)
                    boatIconImage.sprite = boatStatsSO.boatIcon;
            }
            else
            {
                Debug.LogWarning("[BoatPageManager] BoatStatsSO non trouvé dans Resources/BoatStats/BasicBoat");
            }
        }

        /// <summary>
        /// Rafraîchit toutes les stats affichées via les composants BoatSkillLevelUI
        /// </summary>
        private void RefreshAllStats()
        {
            // Trouver tous les composants BoatSkillLevelUI dans les enfants
            BoatSkillLevelUI[] statUIs = GetComponentsInChildren<BoatSkillLevelUI>(true);
            
            foreach (var statUI in statUIs)
            {
                if (statUI != null)
                {
                    statUI.Refresh();
                }
            }
        }
    }
}


