using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MyNameSpace
{
    public class CrewmateRoleView : MonoBehaviour
    {
        #region Champs
            static public UnityEvent UpdatedCrewmateRole = new UnityEvent();
            static public UnityEvent RoleViewUpdate = new UnityEvent();

            [SerializeField] private TMP_Text _roleNameText;
            [SerializeField] private TMP_Text _numberText;
            [SerializeField] private Button _removeButton;
            [SerializeField] private Button _addButton;
            [SerializeField] private Crew _crew;
            [SerializeField] private Role _role;
        #endregion

        #region Methods
            private void OnEnable() {
                _removeButton.onClick.AddListener(Remove);
                _addButton.onClick.AddListener(Add);
            }
            public void Set(Role r)
            {
                _roleNameText.text = r.roleName;
                _role = r;
                UpdateView();
            }
            public void UpdateView()
            {
                int numberWithRole = _crew.CrewmateManager.GetCrewmatesByRole(_role.id);
                int numberWithCrewmateRole = _crew.CrewmateManager.GetCrewmatesByRole(ERoleId.CREWMATE);

                _numberText.text = numberWithRole.ToString();

                if (_role.id != ERoleId.CREWMATE)
                {
                    if (numberWithRole == 0)
                        _removeButton.interactable = false;
                    else if (numberWithRole >= 1)
                        _removeButton.interactable = true;

                    if (numberWithCrewmateRole == 0)
                        _addButton.interactable = false;
                    else if (numberWithRole == _role.MaxSailorWithThisRole)
                        _addButton.interactable = false;
                    else if (numberWithCrewmateRole >= 1)
                        _addButton.interactable = true;
                }
                else
                {
                    UpdatedCrewmateRole.Invoke();
                }
            }
            private void Remove()
            {
                _crew.CrewmateManager.RemoveCrewmate(_role.id);
                _crew.CrewmateManager.AddCrewmate(ERoleId.CREWMATE);
                RoleViewUpdate.Invoke();
            }
            private void Add()
            {
                _crew.CrewmateManager.AddCrewmate(_role.id);
                _crew.CrewmateManager.RemoveCrewmate(ERoleId.CREWMATE);
                RoleViewUpdate.Invoke();
            }
        #endregion
    }
}
