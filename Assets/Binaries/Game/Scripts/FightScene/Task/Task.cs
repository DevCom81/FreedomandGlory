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
        [SerializeField] protected Sprite logoTask;

        protected ETaskStage stage = ETaskStage.IDLE;

        protected Second crewMember;
        protected CrewMemberComponent scriptableCharacter;
        protected RTSPlayerController rtsController;
        protected GameObject collisonObject;
        protected ITaskable currentTaskable;

        #region Conditions

        [SerializeField] protected bool needToStopMovement = true;
        protected bool canPerformTask = true;
        protected bool isInCollider = false;

        #endregion

        #endregion

        #region Properties

        public CrewMemberComponent ScriptableCharacter { get => scriptableCharacter; set => scriptableCharacter = value; }
        public Second CrewMember { get => crewMember; set => crewMember = value; }
        public ETaskStage Stage { get => stage; set => stage = value; }

        #endregion

        #region Events

        [SerializeField] protected UnityEvent OnTaskInitialized = new UnityEvent();
        [SerializeField] protected UnityEvent OnTaskCompleted = new UnityEvent();
        [SerializeField] protected UnityEvent OnTaskStopped = new UnityEvent();
        [SerializeField] protected UnityEvent OnTaskEnabled = new UnityEvent();
        [SerializeField] protected UnityEvent OnTaskDisabled = new UnityEvent();

        #endregion

        #region Unity Life Cycle

        protected virtual void Start()
        {
            if(logoTask == null)
            {
                Debug.LogWarning($"Logo image is missing on {name}");
            }
            stage = ETaskStage.IDLE;
            if (UnitSelectionManager.Instance.UnitsSelected.Count == 0)
            {
                rtsController = null;
                Debug.LogWarning("RTSPlayerController non trouvé sur ");
            }
        }

        private void OnTriggerEnter(Collider _collider)
        {
            isInCollider = true;
            Debug.Log("ENTER");
            rtsController = _collider.gameObject.GetComponentInChildren<RTSPlayerController>();
            collisonObject = _collider.gameObject;


            scriptableCharacter = _collider.gameObject.GetComponentInChildren<CrewMemberComponent>();

            if (scriptableCharacter)
            {
                crewMember = scriptableCharacter._crewMemberScriptable as Second;

                if (!crewMember.CheckTask(this)) return;
            }

            if (rtsController == null) return;

            CanPerformTask();

            if (canPerformTask)
            {
                if (needToStopMovement)
                {
                    crewMember.Task = TagTask.IDLE;
                    rtsController.StopMovement();
                }

                PerformTask();
            }
        }

        private void OnTriggerExit(Collider _collider)
        {
            isInCollider = false;
            crewMember.Task = TagTask.IDLE;
            StopTask();
        }

        #endregion


        #region Task Methods

        protected virtual void CanPerformTask()
        {
            canPerformTask = true;
        }

        public void ShowLogo()
        {
            scriptableCharacter.playerLogo.OnTaskInitialized(logoTask);
        }

        protected virtual void InitializeTask()
        {
            if(needToStopMovement) stage = ETaskStage.SETUP;
            UpdateSelectionManager(true);

            scriptableCharacter.playerLogo.OnTaskInitialized(logoTask);
        }

        protected virtual void PerformTask()
        {
            InitializeTask();
            OnTaskInitialized?.Invoke();
        }

        protected virtual void StopTask()
        {
            if (needToStopMovement) stage = ETaskStage.ENDING;
            OnTaskStopped?.Invoke();
            scriptableCharacter.playerLogo.OnTaskInterrupted();
            if (needToStopMovement) UpdateSelectionManager(false);
        }

        protected virtual void FinalizeTask()
        {
            TaskCompleted();
            OnTaskCompleted?.Invoke();
        }

        protected virtual void TaskCompleted()
        {
            stage = ETaskStage.ENDING;
            if (role != ERoleId.CREWMATE)
                crewMember.AddSkillXp(role);
            scriptableCharacter.playerLogo.OnTaskDone();
            UpdateSelectionManager(false);
        }

        #region Enable/Disable

        protected virtual void EnableTask()
        {
            enabled = true;
            OnTaskEnabled?.Invoke();
        }

        protected virtual void DisableTask()
        {
            enabled = false;
            OnTaskDisabled?.Invoke();
        }

        #endregion

        #endregion

        private void UpdateSelectionManager(bool isInTask)
        {
            bool isSelected = rtsController.enabled;
            UnitSelectionManager.Instance.TriggerSelectionIndicator(collisonObject.gameObject, isSelected, isInTask);
            if(needToStopMovement) rtsController.UpdateAnimator(isInTask);
        }
    }
}
