using System;
using System.Collections.Generic;
using UnityEngine;

namespace SaveSystem
{
    /// <summary>
    /// Contient toutes les données du bateau à sauvegarder.
    /// Aucune logique métier, uniquement des données.
    /// </summary>
    [Serializable]
    public class BoatSaveData
    {
        [Header("Boat Type")]
        [Tooltip("ID du type de bateau (correspond au nom du ScriptableObject)")]
        public string boatTypeID = "BasicBoat";

        [Header("Health")]
        [Tooltip("Points de vie actuels du bateau")]
        public int currentHealth = 100;
        
        [Tooltip("Points de vie maximum du bateau")]
        public int maxHealth = 100;
        
        [Tooltip("Niveau d'inondation actuel (0-100)")]
        public int floodLevel = 0;

        [Header("Battles")]
        [Tooltip("Nombre total de batailles menées")]
        public int battlesFought = 0;
        
        [Tooltip("Nombre de batailles gagnées")]
        public int battlesWon = 0;
        
        [Tooltip("Nombre de batailles perdues")]
        public int battlesLost = 0;

        [Header("Resources")]
        [Tooltip("Nombre de planches")]
        public int planks = 0;
        
        [Tooltip("Nombre de sceaux d'eau")]
        public int waterBuckets = 0;
        
        [Tooltip("Nombre de boulets de canon")]
        public int cannonballs = 0;
        
        [Tooltip("Quantité de vivres")]
        public int food = 0;
        
        [Tooltip("Quantité d'or")]
        public int gold = 0;

        [Header("Inventory Items")]
        [Tooltip("Liste des IDs des objets échangeables possédés (clé = itemID, valeur = quantité)")]
        public SerializableDictionary<string, int> inventoryItems = new SerializableDictionary<string, int>();

        [Header("Boat Stats")]
        [Tooltip("Niveaux des stats du bateau (clé = nom de la stat, valeur = niveau)")]
        public SerializableDictionary<string, int> boatStatLevels = new SerializableDictionary<string, int>();

        /// <summary>
        /// Constructeur par défaut avec valeurs par défaut.
        /// </summary>
        public BoatSaveData()
        {
            boatTypeID = "BasicBoat";
            currentHealth = 100;
            maxHealth = 100;
            floodLevel = 0;
            battlesFought = 0;
            battlesWon = 0;
            battlesLost = 0;
            planks = 0;
            waterBuckets = 0;
            cannonballs = 0;
            food = 0;
            gold = 0;
            inventoryItems = new SerializableDictionary<string, int>();
            boatStatLevels = new SerializableDictionary<string, int>();
        }

        /// <summary>
        /// Crée une copie des données du bateau.
        /// </summary>
        public BoatSaveData Clone()
        {
            var clone = new BoatSaveData
            {
                boatTypeID = this.boatTypeID,
                currentHealth = this.currentHealth,
                maxHealth = this.maxHealth,
                floodLevel = this.floodLevel,
                battlesFought = this.battlesFought,
                battlesWon = this.battlesWon,
                battlesLost = this.battlesLost,
                planks = this.planks,
                waterBuckets = this.waterBuckets,
                cannonballs = this.cannonballs,
                food = this.food,
                gold = this.gold
            };

            // Copier le dictionnaire des items
            if (this.inventoryItems != null)
            {
                clone.inventoryItems = new SerializableDictionary<string, int>();
                foreach (var kvp in this.inventoryItems)
                {
                    clone.inventoryItems[kvp.Key] = kvp.Value;
                }
            }

            // Copier le dictionnaire des stats
            if (this.boatStatLevels != null)
            {
                clone.boatStatLevels = new SerializableDictionary<string, int>();
                foreach (var kvp in this.boatStatLevels)
                {
                    clone.boatStatLevels[kvp.Key] = kvp.Value;
                }
            }

            return clone;
        }
    }
}

