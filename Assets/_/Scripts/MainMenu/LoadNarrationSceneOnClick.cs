using System.Collections;
using System.Collections.Generic;
using Narration;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadNarrationSceneOnClick : MonoBehaviour
{
    [SerializeField] SO_NarrationData sO_NarrationData;
    [SerializeField] SceneLoader.Scene scene;

    public void OnClick()
    {
        sO_NarrationData.ResetChoices();
        sO_NarrationData.CurrentSceneID = "1492_Demo_1";
        sO_NarrationData.CurrentPassageID = "";
        
        SceneLoader.Load(scene);
    }
}
