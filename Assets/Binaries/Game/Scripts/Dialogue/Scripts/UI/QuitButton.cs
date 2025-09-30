using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MyNameSpace
{
    public class QuitButton : MonoBehaviour
    {
        [SerializeField] Button inGameQuitButton;
        [SerializeField] Button quitButton;
        [SerializeField] Button returnButton;
        [SerializeField] GameObject quitCanvas;

        void Start()
        {
            inGameQuitButton.onClick.RemoveAllListeners();
            inGameQuitButton.onClick.AddListener(() => { quitCanvas.SetActive(true); });
            returnButton.onClick.RemoveAllListeners();
            returnButton.onClick.AddListener(() => { quitCanvas.SetActive(false); });
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(() => { Application.Quit(); });
        }
    }
}
