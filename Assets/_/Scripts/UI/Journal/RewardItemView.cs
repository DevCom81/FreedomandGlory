using InventoryManagement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    /// <summary>
    /// Composant pour afficher un objet reçu en récompense
    /// </summary>
    public class RewardItemView : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private Image itemIcon;
        [SerializeField] private TMP_Text itemNameText;
        [SerializeField] private TMP_Text quantityText;
        [SerializeField] private GameObject quantityBadge; // Badge pour afficher la quantité

        private ItemData itemData;
        private int quantity;

        /// <summary>
        /// Configure l'affichage de l'objet
        /// </summary>
        public void Setup(ItemData data, int qty)
        {
            itemData = data;
            quantity = qty;

            if (itemIcon != null && data.sprite != null)
            {
                itemIcon.sprite = data.sprite;
            }

            if (itemNameText != null)
            {
                itemNameText.text = data.itemName;
            }

            if (quantityText != null)
            {
                quantityText.text = qty.ToString();
            }

            // Afficher le badge de quantité seulement si > 1
            if (quantityBadge != null)
            {
                quantityBadge.SetActive(qty > 1);
            }
        }

        /// <summary>
        /// Met à jour la quantité affichée
        /// </summary>
        public void UpdateQuantity(int newQuantity)
        {
            quantity = newQuantity;
            
            if (quantityText != null)
            {
                quantityText.text = newQuantity.ToString();
            }

            if (quantityBadge != null)
            {
                quantityBadge.SetActive(newQuantity > 1);
            }
        }
    }
}
