using UnityEngine;
using Narration;

namespace SaveSystem
{
    /// <summary>
    /// Exemple d'intégration du système de sauvegarde pour le bateau.
    /// Implémente ISaveable pour sauvegarder/charger les données du bateau.
    /// Convertit les données du jeu (ResourceManager, Money, BoatStatsManager, etc.) vers SaveData.
    /// </summary>
    public class BoatSaveAdapter : MonoBehaviour, ISaveable
    {
        [Header("References")]
        [Tooltip("Référence au ResourceManager (sera trouvé automatiquement si null)")]
        [SerializeField] private ResourceManager resourceManager;
        
        [Tooltip("ID du type de bateau actuel (nom du ScriptableObject)")]
        [SerializeField] private string currentBoatTypeID = "BasicBoat";

        [Header("Boat State")]
        [Tooltip("Points de vie actuels du bateau")]
        [SerializeField] private int currentHealth = 100;
        
        [Tooltip("Points de vie maximum du bateau")]
        [SerializeField] private int maxHealth = 100;
        
        [Tooltip("Niveau d'inondation (0-100)")]
        [SerializeField] private int floodLevel = 0;

        [Header("Battle Stats")]
        [Tooltip("Nombre de batailles menées")]
        [SerializeField] private int battlesFought = 0;
        
        [Tooltip("Nombre de batailles gagnées")]
        [SerializeField] private int battlesWon = 0;
        
        [Tooltip("Nombre de batailles perdues")]
        [SerializeField] private int battlesLost = 0;

        private void Awake()
        {
            // Trouver ResourceManager si non assigné
            if (resourceManager == null)
            {
                resourceManager = ResourceManager.Instance;
            }
        }

        /// <summary>
        /// Sauvegarde les données du bateau dans SaveData.
        /// </summary>
        public void SaveData(SaveData data)
        {
            if (data == null || data.boat == null)
            {
                Debug.LogError("[BoatSaveAdapter] SaveData ou boat est null");
                return;
            }

            // Type de bateau
            data.boat.boatTypeID = currentBoatTypeID;

            // Santé
            data.boat.currentHealth = currentHealth;
            data.boat.maxHealth = maxHealth;
            data.boat.floodLevel = floodLevel;

            // Statistiques de batailles
            data.boat.battlesFought = battlesFought;
            data.boat.battlesWon = battlesWon;
            data.boat.battlesLost = battlesLost;

            // Ressources depuis ResourceManager
            if (resourceManager != null)
            {
                data.boat.planks = resourceManager.totalPlanks;
                data.boat.waterBuckets = resourceManager.totalWaterBuckets;
                data.boat.cannonballs = resourceManager.totalCannonballs;
            }

            // Or depuis Money
            data.boat.gold = Money.GetMoney();

            // Inventaire depuis InventoryManager
            if (InventoryManager.Instance != null)
            {
                var inventory = InventoryManager.Instance.GetInventory();
                if (inventory != null && inventory.items != null)
                {
                    data.boat.inventoryItems.Clear();
                    foreach (var item in inventory.items)
                    {
                        if (item != null && item.quantity > 0)
                        {
                            data.boat.inventoryItems[item.id] = item.quantity;
                        }
                    }
                }
            }

            // Stats du bateau depuis BoatStatsManager
            var allLevels = BoatStatsManager.GetAllLevels();
            if (allLevels != null)
            {
                data.boat.boatStatLevels.Clear();
                foreach (var kvp in allLevels)
                {
                    data.boat.boatStatLevels[kvp.Key.ToString()] = kvp.Value;
                }
            }
        }

        /// <summary>
        /// Charge les données du bateau depuis SaveData.
        /// </summary>
        public void LoadData(SaveData data)
        {
            if (data == null || data.boat == null)
            {
                Debug.LogWarning("[BoatSaveAdapter] SaveData ou boat est null, utilisation des valeurs par défaut");
                return;
            }

            // Type de bateau
            currentBoatTypeID = data.boat.boatTypeID;

            // Santé
            currentHealth = data.boat.currentHealth;
            maxHealth = data.boat.maxHealth;
            floodLevel = data.boat.floodLevel;

            // Statistiques de batailles
            battlesFought = data.boat.battlesFought;
            battlesWon = data.boat.battlesWon;
            battlesLost = data.boat.battlesLost;

            // Ressources vers ResourceManager
            if (resourceManager != null)
            {
                resourceManager.totalPlanks = data.boat.planks;
                resourceManager.totalWaterBuckets = data.boat.waterBuckets;
                resourceManager.totalCannonballs = data.boat.cannonballs;
            }

            // Or vers Money (on ne peut pas directement modifier Money, donc on utilise AddMoney)
            int currentGold = Money.GetMoney();
            int targetGold = data.boat.gold;
            int difference = targetGold - currentGold;
            if (difference > 0)
            {
                Money.AddMoney(difference);
            }
            // Note: Money ne permet pas de retirer directement, donc on ne peut que ajouter

            // Inventaire vers InventoryManager
            if (InventoryManager.Instance != null && data.boat.inventoryItems != null)
            {
                // Vider l'inventaire actuel
                InventoryManager.Instance.ClearSave();
                
                // Ajouter tous les items sauvegardés
                foreach (var kvp in data.boat.inventoryItems)
                {
                    if (!string.IsNullOrEmpty(kvp.Key) && kvp.Value > 0)
                    {
                        InventoryManager.Instance.AddItem(kvp.Key, kvp.Value);
                    }
                }
            }

            // Stats du bateau vers BoatStatsManager
            if (data.boat.boatStatLevels != null)
            {
                foreach (var kvp in data.boat.boatStatLevels)
                {
                    if (System.Enum.TryParse<BoatStatType>(kvp.Key, out var statType))
                    {
                        BoatStatsManager.SetLevel(statType, kvp.Value);
                    }
                }
            }
        }

        // Méthodes publiques pour modifier les données depuis d'autres scripts
        public void SetHealth(int current, int max) { currentHealth = current; maxHealth = max; }
        public void SetFloodLevel(int level) { floodLevel = Mathf.Clamp(level, 0, 100); }
        public void RecordBattle(bool won) { battlesFought++; if (won) battlesWon++; else battlesLost++; }
        public void SetBoatType(string boatTypeID) { currentBoatTypeID = boatTypeID; }
    }
}

