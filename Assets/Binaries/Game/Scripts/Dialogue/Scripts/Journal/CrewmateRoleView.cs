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

            [SerializeField] private TMP_Text roleNameText;
            [SerializeField] private TMP_Text numberText;
            [SerializeField] private Button removeButton;
            [SerializeField] private Button addButton;
            [SerializeField] private Crew crew;
            [SerializeField] private Role role;
        #endregion

        #region Methods
            private void OnEnable() {
                removeButton.onClick.AddListener(Remove);
                addButton.onClick.AddListener(Add);
            }
            public void Set(Role r)
            {
                roleNameText.text = r.roleName;
                role = r;
                UpdateView();
            }
            public void UpdateView()
            {
                int numberWithRole = crew.CrewmateManager.GetCrewmatesByRole(role.id);
                int numberWithCrewmateRole = crew.CrewmateManager.GetCrewmatesByRole(ERoleId.CREWMATE);

                numberText.text = numberWithRole.ToString();

                if (role.id != ERoleId.CREWMATE)
                {
                    if (numberWithRole == 0)
                        removeButton.interactable = false;
                    else if (numberWithRole >= 1)
                        removeButton.interactable = true;

                    if (numberWithCrewmateRole == 0)
                        addButton.interactable = false;
                    else if (numberWithRole == role.MaxSailorWithThisRole)
                        addButton.interactable = false;
                    else if (numberWithCrewmateRole >= 1)
                        addButton.interactable = true;
                }
                else
                {
                    UpdatedCrewmateRole.Invoke();
                }
            }
            private void Remove()
            {
                crew.CrewmateManager.RemoveCrewmate(role.id);
                crew.CrewmateManager.AddCrewmate(ERoleId.CREWMATE);
                RoleViewUpdate.Invoke();
            }
            private void Add()
            {
                crew.CrewmateManager.AddCrewmate(role.id);
                crew.CrewmateManager.RemoveCrewmate(ERoleId.CREWMATE);
                RoleViewUpdate.Invoke();
            }
        #endregion
    }
}
