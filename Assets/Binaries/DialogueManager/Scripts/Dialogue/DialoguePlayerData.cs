using UnityEngine;

namespace StoryManager
{
    [CreateAssetMenu(fileName = "DialoguePlayerData", menuName = "DialogueManager/DialoguePlayerData", order = 2)]
    public class DialoguePlayerData : UnityEngine.ScriptableObject
    {
        #region Champs
	    //INSPECTOR

	    //PRIVATES

	    //PUBLICS
        [HideInInspector] public int informations = 0;
        [HideInInspector] public int discovery = 0;
        [HideInInspector] public float time = 0f;
        #endregion

        #region Methods
        private void OnEnable() {Reset();}
        public void Reset()
        {
            informations = discovery = 0;
            time = 0f;
        }
        #endregion
    }
}