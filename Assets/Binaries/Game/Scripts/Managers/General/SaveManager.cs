using Attributes;
using Boat;
using Boat.Data;
using CrewManagement;
using Dialogue;
using InventoryManagement;
using Locations;
using MainMenu;
using Quests;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.Events;


namespace Managers
{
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
        [SerializeField] private SO_Dialogue dialogue; // Reference to the Dialogue ScriptableObject
        [SerializeField] private MarketInventory marketInventory;
        [SerializeField] private bool useEncrypting = true;

        [Header("File & Folder Data")]
        [SerializeField] private TextAsset startSave;
        [SerializeField] private string folderName = "Save";
        [SerializeField] private string gameFileName = "GameSave";
        [SerializeField] private string profilesFileName = "Profiles";
        [SerializeField] private string saveFormat = "json";
        [SerializeField] private string resourceSOPath = "ScriptableObjects\\";

        // Paths
        private string folderPath;
        private string gameFilePath;
        private string profilesFilePath;
        private string marketSaveFilePath;

        #endregion

        #region Properties

        public string GameFileName { get => gameFileName; }
        public string ProfilesFileName { get => profilesFileName + "." + saveFormat; }
        public string FolderPath { get => folderPath; }
        public string GameFilePath { get => gameFilePath; }
        public string ProfileFilePath { get => profilesFilePath;}

        #endregion

        #region Events

        public UnityEvent OnLoadToText = new UnityEvent();

        #endregion

        protected override void AwakeInitialize()
        {
            base.AwakeInitialize();

            if (shipStat == null) shipStat = Resources.Load<BoatStats>(resourceSOPath+"PlayerGalleonStats");
            if (crew == null) crew = Resources.Load<Crew>(resourceSOPath+"Crew");
        }
        private void OnEnable()
        {
            folderPath = Path.Combine(Application.persistentDataPath, folderName);
            
            // Vérifier que ProfileManager et CurrentProfile sont valides avant d'accéder aux données
            if (ProfileManager.Instance != null && ProfileManager.Instance.CurrentProfile != null)
            {
                gameFilePath = Path.Combine(folderPath, GameFileName + ProfileManager.Instance.CurrentProfile.data.profileId + "." + saveFormat);
            }
            else
            {
                // Utiliser un chemin par défaut si le profil n'est pas disponible
                gameFilePath = Path.Combine(folderPath, GameFileName + "0." + saveFormat);
            }
            
            marketSaveFilePath = Path.Combine(folderPath, "savegameMarket.json");
        }

        #region Save
        [Button("Save")]
        public void SaveGame(bool _returnToText = false)
        {
            if (_returnToText)
            {
                dialogue.data.returnToText = true;
            }
            //Debug.Log("Saving Game");
            folderPath = Path.Combine(Application.persistentDataPath, folderName);
            
            // Vérifier que ProfileManager et CurrentProfile sont valides
            if (ProfileManager.Instance != null && ProfileManager.Instance.CurrentProfile != null)
            {
                gameFilePath = Path.Combine(folderPath, GameFileName + ProfileManager.Instance.CurrentProfile.data.profileId + "." + saveFormat);
            }
            else
            {
                gameFilePath = Path.Combine(folderPath, GameFileName + "0." + saveFormat);
            }
            
            marketSaveFilePath = Path.Combine(folderPath, "savegameMarket.json");
            
            crew.SetData();
            SaveData saveData = new SaveData
            {
                boatStatsData = shipStat.BoatStatsData,
                crewData = crew.data,
                //questData = QuestManager.Instance.data,
                marketData = marketInventory.data,  
                locationManagerData = LocationManager.Instance.data,
                dialogueManagerData = dialogue.data,              
            };
            Save<SaveData>(saveData, GameFilePath);
            SaveProfiles();
        }

        [Button("Save Profiles")]
        public void SaveProfiles()
        {
            ProfileManager.Instance.UpdateCurrentProfile();

            folderPath = Path.Combine(Application.persistentDataPath, folderName);
            profilesFilePath = Path.Combine(folderPath, ProfilesFileName);
            ProfileManagerData profileManagerData = new ProfileManagerData()
            {
                profilesData = ProfileManager.Instance.data.profilesData
            };
            Save<ProfileManagerData>(profileManagerData, profilesFilePath);
        }

        private void CreateNewGameSave()
        {
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            startSave = Resources.Load<TextAsset>(gameFileName);
            if (startSave != null)
            {
                if (File.Exists(gameFilePath))
                {
                    File.Delete(gameFilePath);
                }
                //Debug.Log("Create File");

                File.WriteAllText(GameFilePath, useEncrypting ? Encrypt(startSave.text) : startSave.text);


            }
            else
            {
                Debug.LogError($"Le fichier {gameFileName}.{saveFormat} est introuvable dans Resources !");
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
            return File.Exists(GameFilePath);
        }

        #region Encrypt
        public void Save<T>(T saveData, string filePath)
        {
            string json = JsonUtility.ToJson(saveData);
            string encryptedjson = useEncrypting ? Encrypt(json) : json;

            string directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);

            File.WriteAllText(filePath, encryptedjson);
        }

        #endregion

        #endregion

        #region Load

        [Button("Load")]
        public void LoadGame()
        {
            // Vérifier que ProfileManager et CurrentProfile sont valides
            if (ProfileManager.Instance != null && ProfileManager.Instance.CurrentProfile != null)
            {
                gameFilePath = Path.Combine(folderPath, GameFileName + ProfileManager.Instance.CurrentProfile.data.profileId + "." + saveFormat);
            }
            else
            {
                gameFilePath = Path.Combine(folderPath, GameFileName + "0." + saveFormat);
            }
            
            if (!HasSaveData(gameFilePath))
            {
                Debug.LogError("No file at path "+gameFilePath);
                return;
            }
            SaveData saveData = Load<SaveData>(gameFilePath);
            LoadSaveData(saveData);
        }

        [Button("Load Profiles")]
        public void LoadProfiles()
        {
            profilesFilePath = Path.Combine(folderPath, ProfilesFileName);
            if (!HasSaveData(profilesFilePath))
            {
                return;
            }
            ProfileManagerData saveData = Load<ProfileManagerData>(profilesFilePath);
            LoadSaveData(saveData);
        }

        public void LoadNewGame()
        {
            CreateNewGameSave();
            SaveData saveData = Load<SaveData>(GameFilePath);
            LoadSaveData(saveData);
            
            // Vérifier que ProfileManager et CurrentProfile sont valides avant de modifier les données
            if (ProfileManager.Instance != null && ProfileManager.Instance.CurrentProfile != null)
            {
                ProfileManager.Instance.CurrentProfile.data.currentAdventureId = 0;
                ProfileManager.Instance.CurrentProfile.data.currentChapterId = 0;
            }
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
            crew.OnLoad();
            //QuestManager.Instance.data = saveData.questData;
            //QuestManager.Instance.OnLoad();
            marketInventory.data = saveData.marketData;
            marketInventory.OnLoad();
            LocationManager.Instance.data = saveData.locationManagerData;
            dialogue.data = saveData.dialogueManagerData;
            dialogue.OnLoad();
        }
        private void LoadSaveData(ProfileManagerData saveData)
        {
           ProfileManager.Instance.data.profilesData = saveData.profilesData;
           ProfileManager.Instance.UpdateProfiles();
        }

        #endregion

        #endregion

        public void ResetGame()
        {
            if (File.Exists(gameFilePath))
            {
                File.Delete(gameFilePath);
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
        public MarketInventoryData marketData;
        //public QuestManagerData questData;
        public LocationManagerData locationManagerData;
        public DialogueManagerData dialogueManagerData;
    }
}
