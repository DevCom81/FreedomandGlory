using UnityEngine;
using UnityEngine.UI;
using SaveSystem;

public class LoadGameButton : MonoBehaviour
{
    private void Start()
    {
        if (TryGetComponent<Button>(out var btn))
            btn.interactable = SaveManager.Instance.SaveExists();
    }

    public void OnClicked()
    {
        SaveManager.Instance.Load();
        SceneLoader.Load(SceneLoader.Scene.Narration);
    }
}
