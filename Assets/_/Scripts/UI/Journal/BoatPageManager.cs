using UnityEngine;
using TMPro;

namespace CrewManagement
{
    /// <summary>
    /// Gère l'affichage des stats du bateau dans la page du journal
    /// Utilise le nouveau système BoatStatsManager et BoatStatsSO
    /// </summary>
    public class BoatPageManager : MonoBehaviour
    {
        [Header("Boat Info")]
        [SerializeField] private TMP_Text boatNameText;
        [SerializeField] private UnityEngine.UI.Image boatIconImage;

        [Header("Stats Display")]
        [SerializeField] private Transform statsContainer;
        [SerializeField] private GameObject statDisplayPrefab;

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
            DisplayBoatStats();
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
        /// Affiche toutes les stats du bateau avec leurs niveaux actuels
        /// </summary>
        private void DisplayBoatStats()
        {
            if (statsContainer == null || statDisplayPrefab == null)
            {
                Debug.LogWarning("[BoatPageManager] statsContainer ou statDisplayPrefab non assigné");
                return;
            }

            // Nettoyer les anciennes stats affichées
            foreach (Transform child in statsContainer)
            {
                Destroy(child.gameObject);
            }

            // Parcourir tous les types de stats
            foreach (BoatStatType statType in System.Enum.GetValues(typeof(BoatStatType)))
            {
                int currentLevel = BoatStatsManager.GetLevel(statType);
                int currentValue = BoatStatsUtils.GetValue(statType, currentLevel);
                int maxLevel = BoatStatsUtils.GetMaxLevel(statType);
                int upgradeCost = BoatStatsManager.CanUpgrade(statType) 
                    ? BoatStatsManager.GetUpgradeCost(statType) 
                    : -1;

                // Créer l'affichage pour cette stat
                CreateStatDisplay(statType, currentLevel, currentValue, maxLevel, upgradeCost);
            }
        }

        /// <summary>
        /// Crée un élément d'affichage pour une stat
        /// </summary>
        private void CreateStatDisplay(BoatStatType statType, int level, int value, int maxLevel, int upgradeCost)
        {
            GameObject statDisplay = Instantiate(statDisplayPrefab, statsContainer);
            
            // Le prefab devrait avoir un script StatDisplayUI ou similaire
            // Pour l'instant, on cherche les composants Text standard
            var texts = statDisplay.GetComponentsInChildren<TMP_Text>();
            
            if (texts.Length >= 2)
            {
                // Nom de la stat
                texts[0].text = GetStatDisplayName(statType);
                
                // Valeur/Niveau
                texts[1].text = $"Niveau {level + 1}/{maxLevel} - Valeur: {value}";
                
                // Coût d'amélioration (si disponible)
                if (texts.Length >= 3 && upgradeCost > 0)
                {
                    texts[2].text = $"Améliorer: {upgradeCost} pièces";
                }
                else if (texts.Length >= 3)
                {
                    texts[2].text = "Niveau maximum";
                }
            }
        }

        /// <summary>
        /// Retourne le nom d'affichage pour un type de stat
        /// </summary>
        private string GetStatDisplayName(BoatStatType statType)
        {
            switch (statType)
            {
                case BoatStatType.MaxHealth:
                    return "Santé Max";
                case BoatStatType.MaxWater:
                    return "Eau Max";
                case BoatStatType.Damage:
                    return "Dégâts";
                case BoatStatType.Speed:
                    return "Vitesse";
                case BoatStatType.Aim:
                    return "Précision";
                case BoatStatType.BarrelSize:
                    return "Taille des Barils";
                default:
                    return statType.ToString();
            }
        }
    }
}

