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

        public void SaveGame(bool returnToText = false)
        {
            /*SaveData saveData = new SaveData
            {
                shipStatData = new shipStatData(shipStat),
                crewData = new CrewData(crew),
                storyData = new StoryData(stories, returnToText),
                questManagerData = new QuestManagerData()
            };*/

            //Save<SaveData>(saveData, FileNewGamePath);
        }

        #region Encrypt
        public void Save<T>(T saveData, string filePath)
        {
            string json = JsonUtility.ToJson(saveData);
            string encryptedjson = useEncrypting ? Encrypt(json) : json;

            File.WriteAllText(filePath, encryptedjson);
        }

        #endregion

        #endregion

        #region Load

        public void LoadGame()
        {
            if (!HasSaveData(saveFilePath))
            {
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
            // Load ShipStat data
            shipStat.CurrentHealth = saveData.boatStatsData.currentHealth;
            shipStat.MaxHealth = saveData.boatStatsData.maxHealth;
            shipStat.CurrentAmmos = saveData.boatStatsData.currentAmmos;
            shipStat.MaxAmmos = saveData.boatStatsData.maxAmmos;
            shipStat.AmmunitionStorage = saveData.boatStatsData.ammunitionStorage;
            shipStat.FireRate = saveData.boatStatsData.fireRate;

            // Load Crew data
            //crew.employedSeconds.Clear();
            /*foreach (SecondData sd in saveData.crewData.secondsData)
            {
                LoadSecond(sd);
            }

            LoadCaptain(saveData.crewData.captainData);*/
            //crew.shipName = saveData.crewData.shipName;
            //crew.location = saveData.crewData.location;
            //crew.crewmateSalary = saveData.crewData.crewmateSalary;
            //crew.inventory = saveData.crewData.inventoryItems;
            //crew.money = saveData.crewData.money;
            //crew.CrewmateManager._crewmateDictionary = saveData.crewData.crewmateDictionary;

            /*stories.HappenedEvents = saveData.storyData.happenedEvents;
            stories._hasSeenIntro = saveData.storyData.hasSeenIntro;
            foreach (Story s in stories._stories)
            {
                if (saveData.storyData.storiesLockStatut.ContainsKey(s.GetTitle()))
                {
                    s.SetUnlocked(saveData.storyData.storiesLockStatut[s.GetTitle()]);
                }
            }
            foreach (Story s in stories._sideStories)
            {
                if (saveData.storyData.sideStoriesLockStatut.ContainsKey(s.GetTitle()))
                {
                    s.SetUnlocked(saveData.storyData.sideStoriesLockStatut[s.GetTitle()]);
                }
            }
            if (saveData.storyData.returnToText)
            {
                stories.GoToStory(saveData.storyData.storyName, saveData.storyData.passageName);
                OnLoadToText.Invoke();
            }
            //stories._unlockedLocations = saveData.storyData.unlockedLocations;
            stories._fullyOpenShop = saveData.storyData.fullyOpenShop;

            foreach (Quest q in QuestManager.Instance._currentQuests)
            {
                q.Reset();
            }
            QuestManager.Instance._currentQuests.Clear();
            foreach (int i in saveData.questManagerData.currentQuests)
            {
                QuestManager.Instance.UnlockQuest(i);
            }*/
        }
        private void LoadCaptain(CaptainData captainData)
        {
            /*crew.captain.SetHealth(captainData.health);
            crew.captain._reputations = captainData.reputations;
            crew.captain.skillsLevel = captainData.skillsLevel;
            crew.captain.skillsXp = captainData.skillsXp;
            crew.captain.effects = captainData.effects;
            crew.captain.name = captainData.name;*/
        }

        #endregion

        #endregion

        // Market
        // public void SaveMarketItems(MarketManager marketManager)
        // {
        //     MarketSaveData saveData = new MarketSaveData
        //     {
        //         marketData = new MarketData(marketManager)
        //     };
        //     string json = JsonUtility.ToJson(saveData);
        //     File.WriteAllText(marketSaveFilePath, json);
        // }
        // public void LoadMarketItems(MarketManager marketManager)
        // {
        //     if (!HasSaveData(marketSaveFilePath))
        //     {
        //         return;
        //     }

        //     string json = File.ReadAllText(marketSaveFilePath);
        //     MarketSaveData marketSaveData = JsonUtility.FromJson<MarketSaveData>(json);

        //     marketManager._marketItems = marketSaveData.marketData.marketItems;
        // }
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

    // [System.Serializable]
    // public class MarketSaveData
    // {
    //     public MarketData marketData;
    // }

    [System.Serializable]
    public class shipStatData
    {
        //public float zoneHealth;
        public float currentHealth;
        public float maxHealth;
        public int currentAmmos;
        public int maxFireAmmos;
        public int ammunitionStorage;
        public float fireRate;

        /*public shipStatData(ShipStat shipStat)
        {
            //zoneHealth = shipStat.ZoneHealth;
            currentHealth = shipStat.CurrentHealth;
            maxHealth = shipStat.MaxHealth;
            currentAmmos = shipStat.CurrentAmmos;
            maxFireAmmos = shipStat.MaxFireAmmos;
            ammunitionStorage = shipStat.AmmunitionStorage;
            fireRate = shipStat.FireRate;
        }*/
    }

   /* [System.Serializable]
    public class CrewData
    {
        public List<SecondData> secondsData;
        public CaptainData captainData;
        public string shipName;
        public string location;
        public int crewmateSalary;
        public SerializableDictionary<ItemData, int> inventoryItems;
        public int money;
        public SerializableDictionary<ERoleId, int> crewmateDictionary = new SerializableDictionary<ERoleId, int>();

        public CrewData(Crew crew)
        {
            secondsData = new List<SecondData>();
            foreach (Second s in crew.employedSeconds)
            {
                secondsData.Add(new SecondData(s));
            }
            captainData = new CaptainData(crew.GetCaptain());
            shipName = crew.shipName;
            location = crew.location;
            crewmateSalary = crew.crewmateSalary;
            //inventoryItems = crew.inventoryItems;
            money = crew.money;
            //crewmateDictionary = crew.crewmateManager.crewmateDictionary;
        }

    }*/
 
  
    [System.Serializable]
    public class QuestManagerData
    {
        public List<int> currentQuests = new List<int>();
        public QuestManagerData()
        {
            currentQuests.Clear();
            /*foreach (Quest q in QuestManager.Instance._currentQuests)
            {
                currentQuests.Add(q.Id);
            }*/
        }
    }
    // [System.Serializable]
    // public class MarketData
    // {
    //     public SerializableDictionary<ItemData, int> marketItems;
    //     public MarketData(MarketManager marketManager)
    //     {
    //         marketItems = marketManager._marketItems;
    //     }
    // }

}
