using System;
using System.IO;
using UnityEngine;

namespace SaveSystem
{
    /// <summary>
    /// Gère l'écriture et la lecture des fichiers de sauvegarde JSON.
    /// Sépare la logique de fichier du SaveManager.
    /// </summary>
    public static class SaveFileHandler
    {
        /// <summary>
        /// Nom du fichier de sauvegarde par défaut.
        /// </summary>
        private const string DEFAULT_SAVE_FILE = "savegame.json";

        /// <summary>
        /// Retourne le chemin complet du fichier de sauvegarde.
        /// </summary>
        /// <param name="fileName">Nom du fichier (optionnel, utilise DEFAULT_SAVE_FILE si null)</param>
        /// <returns>Chemin complet vers le fichier de sauvegarde</returns>
        public static string GetSaveFilePath(string fileName = null)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                fileName = DEFAULT_SAVE_FILE;
            }

            return Path.Combine(Application.persistentDataPath, fileName);
        }

        /// <summary>
        /// Sauvegarde les données dans un fichier JSON.
        /// </summary>
        /// <param name="saveData">Données à sauvegarder</param>
        /// <param name="fileName">Nom du fichier (optionnel)</param>
        /// <returns>True si la sauvegarde a réussi, false sinon</returns>
        public static bool SaveToFile(SaveData saveData, string fileName = null)
        {
            if (saveData == null)
            {
                Debug.LogError("[SaveFileHandler] SaveData est null, impossible de sauvegarder.");
                return false;
            }

            try
            {
                string filePath = GetSaveFilePath(fileName);
                string directory = Path.GetDirectoryName(filePath);

                // Créer le dossier s'il n'existe pas
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Sérialiser en JSON
                string json = JsonUtility.ToJson(saveData, true);
                
                // Écrire dans le fichier
                File.WriteAllText(filePath, json);

                Debug.Log($"[SaveFileHandler] Sauvegarde réussie: {filePath}");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveFileHandler] Erreur lors de la sauvegarde: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// Charge les données depuis un fichier JSON.
        /// </summary>
        /// <param name="fileName">Nom du fichier (optionnel)</param>
        /// <returns>Données chargées, ou null si erreur</returns>
        public static SaveData LoadFromFile(string fileName = null)
        {
            try
            {
                string filePath = GetSaveFilePath(fileName);

                // Vérifier que le fichier existe
                if (!File.Exists(filePath))
                {
                    Debug.LogWarning($"[SaveFileHandler] Fichier de sauvegarde introuvable: {filePath}");
                    return null;
                }

                // Lire le fichier
                string json = File.ReadAllText(filePath);
                
                if (string.IsNullOrEmpty(json))
                {
                    Debug.LogError($"[SaveFileHandler] Fichier de sauvegarde vide: {filePath}");
                    return null;
                }

                // Désérialiser depuis JSON
                SaveData saveData = JsonUtility.FromJson<SaveData>(json);

                if (saveData == null)
                {
                    Debug.LogError($"[SaveFileHandler] Échec de la désérialisation: {filePath}");
                    return null;
                }

                // Valider les données
                if (!saveData.IsValid())
                {
                    Debug.LogWarning($"[SaveFileHandler] Données de sauvegarde invalides: {filePath}");
                    return null;
                }

                Debug.Log($"[SaveFileHandler] Chargement réussi: {filePath}");
                return saveData;
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveFileHandler] Erreur lors du chargement: {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// Vérifie si un fichier de sauvegarde existe.
        /// </summary>
        /// <param name="fileName">Nom du fichier (optionnel)</param>
        /// <returns>True si le fichier existe, false sinon</returns>
        public static bool SaveFileExists(string fileName = null)
        {
            string filePath = GetSaveFilePath(fileName);
            return File.Exists(filePath);
        }

        /// <summary>
        /// Supprime un fichier de sauvegarde.
        /// </summary>
        /// <param name="fileName">Nom du fichier (optionnel)</param>
        /// <returns>True si la suppression a réussi, false sinon</returns>
        public static bool DeleteSaveFile(string fileName = null)
        {
            try
            {
                string filePath = GetSaveFilePath(fileName);

                if (!File.Exists(filePath))
                {
                    Debug.LogWarning($"[SaveFileHandler] Fichier introuvable pour suppression: {filePath}");
                    return false;
                }

                File.Delete(filePath);
                Debug.Log($"[SaveFileHandler] Fichier supprimé: {filePath}");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveFileHandler] Erreur lors de la suppression: {e.Message}");
                return false;
            }
        }
    }
}

