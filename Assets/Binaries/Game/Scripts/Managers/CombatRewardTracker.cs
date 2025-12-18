using System;
using System.Collections.Generic;
using InventoryManagement;
using UnityEngine;

namespace CrewManagement
{
    /// <summary>
    /// Classe pour tracker les objets reçus lors des victoires en combat
    /// </summary>
    [Serializable]
    public class CombatReward
    {
        public DateTime timestamp;
        public string enemyName;
        public List<RewardItem> items = new List<RewardItem>();

        public CombatReward(string enemyName)
        {
            this.enemyName = enemyName;
            this.timestamp = DateTime.Now;
        }
    }

    [Serializable]
    public class RewardItem
    {
        public string itemId;
        public int quantity;
        public ItemData itemData; // Sera rempli lors de l'affichage

        public RewardItem(string itemId, int quantity)
        {
            this.itemId = itemId;
            this.quantity = quantity;
        }
    }

    /// <summary>
    /// Manager pour tracker les récompenses de combat
    /// </summary>
    public class CombatRewardTracker : MonoBehaviour
    {
        private static CombatRewardTracker _instance;
        public static CombatRewardTracker Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("CombatRewardTracker");
                    _instance = go.AddComponent<CombatRewardTracker>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        [SerializeField] private List<CombatReward> combatRewards = new List<CombatReward>();
        private CombatReward currentCombatReward;

        public List<CombatReward> CombatRewards => combatRewards;

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Démarre le tracking pour un nouveau combat
        /// </summary>
        public void StartCombatTracking(string enemyName)
        {
            currentCombatReward = new CombatReward(enemyName);
        }

        /// <summary>
        /// Ajoute un objet reçu lors du combat en cours
        /// </summary>
        public void AddRewardItem(string itemId, int quantity)
        {
            if (currentCombatReward == null)
            {
                // Si pas de combat en cours, créer un combat anonyme
                currentCombatReward = new CombatReward("Unknown");
            }

            // Vérifier si l'objet existe déjà dans la liste
            RewardItem existingItem = currentCombatReward.items.Find(item => item.itemId == itemId);
            if (existingItem != null)
            {
                existingItem.quantity += quantity;
            }
            else
            {
                currentCombatReward.items.Add(new RewardItem(itemId, quantity));
            }
        }

        /// <summary>
        /// Finalise le tracking et sauvegarde les récompenses si victoire
        /// </summary>
        public void EndCombatTracking(bool isVictory)
        {
            if (currentCombatReward != null && isVictory && currentCombatReward.items.Count > 0)
            {
                combatRewards.Add(currentCombatReward);
            }
            currentCombatReward = null;
        }

        /// <summary>
        /// Récupère les objets reçus lors de la dernière victoire
        /// </summary>
        public CombatReward GetLastVictoryRewards()
        {
            if (combatRewards.Count > 0)
            {
                return combatRewards[combatRewards.Count - 1];
            }
            return null;
        }

        /// <summary>
        /// Récupère tous les objets uniques reçus lors de toutes les victoires
        /// </summary>
        public Dictionary<string, int> GetAllUniqueRewards()
        {
            Dictionary<string, int> uniqueRewards = new Dictionary<string, int>();
            
            foreach (CombatReward reward in combatRewards)
            {
                foreach (RewardItem item in reward.items)
                {
                    if (uniqueRewards.ContainsKey(item.itemId))
                    {
                        uniqueRewards[item.itemId] += item.quantity;
                    }
                    else
                    {
                        uniqueRewards[item.itemId] = item.quantity;
                    }
                }
            }
            
            return uniqueRewards;
        }

        /// <summary>
        /// Vide toutes les récompenses trackées
        /// </summary>
        public void ClearAllRewards()
        {
            combatRewards.Clear();
        }
    }
}
