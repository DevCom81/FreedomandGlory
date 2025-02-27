using UnityEngine;
using UnityEngine.SceneManagement;
using Managers;
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private SaveManager saveManager; // Reference to the SaveManager ScriptableObject

    private void Start()
    {
        saveManager = SaveManager.Instance;
        if (saveManager == null)
        {
            Debug.LogError("SaveManager ScriptableObject not assigned!");
            return;
        }

        // Load game data if it exists
        if (saveManager.HasSaveData())
        {
            //saveManager.LoadGame(out playerName, out sceneName);
            // Uncomment the following line if you want to load the saved scene automatically
            // SceneManager.LoadScene(sceneName);
        }
        else
        {
        }
    }

    public void SaveGame()
    {
        if (saveManager == null)
        {
            Debug.LogError("SaveManager ScriptableObject not assigned!");
            return;
        }

        saveManager.SaveGame();
    }

    public void ResetGame()
    {
        if (saveManager == null)
        {
            Debug.LogError("SaveManager ScriptableObject not assigned!");
            return;
        }

        saveManager.ResetGame();
        SceneManager.LoadScene("DialogueScene");
    }
}
