using System.IO;
using UnityEngine;
using CrewManagement;
using System.Collections.Generic;
using StoryManager;
using System.Security.Cryptography;
using Quests;
using UnityEngine.Events;
using System.Text;
using System;
using InventoryManagement;
using Boat;
using Boat.Data;
using Attributes;
using Dialogue;


namespace Managers {
    public class SaveManager : Manager<SaveManager>
    {
        #region Fields

        // Utilities Keys
        private static readonly string key = "ABCDEFGHIJKLMNOP"; // 16 char AES-128 / 32 char AES-256
        private static readonly string iv = "ABCDEFGHIJKLMNOP"; // 16 char

        [Header("Data to save")]
        //[SerializeField] private StoryData stories;
        [SerializeField] private BoatStats shipStat; // Reference to the ShipStat ScriptableObject
        [SerializeField] private Crew crew; // Reference to the Crew ScriptableObject
        [SerializeField] private SO_Dialogue dialogue;
        [SerializeField] private bool useEncrypting = true;

        [Header("File & Folder Data")]
        [SerializeField] private TextAsset startSave;
        [SerializeField] private string folderName = "Save";
        [SerializeField] private string newGameFileName = "NewGame";
        [SerializeField] private string saveFormat = "json";

        // Paths
        private string folderPath;
        private string saveFilePath;
        private string marketSaveFilePath;

        #endregion

        #region Properties

        public string NewGameFileName { get => newGameFileName + "." + saveFormat; }

        public string FolderPath { get => folderPath; }

        public string FileNewGamePath { get => saveFilePath; }

        #endregion

        #region Events

        public UnityEvent OnLoadToText = new UnityEvent();

        #endregion

        [Button("Save")]
        public void SaveGame()
        {
            folderPath = Path.Combine(Application.persistentDataPath, folderName);
            saveFilePath = Path.Combine(folderPath, NewGameFileName);
            marketSaveFilePath = Path.Combine(folderPath, "savegameMarket.json");
            Debug.Log(saveFilePath);
            SaveData saveData = new SaveData
            {
                boatStatsData = shipStat.BoatStatsData,
                crewData = crew.data,
                dialogueManagerData = dialogue.data, // WARNING : Need To Create a scriptable object for the dialogue manager, if we try to save without instantiate it, it will crash
            };

            Save<SaveData>(saveData, FileNewGamePath);
        }

        private void OnEnable()
        {
            folderPath = Path.Combine(Application.persistentDataPath, folderName);
            saveFilePath = Path.Combine(folderPath, NewGameFileName);
            marketSaveFilePath = Path.Combine(folderPath, "savegameMarket.json");
        }

        private void CreateNewGameSave()
        {
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            startSave = Resources.Load<TextAsset>(newGameFileName);

            if (startSave != null)
            {
                if(!File.Exists(saveFilePath)){
                    File.Delete(saveFilePath);
                }
                Debug.Log("Create File");

                File.WriteAllText(FileNewGamePath, useEncrypting ? Encrypt(startSave.text) : startSave.text);

            }
            else
            {
                Debug.LogError($"Le fichier {newGameFileName}.{saveFormat} est introuvable dans Resources !");
            }
        }

        public bool HasSaveData(string path)
        {
            //Debug.Log(saveFilePath);
            return File.Exists(path);
        }
        public bool HasSaveData()
        {
            //Debug.Log(saveFilePath);
            return File.Exists(FileNewGamePath);
        }

        #region Save Methods

      

        #endregion

        #region Load

        public void LoadGame()
        {
            if (!HasSaveData(saveFilePath))
            {
                LoadNewGame();
                return;
            }
            SaveData saveData = Load<SaveData>(saveFilePath);
            LoadSaveData(saveData);
        }

        public void LoadNewGame()
        {
            CreateNewGameSave();
            SaveData saveData = Load<SaveData>(FileNewGamePath);
            LoadSaveData(saveData);
        }

        #region Decrypt

        public T Load<T>(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Debug.LogWarning("Aucune sauvegarde trouv�e !");
                return default;
            }

            string encryptedjson = File.ReadAllText(filePath);
            string json = useEncrypting ? Decrypt(encryptedjson) : encryptedjson;
            return JsonUtility.FromJson<T>(json);
        }

        #endregion

        #region Data

        private void LoadSaveData(SaveData saveData)
        {
            shipStat.BoatStatsData = saveData.boatStatsData;
            crew.data = saveData.crewData;
            dialogue.data = saveData.dialogueManagerData;
        }


        #endregion

        #endregion

 
        public void ResetGame()
        {
            if (File.Exists(saveFilePath))
            {
                File.Delete(saveFilePath);
            }
            if (File.Exists(marketSaveFilePath))
            {
                File.Delete(marketSaveFilePath);
            }
        }

        #region EncryptSave
        public void Save<T>(T saveData, string filePath)
        {
            string json = JsonUtility.ToJson(saveData);
            string encryptedjson = useEncrypting ? Encrypt(json) : json;

            File.WriteAllText(filePath, encryptedjson);
        }

        #endregion


        #region Crypto

        private string Encrypt(string plainText)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = Encoding.UTF8.GetBytes(iv);

                using (MemoryStream ms = new MemoryStream())
                using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                using (StreamWriter writer = new StreamWriter(cs))
                {
                    writer.Write(plainText);
                    writer.Close();
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        private string Decrypt(string cipherText)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = Encoding.UTF8.GetBytes(iv);

                using (MemoryStream ms = new MemoryStream(Convert.FromBase64String(cipherText)))
                using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
                using (StreamReader reader = new StreamReader(cs))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        #endregion
    }

    [System.Serializable]
    public class SaveData
    {
        public BoatStatsData boatStatsData;
        public CrewData crewData;
        public DialogueManagerData dialogueManagerData;
    }
}
