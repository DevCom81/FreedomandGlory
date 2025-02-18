using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Managers
{
    public class GameManager : Manager<GameManager>
    {
        // General Managers
        SceneTransitionManager sceneTransitionManager;
        SoundManager soundManager;

        public override void StartInitialize()
        {
            base.StartInitialize();
            sceneTransitionManager = SceneTransitionManager.Instance;
            soundManager = SoundManager.Instance;

            InitializeGame();
        }

        public void InitializeGame()
        {
            sceneTransitionManager.StartScene(SceneKey.SceneKeyTag.MAIN_MENU);
        }

        public void CloseGame()
        {
            Application.Quit();
        }
    }
}
