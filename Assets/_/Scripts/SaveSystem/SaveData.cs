using Narration;
using System;
using UnityEngine;

namespace SaveSystem
{
    /// <summary>
    /// Classe racine contenant TOUTES les données à sauvegarder.
    /// Cette classe est sérialisée en JSON.
    /// Aucune logique métier, uniquement des données.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        [Header("Metadata")]
        [Tooltip("Version de la sauvegarde (pour compatibilité future)")]
        public string saveVersion = "1.0";

        [Tooltip("Date et heure de la sauvegarde (format ISO)")]
        public string saveDate = "";

        [Tooltip("Nom de la sauvegarde (optionnel)")]
        public string saveName = "Save";

        [Header("Game Data")]
        [Tooltip("Données des paramètres utilisateur")]
        public SettingsSaveData settings = new SettingsSaveData();

        [Tooltip("Données du bateau")]
        public BoatSaveData boat = new BoatSaveData();

        [Tooltip("Données de l'équipage")]
        public CrewSaveData crew = new CrewSaveData();

        [Tooltip("Données de la narration")]
        public NarrativeSaveData narrative = new NarrativeSaveData();

        /// <summary>
        /// Constructeur par défaut.
        /// </summary>
        public SaveData()
        {
            saveVersion = "1.0";
            saveDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            saveName = "Save";
            settings = new SettingsSaveData();
            boat = new BoatSaveData();
            crew = new CrewSaveData();
            narrative = new NarrativeSaveData();
        }

        /// <summary>
        /// Crée une nouvelle sauvegarde avec des valeurs par défaut.
        /// </summary>
        public static SaveData CreateNew()
        {
            var saveData = new SaveData
            {
                saveVersion = "1.0",
                saveDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                saveName = "New Game"
            };

            // Les sous-objets sont déjà initialisés avec leurs valeurs par défaut
            return saveData;
        }

        /// <summary>
        /// Crée une copie complète des données de sauvegarde.
        /// </summary>
        public SaveData Clone()
        {
            var clone = new SaveData
            {
                saveVersion = this.saveVersion,
                saveDate = this.saveDate,
                saveName = this.saveName
            };

            // Cloner tous les sous-objets
            if (this.settings != null)
                clone.settings = this.settings.Clone();

            if (this.boat != null)
                clone.boat = this.boat.Clone();

            if (this.crew != null)
                clone.crew = this.crew.Clone();

            if (this.narrative != null)
                clone.narrative = this.narrative.Clone();

            return clone;
        }

        /// <summary>
        /// Valide que toutes les données sont présentes et valides.
        /// </summary>
        public bool IsValid()
        {
            if (settings == null || boat == null || crew == null || narrative == null)
                return false;

            if (string.IsNullOrEmpty(saveVersion))
                return false;

            return true;
        }

        /// <summary>
        /// Remplace l’ancienne méthode "SaveData" (interdite car même nom que le type).
        /// Copie les infos de narration depuis une source externe (IDs) vers cette sauvegarde.
        /// </summary>
        public void CaptureNarrativeState(string currentChapterID, string currentSceneID, string currentPassageID)
        {
            if (narrative == null)
                narrative = new NarrativeSaveData();

            narrative.currentChapterID = currentChapterID ?? string.Empty;
            narrative.currentSceneID = currentSceneID ?? string.Empty;
            narrative.currentPassageID = currentPassageID ?? string.Empty;

            Debug.Log($"[SAVE] Chapter={narrative.currentChapterID} Scene={narrative.currentSceneID} Passage={narrative.currentPassageID}");
        }

        public void CaptureNarrativeStateFromRuntime()
        {
            var narrationManager = UnityEngine.Object.FindObjectOfType<NarrationManager>();

            if (narrationManager == null)
            {
                Debug.LogWarning("[SAVE] No NarrationManager found");
                return;
            }

            if (narrative == null)
                narrative = new NarrativeSaveData();

            narrative.currentSceneID = narrationManager.NarrationData.CurrentSceneID ?? "";
            narrative.currentPassageID = narrationManager.NarrationData.CurrentPassageID ?? "";

            Debug.Log($"[SAVE] Scene={narrative.currentSceneID} Passage={narrative.currentPassageID}");
        }



        /// <summary>
        /// Extrait les infos de narration (IDs) depuis cette sauvegarde.
        /// </summary>
        public void ExtractNarrativeState(out string currentChapterID, out string currentSceneID, out string currentPassageID)
        {
            currentChapterID = narrative?.currentChapterID ?? string.Empty;
            currentSceneID = narrative?.currentSceneID ?? string.Empty;
            currentPassageID = narrative?.currentPassageID ?? string.Empty;

            Debug.Log($"[LOAD] Chapter={currentChapterID} Scene={currentSceneID} Passage={currentPassageID}");
        }
    }
}