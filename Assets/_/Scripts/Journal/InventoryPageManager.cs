using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace CrewManagement
{
    /// <summary>
    /// Gère l'affichage de l'inventaire dans la page Journal
    /// Affiche le gold, les ressources (planches, boulets, sceaux) et les autres items
    /// </summary>
    public class InventoryPageManager : MonoBehaviour
    {
        [Header("Gold Display")]
        [SerializeField] private TMP_Text goldText;

        [Header("Resources Display")]
        [SerializeField] private Transform resourcesContainer;
        [SerializeField] private GameObject resourceItemPrefab; // Prefab avec Image + TMP_Text

        [Header("Inventory Items Display")]
        [SerializeField] private Transform inventoryItemsContainer;
        [SerializeField] private GameObject inventoryItemPrefab; // Prefab avec Image + TMP_Text

        [Header("Resource Icons")]
        [SerializeField] private Sprite plankIcon;
        [SerializeField] private Sprite cannonballIcon;
        [SerializeField] private Sprite waterBucketIcon;

        [Header("Item Database (Optional)")]
        [SerializeField] private UnityEngine.Object availableItemListAsset; // AvailableItemList depuis Resources

        private void OnEnable()
        {
            RefreshInventory();
        }

        /// <summary>
        /// Rafraîchit tout l'affichage de l'inventaire
        /// </summary>
        public void RefreshInventory()
        {
            RefreshGold();
            RefreshResources();
            RefreshInventoryItems();
        }

        /// <summary>
        /// Affiche le nombre de pièces d'or
        /// </summary>
        private void RefreshGold()
        {
            if (goldText != null)
            {
                int gold = Money.GetMoney();
                goldText.text = gold.ToString();
            }
        }

        /// <summary>
        /// Affiche les ressources (planches, boulets, sceaux d'eau)
        /// </summary>
        private void RefreshResources()
        {
            if (resourcesContainer == null || resourceItemPrefab == null)
            {
                Debug.LogWarning("[InventoryPageManager] resourcesContainer ou resourceItemPrefab non assigné");
                return;
            }

            // Nettoyer les anciens éléments
            foreach (Transform child in resourcesContainer)
            {
                Destroy(child.gameObject);
            }

            // Afficher les planches
            if (ResourceManager.Instance != null)
            {
                CreateResourceItem(ResourceType.Plank, ResourceManager.Instance.totalPlanks, plankIcon);
                CreateResourceItem(ResourceType.Cannonball, ResourceManager.Instance.totalCannonballs, cannonballIcon);
                CreateResourceItem(ResourceType.WaterBucket, ResourceManager.Instance.totalWaterBuckets, waterBucketIcon);
            }
        }

        /// <summary>
        /// Crée un élément d'affichage pour une ressource
        /// </summary>
        private void CreateResourceItem(ResourceType resourceType, int quantity, Sprite icon)
        {
            GameObject itemGO = Instantiate(resourceItemPrefab, resourcesContainer);
            
            // Chercher les composants Image et Text
            Image iconImage = itemGO.GetComponentInChildren<Image>();
            TMP_Text quantityText = itemGO.GetComponentInChildren<TMP_Text>();

            if (iconImage != null && icon != null)
            {
                iconImage.sprite = icon;
            }

            if (quantityText != null)
            {
                quantityText.text = quantity.ToString();
            }
        }

        /// <summary>
        /// Affiche les autres items d'inventaire
        /// </summary>
        private void RefreshInventoryItems()
        {
            if (inventoryItemsContainer == null || inventoryItemPrefab == null)
            {
                Debug.LogWarning("[InventoryPageManager] inventoryItemsContainer ou inventoryItemPrefab non assigné");
                return;
            }

            // Nettoyer les anciens éléments
            foreach (Transform child in inventoryItemsContainer)
            {
                Destroy(child.gameObject);
            }

            // Charger l'inventaire
            if (InventoryManager.Instance != null)
            {
                Inventory inventory = InventoryManager.Instance.GetInventory();
                
                if (inventory != null && inventory.items != null)
                {
                    foreach (var item in inventory.items)
                    {
                        if (item != null && item.quantity > 0)
                        {
                            CreateInventoryItem(item.id, item.quantity);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Crée un élément d'affichage pour un item d'inventaire
        /// </summary>
        private void CreateInventoryItem(string itemId, int quantity)
        {
            GameObject itemGO = Instantiate(inventoryItemPrefab, inventoryItemsContainer);
            
            // Chercher les composants Image et Text
            Image iconImage = itemGO.GetComponentInChildren<Image>();
            TMP_Text quantityText = itemGO.GetComponentInChildren<TMP_Text>();

            Sprite itemIcon = null;
            string itemName = itemId;

            // Essayer de récupérer l'icône depuis AvailableItemList
            if (availableItemListAsset != null)
            {
                try
                {
                    var itemListType = availableItemListAsset.GetType();
                    var getItemMethod = itemListType.GetMethod("GetItemDataFromId");
                    
                    if (getItemMethod != null)
                    {
                        var itemData = getItemMethod.Invoke(availableItemListAsset, new object[] { itemId });
                        if (itemData != null)
                        {
                            var spriteProperty = itemData.GetType().GetProperty("sprite");
                            var nameProperty = itemData.GetType().GetProperty("itemName");
                            
                            if (spriteProperty != null)
                                itemIcon = spriteProperty.GetValue(itemData) as Sprite;
                            if (nameProperty != null)
                                itemName = nameProperty.GetValue(itemData) as string ?? itemId;
                        }
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"[InventoryPageManager] Erreur lors de la récupération de l'item {itemId}: {e.Message}");
                }
            }

            if (iconImage != null)
            {
                if (itemIcon != null)
                {
                    iconImage.sprite = itemIcon;
                    iconImage.gameObject.SetActive(true);
                }
                else
                {
                    iconImage.gameObject.SetActive(false);
                }
            }

            if (quantityText != null)
            {
                quantityText.text = $"{itemName}: {quantity}";
            }
        }
    }
}

