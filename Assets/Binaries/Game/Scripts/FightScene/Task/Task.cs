using CrewManagement;
using interactable;
using Managers;
using MyNameSpace;
using Player;
using Stat;
using StateMachine;
using UnityEngine;
using UnityEngine.Events;

namespace Tasks
{
    public enum ETaskStage
    {
        IDLE,
        SETUP,
        IN_PROGRESS,
        ENDING,
    }

    [RequireComponent(typeof(BoxCollider))]
    public abstract class Task : MonoBehaviour
    {
        #region Fields

        [SerializeField] protected string taskName = "Task";
        [SerializeField] protected ERoleId role;

        protected ETaskStage stage = ETaskStage.IDLE;

        protected Second crewMember;
        protected CrewMemberComponent scriptableCharacter;
        protected RTSPlayerController rtsController;
        protected GameObject collisonObject;
        protected ITaskable currentTaskable;

        protected bool canPerformTask = true;

        #endregion

        #region Properties

        public CrewMemberComponent ScriptableCharacter { get => scriptableCharacter; set => scriptableCharacter = value; }
        public Second CrewMember { get => crewMember; set => crewMember = value; }
        public ETaskStage Stage { get => stage; set => stage = value; }

        #endregion

        #region Events
        [SerializeField] protected UnityEvent OnTaskInitialized = new UnityEvent();
        [SerializeField] protected UnityEvent OnTaskCompleted = new UnityEvent();

        #endregion

        #region Unity Life Cycle

        protected virtual void Start()
        {
            stage = ETaskStage.IDLE;
            if (UnitSelectionManager.Instance.UnitsSelected.Count == 0)
            {
                rtsController = null;
                Debug.LogWarning("RTSPlayerController non trouvé sur ");
            }
        }

        private void OnCollisionEnter(Collision _collision)
        {
            Debug.Log("ENTER");
            rtsController = _collision.gameObject.GetComponentInChildren<RTSPlayerController>();
            collisonObject = _collision.gameObject;
            //Debug.Log("RTSPlayerController trouvé sur " + collision.gameObject.name);
            //Debug.Log($"composant actif = {_rtsController.enabled}");

            //if (_rtsController.enabled == true)
            //{
            //Debug.Log("RTSPlayerController trouvé sur " + collision.gameObject.name);

            scriptableCharacter = _collision.gameObject.GetComponentInChildren<CrewMemberComponent>();
            //Debug.LogWarning("CrewMemberComponent trouvé sur " + collision.gameObject.name);

            //_rtsController.StopMovement();

            if (scriptableCharacter)
            {
                crewMember = scriptableCharacter._crewMemberScriptable as Second;
            }

            CanPerformTask();

            if (canPerformTask)
            {
                crewMember.Task = TagTask.IDLE;
                rtsController.StopMovement();
                PerformTask();
            }
        }

        private void OnCollisionExit(Collision _collision)
        {
            stage = ETaskStage.ENDING;

            if (currentTaskable is MastTask mastTask)
                mastTask.DeactivateTask();
            else if (currentTaskable is NavigationTask navTask)
                navTask.DeactivateTask();
        }

        #endregion


        #region Task Methods

        protected virtual void CanPerformTask()
        {
            canPerformTask = true;
        }

        protected virtual void PerformTask()
        {
            InitializeTask();
        }

        protected virtual void InitializeTask()
        {
            stage = ETaskStage.SETUP;
            UpdateSelectionManager(true);
        }

        protected virtual void TaskCompleted()
        {
            stage = ETaskStage.ENDING;
            if (role != ERoleId.CREWMATE)
                crewMember.AddSkillXp(role);
            UpdateSelectionManager(false);
        }

        #endregion

        private void UpdateSelectionManager(bool isInTask)
        {
            bool isSelected = rtsController.enabled;
            UnitSelectionManager.Instance.TriggerSelectionIndicator(collisonObject.gameObject, isSelected, isInTask);
            rtsController.UpdateAnimator(isInTask);
        }
    }
}
