using Narration;
using SaveSystem;
using UnityEngine;

public class LoadNarrationSceneOnClick : MonoBehaviour
{
    [Header("Narration Data")]
    [SerializeField] private SO_NarrationData sO_NarrationData;

    [Header("Chapter")]
    [SerializeField] private string chapterID = "";
    [SerializeField] private string startSceneID = "1492_Demo_1";
    [SerializeField] private string startPassageID = "";

    [Header("Scene")]
    [SerializeField] private SceneLoader.Scene scene;

    public void OnClick()
    {
        if (SaveManager.Instance == null)
        {
            StartFresh();
            SceneLoader.Load(scene);
            return;
        }

        if (!SaveManager.Instance.SaveExists())
        {
            StartFresh();
            SceneLoader.Load(scene);
            return;
        }

        bool loaded = SaveManager.Instance.Load();

        if (!loaded)
        {
            StartFresh();
        }
        else
        {
            var data = SaveManager.Instance.GetCurrentSaveData();
            var savedChapterID = data?.narrative?.currentChapterID ?? string.Empty;

            if (!string.IsNullOrEmpty(chapterID) && savedChapterID != chapterID)
                StartFresh();
        }

        SceneLoader.Load(scene);
    }

    private void StartFresh()
    {
        sO_NarrationData.ResetChoices();
        sO_NarrationData.CurrentSceneID = startSceneID;
        sO_NarrationData.CurrentPassageID = startPassageID;
    }
}