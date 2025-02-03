using UnityEngine;
using UnityEngine.Events;
using CrewManagement;
using Player;
using Managers;
using ScriptableObjects;
using StateMachine;

namespace Tools
{
    public class Xperience : Task
    {
        #region Champs

        //INSPECTOR
        [Header("Happiness Settings")]
        [SerializeField] private float _hapinessMin = 20f;
        [SerializeField] private float _hapinessMed = 50f;
        [SerializeField] private float _hapinessMax = 80f;
        [Header("Experience & Bonus Settings")]
        [SerializeField] private float _xp = 10f;
        [SerializeField] private float _initialBonus = 2f;
        [Header("Stamina Components")]
        [SerializeField] private StaminaTask _stamina;
        [SerializeField] private GameObject _staminaWheel;
        [Header("Events")]
        [SerializeField] private UnityEvent _event;
        [SerializeField] private Calculating _calculate;

        //PRIVATES
        private float _bonus;
        private RTSPlayerController _rtsController;
        private CrewMemberComponent _crewMemberscriptable;
        private float _hapiness;
        private Role _role;

        #endregion

        #region Default Informations
        private void Reset()
        {
            _xp = 10f;
            _initialBonus = 2f;
            _hapinessMin = 20f;
            _hapinessMed = 50f;
            _hapinessMax = 80f;
        }
        #endregion

        #region Unity LifeCycle
        private void Start()
        {
            _bonus = _initialBonus;
        }

        private void OnCollisionEnter(Collision other)
        {
            if (other == null) return;

            _rtsController = other.gameObject.GetComponentInChildren<RTSPlayerController>();
            _rtsController?.StopMovement();
            _rtsController?.UpdateAnimator(true);

            _crewMemberscriptable = other.gameObject.GetComponentInChildren<CrewMemberComponent>();
            if (_crewMemberscriptable != null)
            {
                Second crewMember = _crewMemberscriptable._crewMemberScriptable as Second;
                if (crewMember == null) return;

                _hapiness = crewMember.GetHappiness();
                _role = crewMember.GetRole(); // R�cup�ration du r�le du personnage

                CalculateBonus();

                //_stamina?.UsingStamina(other, _bonus); // Utilisation de la stamina
                _staminaWheel?.SetActive(true);
            }
            else
            {
                Debug.Log("No Component CrewMemberComponent found.");
            }
        }

        private void OnCollisionStay(Collision collision)
        {
            UnitSelectionManager unitSelectionManager = FindObjectOfType<UnitSelectionManager>();
            if (unitSelectionManager != null)
            {
                unitSelectionManager.EnableUnitMovement(collision.gameObject, false);
                collision.collider.enabled = false;
                unitSelectionManager.TriggerSelectionIndicator(collision.gameObject, false, true);
            }
        }

        private void OnCollisionExit(Collision collision)
        {
            if (_calculate != null)
            {
                // Calculer l'exp�rience bas�e sur le bonus
                _xp = AdjustXpBasedOnRole(_role, _bonus);

                _calculate.DamageCalculating(gameObject.name, _xp);
            }

            _event?.Invoke(); // D�clenche l'�v�nement pour la fin de la t�che

            UnitSelectionManager unitSelectionManager = FindObjectOfType<UnitSelectionManager>();
            if (unitSelectionManager != null)
            {
                unitSelectionManager.TriggerSelectionIndicator(collision.gameObject, false, false);
            }

            _rtsController = collision.gameObject.GetComponentInChildren<RTSPlayerController>();
            _rtsController?.UpdateAnimator(false);

            var randomNavMesh = collision.gameObject.GetComponentInChildren<RandomNavMesh>();
            randomNavMesh?.MoveToRandomPosition(1, 90);
        }

        #endregion

        #region Methods

        private void CalculateBonus()
        {
            // Calcul du bonus bas� uniquement sur le bonheur
            if (_hapiness < _hapinessMin)
            {
                _bonus /= 1.8f; // R�duit le bonus si le bonheur est trop bas
            }
            else if (_hapiness >= _hapinessMin && _hapiness < _hapinessMed)
            {
                _bonus /= 1.5f; // R�duit le bonus l�g�rement si le bonheur est moyen
            }
            else if (_hapiness >= _hapinessMed && _hapiness < _hapinessMax)
            {
                _bonus *= 1; // Bonus normal si le bonheur est dans la plage m�diane
            }
            else
            {
                _bonus *= 2; // Augmente le bonus si le bonheur est �lev�
            }
        }

        private float AdjustXpBasedOnRole(Role role, float bonus)
        {
            // Ajuste l'XP en fonction du r�le
            if (role != null)
            {
                return _xp * bonus; // Exemple simple : multiplie l'XP par le bonus
            }
            else
            {
                return _xp / bonus; // Exemple alternatif : divise l'XP par le bonus si le r�le est null
            }
        }

        #endregion
    }
}
