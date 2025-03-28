using UnityEngine;
using UI;


namespace StateMachine
{
    public class CrewMemberComponent : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        public ScriptableObject _crewMemberScriptable;
        //PRIVATES
        //PUBLICS

        public PlayerLogo playerLogo;

        #endregion
        #region Methods
        public void SetupCrewMember(ScriptableObject scriptableObject)
        {
            _crewMemberScriptable = scriptableObject;
            // Configure le GameObject ici avec les données du ScriptableObject, si nécessaire
        }
        #endregion
    }
}