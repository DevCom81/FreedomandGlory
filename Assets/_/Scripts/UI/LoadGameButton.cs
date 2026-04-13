using UnityEngine;
using SaveSystem;

public class LoadGameButton : MonoBehaviour
{
    public void OnClicked()
    {
        SaveManager.Instance.Load();
        SceneLoader.Load(SceneLoader.Scene.Narration);
    }
}
