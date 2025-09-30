using System.Collections.Generic;
using UnityEngine;

namespace Dialogue
{
    [CreateAssetMenu(fileName = "DialogueCharacter", menuName = "DialogueManager/DialogueCharacter", order = 1)]
    public class DialogueCharacter : UnityEngine.ScriptableObject
    {
        #region Champs
	    //INSPECTOR

	    //PRIVATES

	    //PUBLICS
        public string characterName;
        public Color characterColor;
        public List<Sprite> characterSprites = new List<Sprite>();
        public bool illuIsDone = false;
        public Vector2 IlluPosition;
        #endregion
    }
}