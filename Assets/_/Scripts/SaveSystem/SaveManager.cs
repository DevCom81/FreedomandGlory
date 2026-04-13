using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SaveSystem
{
    /// <summary>
    /// Manager principal du système de sauvegarde.
    /// Singleton qui gère toutes les opérations de sauvegarde/chargement.
    /// Appelle automatiquement tous les objets implémentant ISaveable.
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        /// <summary>
        /// Instance singleton du SaveManager.
        /// </summary>
        public static SaveManager Instance { get; private set; }

        [Header("Save Settings")]
        [Tooltip("Nom du fichier de sauvegarde par défaut")]
        [SerializeField] private string defaultSaveFileName = "savegame.json";

        [Tooltip("Sauvegarder automatiquement à certaines actions")]
        [SerializeField] private bool autoSave = true;

        /// <summary>
        /// Données de sauvegarde actuelles en mémoire.
        /// </summary>
        private SaveData currentSaveData;

        /// <summary>
        /// Liste de tous les objets ISaveable dans la scène.
        /// </summary>
        private List<ISaveable> saveableObjects = new List<ISaveable>();

        /// <summary>
        /// Buffer pour le chargement de scene a partir de la narration
        /// </summary>
        /// public string PendingChapterID;
        [NonSerialized]public string PendingChapterID;
        [NonSerialized] public string PendingSceneID;
        [NonSerialized] public string PendingPassageID;

        public bool HasLoadedGame { get; private set; }

        private void Awake()
        {
            // Singleton pattern
            if (Instance && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Initialiser avec des données vides
            currentSaveData = SaveData.CreateNew();
        }

        private void Start()
        {
            // Trouver tous les objets ISaveable dans la scène
            RefreshSaveableObjects();
        }
        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        /// <summary>
        /// Rafraîchit la liste des objets ISaveable dans la scène.
        /// </summary>
        public void RefreshSaveableObjects()
        {
            saveableObjects.Clear();
            saveableObjects.AddRange(FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
                .Where(mb => mb is ISaveable).Cast<ISaveable>());
            Debug.Log($"[SaveManager] {saveableObjects.Count} objet(s) ISaveable trouvé(s)");
        }

        /// <summary>
        /// Enregistre un objet ISaveable manuellement.
        /// </summary>
        public void RegisterSaveable(ISaveable saveable)
        {
            if (saveable != null && !saveableObjects.Contains(saveable))
                saveableObjects.Add(saveable);
        }

        /// <summary>
        /// Désenregistre un objet ISaveable.
        /// </summary>
        public void UnregisterSaveable(ISaveable saveable)
        {
            if (saveable != null) saveableObjects.Remove(saveable);
        }

        /// <summary>
        /// Sauvegarde toutes les données du jeu.
        /// </summary>
        /// <param name="fileName">Nom du fichier (optionnel, utilise defaultSaveFileName si null)</param>
        /// <returns>True si la sauvegarde a réussi</returns>
        public bool Save(string fileName = null)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                fileName = defaultSaveFileName;
            }

            // Créer une nouvelle structure de sauvegarde
            currentSaveData = SaveData.CreateNew();
            currentSaveData.saveName = fileName;

            // Demander à tous les objets ISaveable de sauvegarder leurs données
            foreach (var saveable in saveableObjects)
            {
                if (saveable == null) continue;
                try { saveable.SaveData(currentSaveData); }
                catch (System.Exception e) { Debug.LogError($"[SaveManager] Erreur sauvegarde: {e.Message}"); }
            }

            currentSaveData.CaptureNarrativeStateFromRuntime();

            // Sauvegarder dans le fichier
            bool success = SaveFileHandler.SaveToFile(currentSaveData, fileName);
            
            if (success)
            {
                Debug.Log($"[SaveManager] Sauvegarde complète réussie: {fileName}");
            }

            return success;
        }

        /// <summary>
        /// Charge toutes les données du jeu depuis un fichier.
        /// </summary>
        /// <param name="fileName">Nom du fichier (optionnel)</param>
        /// <returns>True si le chargement a réussi</returns>
        public bool Load(string fileName = null)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                fileName = defaultSaveFileName;
            }

            // Charger depuis le fichier
            SaveData loadedData = SaveFileHandler.LoadFromFile(fileName);
            
            if (loadedData == null)
            {
                Debug.LogError($"[SaveManager] Échec du chargement: {fileName}");
                return false;
            }

            // Stocker les données chargées
            currentSaveData = loadedData;

            // Rafraîchir la liste des objets ISaveable (au cas où on a changé de scène)
            RefreshSaveableObjects();

            // Demander à tous les objets ISaveable de charger leurs données
            foreach (var saveable in saveableObjects)
            {
                if (saveable == null) continue;
                try { saveable.LoadData(currentSaveData); }
                catch (System.Exception e) { Debug.LogError($"[SaveManager] Erreur chargement: {e.Message}"); }
            }

            Debug.Log($"[SaveManager] Chargement complet réussi: {fileName}");
            HasLoadedGame = true;
            return true;
        }

        /// <summary>
        /// Crée une nouvelle partie (réinitialise toutes les données).
        /// </summary>
        public void NewGame()
        {
            // Créer de nouvelles données par défaut
            currentSaveData = SaveData.CreateNew();
            currentSaveData.saveName = "New Game";

            // Rafraîchir la liste des objets ISaveable
            RefreshSaveableObjects();

            // Appliquer les nouvelles données à tous les objets
            foreach (var saveable in saveableObjects)
            {
                if (saveable == null) continue;
                try { saveable.LoadData(currentSaveData); }
                catch (System.Exception e) { Debug.LogError($"[SaveManager] Erreur NewGame: {e.Message}"); }
            }

            Debug.Log("[SaveManager] Nouvelle partie créée");
        }

        /// <summary>
        /// Retourne les données de sauvegarde actuelles (sans charger depuis le fichier).
        /// </summary>
        public SaveData GetCurrentSaveData() => currentSaveData?.Clone();

        /// <summary>
        /// Vérifie si un fichier de sauvegarde existe.
        /// </summary>
        public bool SaveExists(string fileName = null) => 
            SaveFileHandler.SaveFileExists(string.IsNullOrEmpty(fileName) ? defaultSaveFileName : fileName);

        /// <summary>
        /// Supprime un fichier de sauvegarde.
        /// </summary>
        public bool DeleteSave(string fileName = null) => 
            SaveFileHandler.DeleteSaveFile(string.IsNullOrEmpty(fileName) ? defaultSaveFileName : fileName);

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!HasLoadedGame)
                return;

            // Reset immédiatement pour éviter de re-appliquer les données sauvegardées
            // sur les scènes suivantes (ex: aller en combat puis revenir en narration).
            HasLoadedGame = false;

            RefreshSaveableObjects();

            foreach (var saveable in saveableObjects)
            {
                if (saveable == null) continue;

                try { saveable.LoadData(currentSaveData); }
                catch (System.Exception e)
                {
                    Debug.LogError($"[SaveManager] Erreur re-load scene: {e.Message}");
                }
            }
        }
    }
}

