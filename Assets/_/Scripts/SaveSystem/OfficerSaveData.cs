using System;
using System.Collections.Generic;
using UnityEngine;

namespace SaveSystem
{
    /// <summary>
    /// Contient les données sauvegardées d'un officier unique.
    /// Aucune logique métier, uniquement des données.
    /// </summary>
    [Serializable]
    public class OfficerSaveData
    {
        [Header("Identification")]
        [Tooltip("ID unique de l'officier (correspond à l'enum Character)")]
        public string officerID = "";
        
        [Tooltip("Nom de l'officier")]
        public string officerName = "";

        [Header("Statistics")]
        [Tooltip("Niveaux des compétences (clé = nom de la stat, valeur = niveau)")]
        public SerializableDictionary<string, int> skillLevels = new SerializableDictionary<string, int>();

        [Tooltip("XP par compétence (clé = nom de la stat, valeur = XP)")]
        public SerializableDictionary<string, int> skillXP = new SerializableDictionary<string, int>();

        [Header("Progression")]
        [Tooltip("Compétence passive débloquée (true si débloquée)")]
        public bool passiveAbilityUnlocked = false;

        [Tooltip("XP actuelle de l'officier")]
        public int currentXP = 0;

        [Tooltip("Moral de l'officier (0-100)")]
        public int morale = 100;

        /// <summary>
        /// Constructeur par défaut.
        /// </summary>
        public OfficerSaveData()
        {
            officerID = "";
            officerName = "";
            skillLevels = new SerializableDictionary<string, int>();
            skillXP = new SerializableDictionary<string, int>();
            passiveAbilityUnlocked = false;
            currentXP = 0;
            morale = 100;
        }

        /// <summary>
        /// Constructeur avec paramètres de base.
        /// </summary>
        public OfficerSaveData(string id, string name)
        {
            officerID = id;
            officerName = name;
            skillLevels = new SerializableDictionary<string, int>();
            skillXP = new SerializableDictionary<string, int>();
            passiveAbilityUnlocked = false;
            currentXP = 0;
            morale = 100;
        }

        /// <summary>
        /// Crée une copie des données de l'officier.
        /// </summary>
        public OfficerSaveData Clone()
        {
            var clone = new OfficerSaveData
            {
                officerID = this.officerID,
                officerName = this.officerName,
                passiveAbilityUnlocked = this.passiveAbilityUnlocked,
                currentXP = this.currentXP,
                morale = this.morale
            };

            if (this.skillLevels != null)
            {
                clone.skillLevels = new SerializableDictionary<string, int>();
                foreach (var kvp in this.skillLevels)
                    clone.skillLevels[kvp.Key] = kvp.Value;
            }

            if (this.skillXP != null)
            {
                clone.skillXP = new SerializableDictionary<string, int>();
                foreach (var kvp in this.skillXP)
                    clone.skillXP[kvp.Key] = kvp.Value;
            }

            return clone;
        }
    }
}

