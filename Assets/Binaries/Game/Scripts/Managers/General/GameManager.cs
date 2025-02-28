using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Managers
{
    public class GameManager : Manager<GameManager>
    {
        #region Fields

        // General Managers
        SceneTransitionManager sceneTransitionManager;
        SoundManager soundManager;

        #endregion

        #region Methods

        protected override void StartInitialize()
        {
            base.StartInitialize();
            sceneTransitionManager = SceneTransitionManager.Instance;
            soundManager = SoundManager.Instance;

            InitializeGame();
        }

        public void InitializeGame()
        {

        }

        public void CloseGame()
        {
            Application.Quit();
        }

        #endregion
    }
}
