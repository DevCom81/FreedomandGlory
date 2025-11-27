using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneOnClick : MonoBehaviour
{
    [Header("Nom de la scène à charger")]
    public string sceneName;

    public void LoadScene()
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("Aucune scène renseignée dans 'sceneName' !");
            return;
        }

        SceneManager.LoadScene(sceneName);
    }
}
