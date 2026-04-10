using Narration;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SaveSystem;

public class LoadGameButton : MonoBehaviour
{
    public void OnClicked()
    {
        SaveManager.Instance.Load();

        var save = SaveManager.Instance.GetCurrentSaveData();

        save.ExtractNarrativeState(out var chapterID, out var sceneID, out var passageID);

        SaveManager.Instance.PendingSceneID = sceneID;
        SaveManager.Instance.PendingPassageID = passageID;

        SceneLoader.Load(SceneLoader.Scene.Narration);
    }
}
