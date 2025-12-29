using System.Collections.Generic;
using InventoryManagement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using CrewManagement;

namespace UI
{
    /// <summary>
    /// UI pour afficher les objets reçus lors des victoires en combat dans le journal
    /// </summary>
    public class CombatRewardsUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform rewardsContainer; // Horizontal Layout Group parent
        [SerializeField] private GameObject rewardItemPrefab; // Prefab pour afficher un objet
        [SerializeField] private AvailableItemList availableItemList; // Pour récupérer les ItemData
        [SerializeField] private TMP_Text titleText; // Titre de la section (optionnel)
        
        [Header("Settings")]
        [SerializeField] private bool showAllRewards = true; // Si true, affiche tous les objets uniques reçus, sinon seulement la dernière victoire
        [SerializeField] private string titleTextFormat = "Objets reçus en combat";

        private List<GameObject> currentRewardItems = new List<GameObject>();

        private void OnEnable()
        {
            RefreshRewardsDisplay();
        }

        /// <summary>
        /// Rafraîchit l'affichage des récompenses
        /// </summary>
        public void RefreshRewardsDisplay()
        {
            ClearRewardsDisplay();

            if (CombatRewardTracker.Instance == null)
            {
                Debug.LogWarning("CombatRewardTracker.Instance is null!");
                return;
            }

            if (rewardsContainer == null)
            {
                Debug.LogWarning("Rewards container is null!");
                return;
            }

            if (availableItemList == null)
            {
                Debug.LogWarning("AvailableItemList is null!");
                return;
            }

            Dictionary<string, int> rewardsToDisplay;

            if (showAllRewards)
            {
                // Afficher tous les objets uniques reçus lors de toutes les victoires
                rewardsToDisplay = CombatRewardTracker.Instance.GetAllUniqueRewards();
            }
            else
            {
                // Afficher seulement les objets de la dernière victoire
                CombatReward lastReward = CombatRewardTracker.Instance.GetLastVictoryRewards();
                rewardsToDisplay = new Dictionary<string, int>();
                
                if (lastReward != null)
                {
                    foreach (RewardItem item in lastReward.items)
                    {
                        rewardsToDisplay[item.itemId] = item.quantity;
                    }
                }
            }

            // Mettre à jour le titre
            if (titleText != null)
            {
                if (rewardsToDisplay.Count > 0)
                {
                    titleText.text = titleTextFormat;
                    titleText.gameObject.SetActive(true);
                }
                else
                {
                    titleText.text = "Aucun objet reçu";
                    titleText.gameObject.SetActive(true);
                }
            }

            // Créer les UI pour chaque objet
            foreach (KeyValuePair<string, int> reward in rewardsToDisplay)
            {
                ItemData itemData = availableItemList.GetItemDataFromId(reward.Key);
                
                if (itemData != null)
                {
                    CreateRewardItemUI(itemData, reward.Value);
                }
                else
                {
                    Debug.LogWarning($"ItemData not found for ID: {reward.Key}");
                }
            }
        }

        /// <summary>
        /// Crée un UI élément pour un objet reçu
        /// </summary>
        private void CreateRewardItemUI(ItemData itemData, int quantity)
        {
            if (rewardItemPrefab == null)
            {
                Debug.LogWarning("Reward item prefab is null!");
                return;
            }

            GameObject rewardItemGO = Instantiate(rewardItemPrefab, rewardsContainer);
            currentRewardItems.Add(rewardItemGO);

            // Configurer l'affichage de l'objet
            RewardItemView rewardView = rewardItemGO.GetComponent<RewardItemView>();
            if (rewardView != null)
            {
                rewardView.Setup(itemData, quantity);
            }
            else
            {
                // Si pas de composant RewardItemView, utiliser InventoryItemView
                InventoryItemView itemView = rewardItemGO.GetComponentInChildren<InventoryItemView>();
                if (itemView != null)
                {
                    itemView.SetItemData(itemData);
                    itemView.UpdateQuantity(quantity);
                    itemView.Init();
                }
            }
        }

        /// <summary>
        /// Efface tous les éléments d'affichage
        /// </summary>
        private void ClearRewardsDisplay()
        {
            foreach (GameObject item in currentRewardItems)
            {
                if (item != null)
                {
                    Destroy(item);
                }
            }
            currentRewardItems.Clear();
        }

        private void OnDestroy()
        {
            ClearRewardsDisplay();
        }
    }
}
