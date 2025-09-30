using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Managers
{
    public enum EMainMenuProvenance
    {
        GAME_LAUNCH,
        BACK_TO_MENU,
        BACK_TO_CHAPTER_SELECTION
    }
    public class GameManager : Manager<GameManager>
    {
        #region Fields
        [SerializeField] public bool DEBUG_MODE = false;

        // General Managers
        SceneTransitionManager sceneTransitionManager;
        SoundManager soundManager;
        public EMainMenuProvenance eProvenance = EMainMenuProvenance.GAME_LAUNCH;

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
