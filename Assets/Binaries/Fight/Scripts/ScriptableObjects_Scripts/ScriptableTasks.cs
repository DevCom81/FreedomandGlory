using UnityEngine;
using CrewManagement;

namespace Stat
{
    public enum TagTask
    {
        CANNONS,
        GETBULLET,
        MAST,
        REPAIR_MAST,
        NAVBAR,
        FIRE,
        HOLE,
        IDLE,
        EMPTY_WATER,

    }

    [CreateAssetMenu(fileName = "Task", menuName = "ScriptableObjects/Task")]
    public class ScriptableTasks : ScriptableObject
    {
        #region Champs
        //INSPECTOR
        [Header("LayerMask&Tags Components")]
        [SerializeField] string _tag;
        [SerializeField] TagTask _tagTask;
        [SerializeField] LayerMask _layerMask; // To verify what sort of GameObject for later
        [Header("Hapiness jauge")]
        [SerializeField] float _hapinessMin;
        [SerializeField] float _hapinessMed;
        [SerializeField] float _hapinessMax;
        [Header("Timer&Bonus")]
        [SerializeField] float _timer;
        [SerializeField] bool _isActive;
        [SerializeField] float _xperience;
        //PRIVATES
        //PUBLICS
        public string Tag { get => _tag; set => _tag = value; }
        public TagTask TagTask { get => _tagTask; set => _tagTask = value; }
        public LayerMask LayerMask { get => _layerMask; set => _layerMask = value; }
        public float HapinessMin { get => _hapinessMin; set => _hapinessMin = value; }
        public float HapinessMed { get => _hapinessMed; set => _hapinessMed = value; }
        public float HapinessMax { get => _hapinessMax; set => _hapinessMax = value; }
        public float Timer { get => _timer; set => _timer = value; }
        public bool IsActive { get => _isActive; set => _isActive = value; }
        public float Xperience { get => _xperience; set => _xperience = value; }
        #endregion
        #region Default Informations
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
        // Update is called once per frame
        #endregion
        #region Methods
        #endregion
        #region Coroutines
        #endregion
    }
}