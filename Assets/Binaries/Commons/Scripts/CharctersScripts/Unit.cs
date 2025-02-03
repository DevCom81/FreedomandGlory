using UnityEngine;

namespace Managers
{
    public class Unit : MonoBehaviour
    {
        #region Champs
	    //INSPECTOR
	    //PRIVATES 
	    //PUBLICS
        #endregion
        #region Default Informations
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
        void Start()
        {
            UnitSelectionManager.Instance.AllUnitsList.Add(gameObject);
        }

        private void OnDestroy()
        {
            UnitSelectionManager.Instance.AllUnitsList.Remove(gameObject);
        }
        #endregion
        #region Methods
        #endregion
        #region Coroutines
        #endregion
    }
}