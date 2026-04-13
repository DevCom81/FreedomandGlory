using System;
using System.Collections.Generic;
using UnityEngine;

namespace SaveSystem
{
    /// <summary>
    /// Contient toutes les données de la narration à sauvegarder.
    /// Aucune logique métier, uniquement des données.
    /// Les ScriptableObjects sont référencés par ID/string, jamais directement.
    /// </summary>
    [Serializable]
    public class NarrativeSaveData
    {
        [Header("Chapter")]
        [Tooltip("ID du chapitre actuel (correspond au nom du SO_ChapterData)")]
        public string currentChapterID = "";
        
        [Tooltip("ID de la scène actuelle dans le chapitre")]
        public string currentSceneID = "";
        
        [Tooltip("ID du passage actuel dans la scène")]
        public string currentPassageID = "";

        [Header("Choices")]
        [Tooltip("Dictionnaire des choix narratifs effectués (clé = passageID du choix, valeur = passageID choisi)")]
        public SerializableDictionary<string, string> narrativeChoices = new SerializableDictionary<string, string>();

        [Header("Battle Results")]
        [Tooltip("Résultat de la dernière bataille (0=NOT_STARTED, 1=VICTORY, 2=DEFEAT)")]
        public int lastBattleResult = 0;
        
        [Tooltip("ID du passage de victoire (si bataille gagnée)")]
        public string victoryPassageID = "";
        
        [Tooltip("ID du passage de défaite (si bataille perdue)")]
        public string defeatPassageID = "";

        [Header("ScriptableObject References")]
        [Tooltip("ID du SO_NarrationData utilisé (nom du fichier .asset)")]
        public string narrationDataID = "";
        
        [Tooltip("ID du SO_BattleResult utilisé (nom du fichier .asset)")]
        public string battleResultID = "";
        
        [Tooltip("Liste des chapters débloqués (IDs)")]
        public List<string> unlockedChapterIDs = new List<string>();


        /// <summary>
        /// Constructeur par défaut.
        /// </summary>
        public NarrativeSaveData()
        {
            currentChapterID = "";
            currentSceneID = "";
            currentPassageID = "";
            narrativeChoices = new SerializableDictionary<string, string>();
            lastBattleResult = 0;
            victoryPassageID = "";
            defeatPassageID = "";
            narrationDataID = "";
            battleResultID = "";
            unlockedChapterIDs = new List<string>();
        }

        /// <summary>
        /// Ajoute un choix narratif.
        /// </summary>
        public void AddChoice(string choicePassageID, string chosenPassageID)
        {
            if (!string.IsNullOrEmpty(choicePassageID) && !string.IsNullOrEmpty(chosenPassageID))
            {
                if (narrativeChoices == null)
                {
                    narrativeChoices = new SerializableDictionary<string, string>();
                }
                narrativeChoices[choicePassageID] = chosenPassageID;
            }
        }

        /// <summary>
        /// Réinitialise tous les choix narratifs.
        /// </summary>
        public void ResetChoices()
        {
            if (narrativeChoices != null)
            {
                narrativeChoices.Clear();
            }
        }

        /// <summary>
        /// Crée une copie des données de narration.
        /// </summary>
        public NarrativeSaveData Clone()
        {
            var clone = new NarrativeSaveData
            {
                currentChapterID = this.currentChapterID,
                currentSceneID = this.currentSceneID,
                currentPassageID = this.currentPassageID,
                lastBattleResult = this.lastBattleResult,
                victoryPassageID = this.victoryPassageID,
                defeatPassageID = this.defeatPassageID,
                narrationDataID = this.narrationDataID,
                battleResultID = this.battleResultID
            };

            // Copier le dictionnaire des choix
            if (this.narrativeChoices != null)
            {
                clone.narrativeChoices = new SerializableDictionary<string, string>();
                foreach (var kvp in this.narrativeChoices)
                {
                    clone.narrativeChoices[kvp.Key] = kvp.Value;
                }
            }

            if (this.unlockedChapterIDs != null)
            {
                clone.unlockedChapterIDs = new List<string>(this.unlockedChapterIDs);
            }

            return clone;
        }
    }
}

