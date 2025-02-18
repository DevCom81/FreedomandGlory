using UnityEngine;
using UnityEngine.Events;
using ScriptableObjects;
using StateMachine;
using Managers;
using CrewManagement;
using Player;
using Stat;
using System.Data;
using interactable;
using MyNameSpace;


namespace Tools
{
    public enum ETaskStage
    {
        IDLE,
        SETUP,
        IN_PROGRESS,
        ENDING,
    }
    public class Task : MonoBehaviour
    {
        #region Champs
        //INSPECTOR
        [Header("Task&Crew Informations")]
        [SerializeField] ScriptableTasks _scriptableTasks;
        [SerializeField] ERoleId _role;
        //PROTECTED
        protected ETaskStage _stage = ETaskStage.IDLE;
        private float _timer;
        //PRIVATES
        //---- Components in Get in memory
        Second _crewMember;
        CrewMemberComponent _scriptableCharacter;
        UnitSelectionManager _unitSelectionManager;
        RTSPlayerController _rtsController;
        GameObject _collisonObject;
        private ITaskable _currentTaskable;
        //PUBLICS
        public ScriptableTasks ScriptableTasks { get => _scriptableTasks; set => _scriptableTasks = value; }
        public CrewMemberComponent ScriptableCharacter { get => _scriptableCharacter; set => _scriptableCharacter = value; }
        public Second CrewMember { get => _crewMember; set => _crewMember = value; }
        public ETaskStage Stage { get => _stage; set => _stage = value; }
        public float Timer { get => _timer; set => _timer = value; }
        #endregion
        #region Default Informations
        #endregion
        #region Unity LifeCycle
        // Start is called before the first frame update
        private void Awake()
        {
            _unitSelectionManager = GameObject.Find("UnitSelectionManager").GetComponent<UnitSelectionManager>();
        }

        private void Start()
        {
            _stage = ETaskStage.IDLE;
            if(_unitSelectionManager.UnitsSelected.Count == 0)
            {
                _rtsController = null;
                Debug.LogWarning("RTSPlayerController non trouvé sur ");
            }
        }
        // Update is called once per frame
        // FixeUpdate
        #endregion

        #region Methods

        private void OnCollisionEnter(Collision collision)
        {
            Debug.Log("ENTER");
            _rtsController = collision.gameObject.GetComponentInChildren<RTSPlayerController>();
            _collisonObject = collision.gameObject;
            //Debug.Log("RTSPlayerController trouvé sur " + collision.gameObject.name);
            //Debug.Log($"composant actif = {_rtsController.enabled}");

            //if (_rtsController.enabled == true)
            //{
                //Debug.Log("RTSPlayerController trouvé sur " + collision.gameObject.name);

                _scriptableCharacter = collision.gameObject.GetComponentInChildren<CrewMemberComponent>();
                //Debug.LogWarning("CrewMemberComponent trouvé sur " + collision.gameObject.name);

                //_rtsController.StopMovement();

                if (_scriptableCharacter)
                {
                    _crewMember = _scriptableCharacter._crewMemberScriptable as Second;
                }

                // Assign the appropriate ITaskable based on the task type;
                TagTask currentTask = _scriptableTasks.TagTask;

                if (currentTask != _crewMember.Task)
                    return;

                _crewMember.Task = TagTask.IDLE;
                _rtsController.StopMovement();

                switch (currentTask)
                {
                    case TagTask.GETBULLET:
                        //_getBullet.GetBulletInArms();
                        _currentTaskable = GetComponent<GetBullet>();
                        break;

                    case TagTask.CANNONS:
                        //_fireZoneSelection.ReloadAmmo();
                        _currentTaskable = GetComponent<FireZoneSelection>();
                        break;

                    case TagTask.MAST:
                        //ManageMast();
                        _currentTaskable = GetComponent<MastTask>();
                        if (_currentTaskable is MastTask mastTask)
                            mastTask.ActivateTask();
                        break;

                    case TagTask.NAVBAR:
                        //ManageNavbar();
                        _currentTaskable = GetComponent<NavigationTask>();
                        if (_currentTaskable is NavigationTask navTask)
                            navTask.ActivateTask();
                        break;

                    case TagTask.FIRE:
                        _currentTaskable = GetComponent<FireTask>();
                        break;

                    case TagTask.HOLE:
                        _currentTaskable = GetComponent<HoleTask>();
                        break;
                case TagTask.EMPTY_WATER:
                        _currentTaskable = GetComponent<EmptyTask>();
                        break;
                case TagTask.REPAIR_MAST:
                    _currentTaskable = GetComponent<RepairMastTask>();
                    break;
                // Ajoutez d'autres cases selon vos besoins
                default:
                        Debug.LogWarning("Task non gérée : " + currentTask);
                        break;
                }

                _timer = _scriptableTasks.Timer / _crewMember.GetTaskBonus(_role);
                _currentTaskable?.PerformTask(this);
        }
        public void UpdateSelectionManager(bool isInTask)
        {
            bool isSelected = _rtsController.enabled;
            _unitSelectionManager.TriggerSelectionIndicator(_collisonObject.gameObject, isSelected, isInTask);
            _rtsController.UpdateAnimator(isInTask);
        }
        private void OnCollisionExit(Collision collision)
        {
            _stage = ETaskStage.ENDING;

            if (_currentTaskable is MastTask mastTask)
                mastTask.DeactivateTask();
            else if (_currentTaskable is NavigationTask navTask)
                navTask.DeactivateTask();
        }
        public void TaskCompleted()
        {
            _stage = ETaskStage.ENDING;
            if (_role != ERoleId.CREWMATE)
                _crewMember.AddSkillXp(_role);
            UpdateSelectionManager(false);

            _currentTaskable = null;
        }
        #endregion
        #region Coroutines
        #endregion
    }
}