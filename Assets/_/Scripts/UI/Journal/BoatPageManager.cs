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
            Debug.Log("[BoatPageManager] OnEnable appelé");
            RefreshBoatData();
        }

        private void Start()
        {
            Debug.Log("[BoatPageManager] Start appelé");
            // Vérifier que les références sont assignées
            if (statsContainer == null)
                Debug.LogError("[BoatPageManager] statsContainer n'est pas assigné dans l'inspecteur!");
            if (statDisplayPrefab == null)
                Debug.LogError("[BoatPageManager] statDisplayPrefab n'est pas assigné dans l'inspecteur!");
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

            Debug.Log($"[BoatPageManager] DisplayBoatStats - statsContainer: {statsContainer.name}, prefab: {statDisplayPrefab.name}");

            // Nettoyer les anciennes stats affichées
            foreach (Transform child in statsContainer)
            {
                Destroy(child.gameObject);
            }

            int statsCreated = 0;
            // Parcourir tous les types de stats
            foreach (BoatStatType statType in System.Enum.GetValues(typeof(BoatStatType)))
            {
                int maxLevel = BoatStatsUtils.GetMaxLevel(statType);
                
                // Ne pas afficher les stats qui n'existent pas dans le SO
                if (maxLevel == 0)
                {
                    Debug.Log($"[BoatPageManager] Stat {statType} ignorée (maxLevel = 0)");
                    continue;
                }

                int currentLevel = BoatStatsManager.GetLevel(statType);
                int upgradeCost = BoatStatsManager.CanUpgrade(statType) 
                    ? BoatStatsManager.GetUpgradeCost(statType) 
                    : -1;

                Debug.Log($"[BoatPageManager] Création de la stat {statType} - Level: {currentLevel}/{maxLevel}, Cost: {upgradeCost}");

                // Créer l'affichage pour cette stat
                CreateStatDisplay(statType, currentLevel, maxLevel, upgradeCost);
                statsCreated++;
            }

            Debug.Log($"[BoatPageManager] {statsCreated} stats créées");
            
            // Vérifier si le container a un Layout Group
            var layoutGroup = statsContainer.GetComponent<UnityEngine.UI.LayoutGroup>();
            if (layoutGroup == null)
            {
                Debug.LogWarning("[BoatPageManager] Le statsContainer n'a pas de Layout Group. Les éléments peuvent ne pas être visibles correctement.");
            }
            else
            {
                Debug.Log($"[BoatPageManager] Layout Group trouvé: {layoutGroup.GetType().Name}");
            }
        }

        /// <summary>
        /// Crée un élément d'affichage pour une stat
        /// </summary>
        private void CreateStatDisplay(BoatStatType statType, int level, int maxLevel, int upgradeCost)
        {
            GameObject statDisplay = Instantiate(statDisplayPrefab, statsContainer);
            
            if (statDisplay == null)
            {
                Debug.LogError("[BoatPageManager] Échec de l'instanciation du prefab");
                return;
            }

            // S'assurer que l'objet est actif
            statDisplay.SetActive(true);

            // Vérifier et configurer le RectTransform
            RectTransform rectTransform = statDisplay.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                // S'assurer que le RectTransform est correctement configuré
                rectTransform.localScale = Vector3.one;
                
                // Si le container a un Layout Group, laisser le Layout gérer la position
                var layoutGroup = statsContainer.GetComponent<UnityEngine.UI.LayoutGroup>();
                if (layoutGroup != null)
                {
                    // Le Layout Group gérera la position, mais on doit s'assurer que les ancres sont correctes
                    rectTransform.anchorMin = new Vector2(0, 1);
                    rectTransform.anchorMax = new Vector2(1, 1);
                    rectTransform.pivot = new Vector2(0.5f, 1f);
                    rectTransform.anchoredPosition = Vector2.zero;
                }
                else
                {
                    // Pas de Layout Group, utiliser les ancres du parent
                    rectTransform.anchorMin = new Vector2(0, 1);
                    rectTransform.anchorMax = new Vector2(1, 1);
                    rectTransform.pivot = new Vector2(0.5f, 1f);
                    rectTransform.anchoredPosition = Vector2.zero;
                }
            }

            if (rectTransform != null)
            {
                Debug.Log($"[BoatPageManager] Prefab instancié: {statDisplay.name}, Actif: {statDisplay.activeSelf}, " +
                    $"Position: {rectTransform.anchoredPosition}, Size: {rectTransform.sizeDelta}, " +
                    $"Anchors: min={rectTransform.anchorMin}, max={rectTransform.anchorMax}");
            }
            else
            {
                Debug.LogWarning($"[BoatPageManager] Prefab instancié mais sans RectTransform: {statDisplay.name}");
            }
            
            // Chercher les textes par nom pour éviter les problèmes d'ordre
            TMP_Text statNameText = null;
            TMP_Text statValueText = null;
            TMP_Text upgradeInfoText = null;
            
            var texts = statDisplay.GetComponentsInChildren<TMP_Text>(true);
            Debug.Log($"[BoatPageManager] {texts.Length} TMP_Text trouvés dans le prefab");
            
            foreach (var text in texts)
            {
                string textName = text.gameObject.name;
                Debug.Log($"[BoatPageManager] Texte trouvé: {textName}");
                if (textName == "StatNameText")
                    statNameText = text;
                else if (textName == "StatValueText")
                    statValueText = text;
                else if (textName == "UpgradeInfoText")
                    upgradeInfoText = text;
            }
            
            // Mettre à jour le nom de la stat
            if (statNameText != null)
            {
                statNameText.text = GetStatDisplayName(statType);
                Debug.Log($"[BoatPageManager] StatNameText mis à jour: {GetStatDisplayName(statType)}");
            }
            else
            {
                Debug.LogWarning($"[BoatPageManager] StatNameText non trouvé pour {statType}");
            }
            
            // Mettre à jour la valeur/niveau
            if (statValueText != null)
            {
                string statName = BoatStatsUtils.GetName(statType, level);
                if (string.IsNullOrEmpty(statName))
                    statValueText.text = $"Niveau {level + 1}/{maxLevel}";
                else
                    statValueText.text = $"Niveau {level + 1}/{maxLevel} - {statName}";
                Debug.Log($"[BoatPageManager] StatValueText mis à jour: {statValueText.text}");
            }
            else
            {
                Debug.LogWarning($"[BoatPageManager] StatValueText non trouvé pour {statType}");
            }
            
            // Mettre à jour les informations d'amélioration
            if (upgradeInfoText != null)
            {
                if (upgradeCost > 0)
                {
                    upgradeInfoText.text = $"Améliorer: {upgradeCost} pièces";
                }
                else
                {
                    upgradeInfoText.text = "Niveau maximum";
                }
                Debug.Log($"[BoatPageManager] UpgradeInfoText mis à jour: {upgradeInfoText.text}");
            }
            else
            {
                Debug.LogWarning($"[BoatPageManager] UpgradeInfoText non trouvé pour {statType}");
            }
        }

        /// <summary>
        /// Retourne le nom d'affichage pour un type de stat
        /// </summary>
        private string GetStatDisplayName(BoatStatType statType)
        {
            switch (statType)
            {
                case BoatStatType.Hull:
                    return "Coque";
                case BoatStatType.FloodControl:
                    return "Contrôle des Inondations";
                case BoatStatType.Artillery:
                    return "Artillerie";
                case BoatStatType.Maneuvering:
                    return "Manœuvrabilité";
                case BoatStatType.FireControl:
                    return "Contrôle du Feu";
                case BoatStatType.Cargo:
                    return "Cargaison";
                default:
                    return statType.ToString();
            }
        }
    }
}


