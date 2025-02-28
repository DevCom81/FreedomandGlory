using System.IO;
using UnityEngine;
using CrewManagement;
using Stat;
using InventoryManagement;
using System.Collections.Generic;
using StoryManager;
using System;
using Quests;
using UnityEngine.Events;
using UnityEditor;

[CreateAssetMenu(fileName = "SaveManager", menuName = "Managers/SaveManager")]
public class SaveManager : ScriptableObject
{
    private static SaveManager _instance;
    public static SaveManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = Resources.Load<SaveManager>("SaveManager");
                if (_instance == null)
                {
                    Debug.LogError("SaveManager asset not found in Resources.");
                }
            }
            return _instance;
        }
    }
    [SerializeField] StoriesData _stories;
    [SerializeField] private ShipStat _shipStat; // Reference to the ShipStat ScriptableObject
    [SerializeField] private Crew _crew; // Reference to the Crew ScriptableObject
    [SerializeField] private TextAsset _startSave;
    public UnityEvent _OnLoadToText = new UnityEvent();
    private string _saveFilePath;
    private string _marketSaveFilePath;

    private void OnEnable()
    {
        _saveFilePath = Path.Combine(Application.persistentDataPath, "savegame.json");
        _marketSaveFilePath = Path.Combine(Application.persistentDataPath, "savegameMarket.json");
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

    public void SaveGame(bool returnToText = false)
    {
        SaveData saveData = new SaveData
        {
            _shipStatData = new shipStatData(_shipStat),
            _crewData = new CrewData(_crew),
            _storyData = new StoryData(_stories, returnToText),
            _questManagerData = new QuestManagerData()
        };
        string json = JsonUtility.ToJson(saveData);
        File.WriteAllText(_saveFilePath, json);
    }
    public void LoadGame()
    {
        LoadGame(_saveFilePath);
    }
    public void LoadStart()
    {
        //string json = File.ReadAllText(_startSave.text);
        SaveData saveData = JsonUtility.FromJson<SaveData>(_startSave.text);
        LoadSaveData(saveData);
    }
    public void LoadGame(string path)
    {
        if (!HasSaveData(path))
        {
            return;
        }

        string json = File.ReadAllText(path);
        SaveData saveData = JsonUtility.FromJson<SaveData>(json);
        LoadSaveData(saveData);
    }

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
        _crew.EmployedSeconds.Clear();
        foreach (SecondData sd in saveData._crewData._secondsData)
        {
            LoadSecond(sd);
        }

        LoadCaptain(saveData._crewData._captainData);
        _crew.shipName = saveData._crewData._shipName;
        _crew.location = saveData._crewData._location;
        _crew.crewmateSalary = saveData._crewData._crewmateSalary;
        _crew.inventory.inventoryItems = saveData._crewData._inventoryItems;
        _crew.money = saveData._crewData._money;
        _crew.CrewmateManager._crewmateDictionary = saveData._crewData._crewmateDictionary;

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
        s.SetRole(_crew.GetRoleByString(secondData._role));
        s.skillsLevel = secondData._skillsLevel;
        s.skillsXp = secondData._skillsXp;
        s.effects = secondData._effects;
        _crew.EmployedSeconds.Add(s);

    }
    private void LoadCaptain(CaptainData captainData)
    {
        _crew.captain.SetHealth(captainData._health);
        _crew.captain._reputations = captainData._reputations;
        _crew.captain.skillsLevel = captainData._skillsLevel;
        _crew.captain.skillsXp = captainData._skillsXp;
        _crew.captain.effects = captainData._effects;
        _crew.captain.sailorName = captainData._name;
    }
    // Market
    /*public void SaveMarketItems(MarketManager marketManager)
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
    }*/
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
}

[System.Serializable]
public class SaveData
{
    public shipStatData _shipStatData;
    public CrewData _crewData;
    public StoryData _storyData;
    public QuestManagerData _questManagerData;
}

/*[System.Serializable]
public class MarketSaveData
{
    public MarketData _marketData;
}*/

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
    public SerializableDictionary<ERoleId,int> _crewmateDictionary = new SerializableDictionary<ERoleId,int>();

    public CrewData(Crew crew)
    {
        _secondsData = new List<SecondData>();
        foreach (Second s in crew.EmployedSeconds)
        {
            _secondsData.Add(new SecondData(s));
        }
        _captainData = new CaptainData(crew.GetCaptain());
        _shipName = crew.shipName;
        _location = crew.location;
        _crewmateSalary = crew.crewmateSalary;
        _inventoryItems = crew.inventory.inventoryItems;
        _money = crew.money;
        _crewmateDictionary = crew.CrewmateManager._crewmateDictionary;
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
        _name = second.sailorName;
        _health = second.GetHealth();
        _happiness = second.GetHappiness();
        _trust = second.GetTrust();
        _pay = second.GetPay();
        _role = second.GetRole().roleName;
        _skillsLevel = second.skillsLevel;
        _skillsXp = second.skillsXp;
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
        _skillsLevel = c.skillsLevel;
        _skillsXp = c.skillsXp;
        _effects = c.GetSailorEffects();
        _name = c.sailorName;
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
/*[System.Serializable]
public class MarketData
{
    public SerializableDictionary<ItemData, int> _marketItems;
    public MarketData(MarketManager marketManager)
    {
        _marketItems = marketManager._marketItems;
    }
}*/

