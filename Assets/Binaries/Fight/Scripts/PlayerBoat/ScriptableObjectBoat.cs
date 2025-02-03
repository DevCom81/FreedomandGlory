using UnityEngine;

namespace Stat
{
    public class ScriptableObjectBoat : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [SerializeField] ShipStat _scriptableBoat;
        //PRIVATES
        //PUBLICS
        public ShipStat ScriptableBoat { get => _scriptableBoat; set => _scriptableBoat = value; }
        #endregion
    }
}