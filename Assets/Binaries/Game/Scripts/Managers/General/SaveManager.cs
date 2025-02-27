using System.IO;
using UnityEngine;
using CrewManagement;
using Stat;
using Inventory;
using System.Collections.Generic;
using StoryManager;
using System.Security.Cryptography;
using Quests;
using UnityEngine.Events;
using System.Text;
using System;
using UnityEngine.InputSystem;
using Managers_Legacy;


namespace Managers {
    public class SaveManager : Manager<SaveManager>
    {
        #region Fields

        // Utilities Keys
        private static readonly string key = "ABCDEFGHIJKLMNOP"; // 16 char AES-128 / 32 char AES-256
        private static readonly string iv = "ABCDEFGHIJKLMNOP"; // 16 char

        [Header("Data to save")]
        [SerializeField] private StoriesData _stories;
        [SerializeField] private ShipStat _shipStat; // Reference to the ShipStat ScriptableObject
        [SerializeField] private Crew _crew; // Reference to the Crew ScriptableObject
        [SerializeField] private bool useEncrypting = true;

        [Header("File & Folder Data")]
        [SerializeField] private TextAsset _startSave;
        [SerializeField] private string folderName = "Save";
        [SerializeField] private string newGameFileName = "NewGame";
        [SerializeField] private string saveFormat = "json";

        // Paths
        private string folderPath;
        private string _saveFilePath;
        private string _marketSaveFilePath;

        #endregion

        #region Properties

        public string NewGameFileName { get => newGameFileName + "." + saveFormat; }

        public string FolderPath { get => folderPath; }

        public string FileNewGamePath { get => _saveFilePath; }

        #endregion

        #region Events

        public UnityEvent _OnLoadToText = new UnityEvent();

        #endregion

        private void OnEnable()
        {
            folderPath = Path.Combine(Application.persistentDataPath, folderName);
            _saveFilePath = Path.Combine(folderPath, NewGameFileName);
            _marketSaveFilePath = Path.Combine(folderPath, "savegameMarket.json");
        }

        private void CreateNewGameSave()
        {
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            _startSave = Resources.Load<TextAsset>(newGameFileName);

            if (_startSave != null)
            {
                if(!File.Exists(_saveFilePath)){
                    File.Delete(_saveFilePath);
                }
                Debug.Log("Create File");

                File.WriteAllText(FileNewGamePath, useEncrypting ? Encrypt(_startSave.text) : _startSave.text);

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
            return File.Exists(_saveFilePath);
        }

        #region Save Methods

        public void SaveGame(bool returnToText = false)
        {
            SaveData saveData = new SaveData
            {
                _shipStatData = new shipStatData(_shipStat),
                _crewData = new CrewData(_crew),
                _storyData = new StoryData(_stories, returnToText),
                _questManagerData = new QuestManagerData()
            };

            Save<SaveData>(saveData, FileNewGamePath);
        }

        #region Encrypt
        public void Save<T>(T _saveData, string _filePath)
        {
            string json = JsonUtility.ToJson(_saveData);
            string encrypted_json = useEncrypting ? Encrypt(json) : json;

            File.WriteAllText(_filePath, encrypted_json);
        }

        #endregion

        #endregion

        #region Load

        public void LoadGame()
        {
            if (!HasSaveData(_saveFilePath))
            {
                return;
            }
            SaveData saveData = Load<SaveData>(_saveFilePath);
            LoadSaveData(saveData);
        }

        public void LoadNewGame()
        {
            CreateNewGameSave();
            SaveData saveData = Load<SaveData>(FileNewGamePath);
            LoadSaveData(saveData);
        }

        #region Decrypt

        public T Load<T>(string _filePath)
        {
            if (!File.Exists(_filePath))
            {
                Debug.LogWarning("Aucune sauvegarde trouvée !");
                return default;
            }

            string encrypted_json = File.ReadAllText(_filePath);
            string json = useEncrypting ? Decrypt(encrypted_json) : encrypted_json;
            return JsonUtility.FromJson<T>(json);
        }

        #endregion

        #region Data

        private void LoadSaveData(SaveData saveData)
        {
            // Load ShipStat data
            _shipStat.CurrentHealth = saveData._shipStatData._currentHealth;
            _shipStat.MaxHealth = saveData._shipStatData._maxHealth;
            _shipStat.CurrentAmmos = saveData._shipStatData._currentAmmos;
            _shipStat.MaxFireAmmos = saveData._shipStatData._maxFireAmmos;
            _shipStat.AmmunitionStorage = saveData._shipStatData._ammunitionStorage;
            _shipStat.FireRate = saveData._shipStatData._fireRate;
            //shipStat.ZoneHealth = saveData.shipStatData.zoneHealth;

            // Load Crew data
            _crew._employedSeconds.Clear();
            foreach (SecondData sd in saveData._crewData._secondsData)
            {
                LoadSecond(sd);
            }

            LoadCaptain(saveData._crewData._captainData);
            _crew._shipName = saveData._crewData._shipName;
            _crew._location = saveData._crewData._location;
            _crew._crewmateSalary = saveData._crewData._crewmateSalary;
            _crew._inventoryItems = saveData._crewData._inventoryItems;
            _crew._money = saveData._crewData._money;
            _crew._crewmateManager._crewmateDictionary = saveData._crewData._crewmateDictionary;

            _stories.HappenedEvents = saveData._storyData._happenedEvents;
            _stories._hasSeenIntro = saveData._storyData._hasSeenIntro;
            foreach (Story s in _stories._stories)
            {
                if (saveData._storyData._storiesLockStatut.ContainsKey(s.GetTitle()))
                {
                    s.SetUnlocked(saveData._storyData._storiesLockStatut[s.GetTitle()]);
                }
            }
            foreach (Story s in _stories._sideStories)
            {
                if (saveData._storyData._sideStoriesLockStatut.ContainsKey(s.GetTitle()))
                {
                    s.SetUnlocked(saveData._storyData._sideStoriesLockStatut[s.GetTitle()]);
                }
            }
            if (saveData._storyData._returnToText)
            {
                _stories.GoToStory(saveData._storyData._storyName, saveData._storyData._passageName);
                _OnLoadToText.Invoke();
            }
            _stories._unlockedLocations = saveData._storyData._unlockedLocations;
            _stories._fullyOpenShop = saveData._storyData._fullyOpenShop;

            foreach (Quest q in QuestManager.Instance._currentQuests)
            {
                q.Reset();
            }
            QuestManager.Instance._currentQuests.Clear();
            foreach (int i in saveData._questManagerData._currentQuests)
            {
                QuestManager.Instance.UnlockQuest(i);
            }
        }
        private void LoadSecond(SecondData secondData)
        {
            Second s = _crew.GetSecondInAllSecondsByName(secondData._name);
            s.SetHealth(secondData._health);
            s.SetHappiness(secondData._happiness);
            s.SetTrust(secondData._trust);
            s.SetPay(secondData._pay);
            s.SetRole(_crew.GetRole(secondData._role));
            s._skillsLevel = secondData._skillsLevel;
            s._skillsXp = secondData._skillsXp;
            s._effects = secondData._effects;
            _crew._employedSeconds.Add(s);

        }
        private void LoadCaptain(CaptainData captainData)
        {
            _crew._captain.SetHealth(captainData._health);
            _crew._captain._reputations = captainData._reputations;
            _crew._captain._skillsLevel = captainData._skillsLevel;
            _crew._captain._skillsXp = captainData._skillsXp;
            _crew._captain._effects = captainData._effects;
            _crew._captain._name = captainData._name;
        }

        #endregion

        #endregion

        // Market
        public void SaveMarketItems(MarketManager marketManager)
        {
            MarketSaveData saveData = new MarketSaveData
            {
                _marketData = new MarketData(marketManager)
            };
            string json = JsonUtility.ToJson(saveData);
            File.WriteAllText(_marketSaveFilePath, json);
        }
        public void LoadMarketItems(MarketManager marketManager)
        {
            if (!HasSaveData(_marketSaveFilePath))
            {
                return;
            }

            string json = File.ReadAllText(_marketSaveFilePath);
            MarketSaveData marketSaveData = JsonUtility.FromJson<MarketSaveData>(json);

            marketManager._marketItems = marketSaveData._marketData._marketItems;
        }
        public void ResetGame()
        {
            if (File.Exists(_saveFilePath))
            {
                File.Delete(_saveFilePath);
            }
            if (File.Exists(_marketSaveFilePath))
            {
                File.Delete(_marketSaveFilePath);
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
        public shipStatData _shipStatData;
        public CrewData _crewData;
        public StoryData _storyData;
        public QuestManagerData _questManagerData;
    }

    [System.Serializable]
    public class MarketSaveData
    {
        public MarketData _marketData;
    }

    [System.Serializable]
    public class shipStatData
    {
        //public float zoneHealth;
        public float _currentHealth;
        public float _maxHealth;
        public int _currentAmmos;
        public int _maxFireAmmos;
        public int _ammunitionStorage;
        public float _fireRate;

        public shipStatData(ShipStat shipStat)
        {
            //zoneHealth = shipStat.ZoneHealth;
            _currentHealth = shipStat.CurrentHealth;
            _maxHealth = shipStat.MaxHealth;
            _currentAmmos = shipStat.CurrentAmmos;
            _maxFireAmmos = shipStat.MaxFireAmmos;
            _ammunitionStorage = shipStat.AmmunitionStorage;
            _fireRate = shipStat.FireRate;
        }
    }

    [System.Serializable]
    public class CrewData
    {
        public List<SecondData> _secondsData;
        public CaptainData _captainData;
        public string _shipName;
        public string _location;
        public int _crewmateSalary;
        public SerializableDictionary<ItemData, int> _inventoryItems;
        public int _money;
        public SerializableDictionary<ERoleId, int> _crewmateDictionary = new SerializableDictionary<ERoleId, int>();

        public CrewData(Crew crew)
        {
            _secondsData = new List<SecondData>();
            foreach (Second s in crew._employedSeconds)
            {
                _secondsData.Add(new SecondData(s));
            }
            _captainData = new CaptainData(crew.GetCaptain());
            _shipName = crew._shipName;
            _location = crew._location;
            _crewmateSalary = crew._crewmateSalary;
            _inventoryItems = crew._inventoryItems;
            _money = crew._money;
            _crewmateDictionary = crew._crewmateManager._crewmateDictionary;
        }

    }
    [System.Serializable]
    public class SecondData
    {
        public string _name;
        public int _health;
        public int _happiness;
        public int _trust;
        public int _pay;
        public string _role;
        public SerializableDictionary<ERoleId, int> _skillsLevel;
        public SerializableDictionary<ERoleId, int> _skillsXp;
        public List<string> _effects;

        public SecondData(Second second)
        {
            _name = second._name;
            _health = second.GetHealth();
            _happiness = second.GetHappiness();
            _trust = second.GetTrust();
            _pay = second.GetPay();
            _role = second.GetRole()._name;
            _skillsLevel = second._skillsLevel;
            _skillsXp = second._skillsXp;
            _effects = second.GetSailorEffects();
        }
    }
    [System.Serializable]
    public class CaptainData
    {
        public int _health;
        public string _name;
        public SerializableDictionary<string, int> _reputations;
        public SerializableDictionary<ERoleId, int> _skillsLevel;
        public SerializableDictionary<ERoleId, int> _skillsXp;
        public List<string> _effects;
        public CaptainData(Captain c)
        {
            _health = c.GetHealth();
            _reputations = c._reputations;
            _skillsLevel = c._skillsLevel;
            _skillsXp = c._skillsXp;
            _effects = c.GetSailorEffects();
            _name = c._name;
        }
    }
    [System.Serializable]
    public class StoryData
    {
        public string _storyName;
        public string _passageName;
        public bool _hasSeenIntro;
        public bool _returnToText;
        public bool _fullyOpenShop;
        public List<string> _happenedEvents;
        public List<string> _unlockedLocations;
        public SerializableDictionary<string, bool> _storiesLockStatut = new SerializableDictionary<string, bool>();
        public SerializableDictionary<string, bool> _sideStoriesLockStatut = new SerializableDictionary<string, bool>();
        public StoryData(StoriesData stories, bool returnToText = false)
        {
            _storyName = stories.GetCurrentStory().GetTitle();
            _passageName = stories.GetCurrentPassage()._title;
            _hasSeenIntro = stories._hasSeenIntro;
            _returnToText = returnToText;
            _happenedEvents = stories.HappenedEvents;
            _unlockedLocations = stories._unlockedLocations;
            _fullyOpenShop = stories._fullyOpenShop;
            _storiesLockStatut.Clear();
            foreach (Story s in stories._stories)
            {
                _storiesLockStatut.Add(s.GetTitle(), s.IsUnlocked());
            }
            _sideStoriesLockStatut.Clear();
            foreach (Story s in stories._sideStories)
            {
                _sideStoriesLockStatut.Add(s.GetTitle(), s.IsUnlocked());
            }
        }
    }
    [System.Serializable]
    public class QuestManagerData
    {
        public List<int> _currentQuests = new List<int>();
        public QuestManagerData()
        {
            _currentQuests.Clear();
            foreach (Quest q in QuestManager.Instance._currentQuests)
            {
                _currentQuests.Add(q.Id);
            }
        }
    }
    [System.Serializable]
    public class MarketData
    {
        public SerializableDictionary<ItemData, int> _marketItems;
        public MarketData(MarketManager marketManager)
        {
            _marketItems = marketManager._marketItems;
        }
    }

}