using System;
using System.Collections.Generic;
using System.Numerics;
using MyNameSpace;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

namespace CrewManagement
{
    public class Chapter_Sailor : JournalChapter
    {
        #region Champs
            //INSPECTOR
            [SerializeField] private Crew crew;

            [Header("First Page")]
            [SerializeField] private Canvas firstPageCanvas;
            [SerializeField] private TMP_Text crewSizeText;
            [SerializeField] private Slider crewHealthSlider;
            [SerializeField] private Slider crewMutinySlider;
            
            [Header("Crewmates")]
            [SerializeField] private Canvas crewmatesCanvas;
            [SerializeField] private TMP_Text crewmateNumberText;
            [SerializeField] private TMP_Text crewmateSalaryText;
            [SerializeField] private Button crewmateSalaryMinus;
            [SerializeField] private Button crewmateSalaryPlus;
            [SerializeField] private List<Role> crewmatesRole;
            [SerializeField] private Transform crewmateContent;
            [SerializeField] private GameObject crewmateViewPrefab;
            [SerializeField] private Button removeCrewmate;

            [Header("Left Sailor")]
            [SerializeField] private Canvas leftSailorCanvas;
            [SerializeField] private Image leftSailorSprite;
            [SerializeField] private TMP_Text leftSailorName;
            [SerializeField] private StatSlider leftSailorHealth;
            [SerializeField] private StatSlider leftSailorMutiny;
            [SerializeField] private StatSlider leftSailorHappiness;
            [SerializeField] private StatSlider leftSailorTrust;
            [SerializeField] private TMP_Text leftSailorSalary;
            [SerializeField] private Button leftSailorAddSalary;
            [SerializeField] private Button leftSailorRemoveSalary;
            [SerializeField] private DropDownController leftDropdownController;
            [SerializeField] private TMP_Text LeftSkillList;
            [SerializeField] private TMP_Text LeftSkillLevelList;

            [Header("Right Sailor")]
            [SerializeField] private Canvas rightSailorCanvas;
            [SerializeField] private Image rightSailorSprite;
            [SerializeField] private TMP_Text rightSailorName;
            [SerializeField] private StatSlider rightSailorHealth;
            [SerializeField] private StatSlider rightSailorMutiny;
            [SerializeField] private StatSlider rightSailorHappiness;
            [SerializeField] private StatSlider rightSailorTrust;
            [SerializeField] private TMP_Text rightSailorSalary;
            [SerializeField] private Button rightSailorAddSalary;
            [SerializeField] private Button rightSailorRemoveSalary;
            [SerializeField] private DropDownController rightDropdownController;
            [SerializeField] private TMP_Text rightSkillList;
            [SerializeField] private TMP_Text rightSkillLevelList;

            // Private
            private Sailor leftSailor;
            private int leftSailorId = -1;
            private Sailor rightSailor;
            private int rightSailorId = -1;
            private List<GameObject> crewmateViews = new List<GameObject>();

        #endregion

        #region Unity Life Cycle
        private void Start() 
        {
            CrewmateRoleView.UpdatedCrewmateRole.AddListener(OnUpdatedCrewmateRole);
            CrewmateRoleView.RoleViewUpdate.AddListener(UpdateAllCrewmateRoleViews);
        }
        #endregion

        #region Navigation
            public override void StartChapter(bool _readFromStart = true)
            {
                pageCount = (crew.SecondCount()%2 != 0) ? crew.SecondCount()/2 + 2 : crew.SecondCount()/2 + 1;
                currentPage = _readFromStart ? 0 : pageCount-1; ;

                if (_readFromStart)
                {
                    SetFirstPage();
                }
                else
                {
                    if (crew.SecondCount() < 1)
                    {
                        SetFirstPage();
                    }
                    else
                    {
                        leftSailorId = (crew.SecondCount()%2 != 0) ? crew.SecondCount()-1 : crew.SecondCount()-2;
                        rightSailorId = (crew.SecondCount()%2 != 0) ? -1 : crew.SecondCount()-1;
                    }
                    UpdateLeftSailor();
                    UpdateRightSailor();  
                }
            }
            private void SetFirstPage()
            {
                leftSailorId = -2;
                rightSailorId = -1;

                firstPageCanvas.gameObject.SetActive(true);
                leftSailorCanvas.gameObject.SetActive(false);
                rightSailorCanvas.gameObject.SetActive(false);
                crewSizeText.text = "Taille de l'équipage : " + crew.TotalCrewCount();
                crewHealthSlider.value = crew.GetAverageStat(ESecondStat.HEALTH);
                crewMutinySlider.value = crew.GetAverageStat(ESecondStat.MUTINY);
                DisplayCrewmatesStats();
            }
            public override void EndChapter()
            {
                leftSailorCanvas.gameObject.SetActive(false);
                rightSailorCanvas.gameObject.SetActive(false);
                firstPageCanvas.gameObject.SetActive(false);
                crewmatesCanvas.gameObject.SetActive(false);
            }
            public override void PageLeft()
            {
                base.PageLeft();

                if (leftSailorId == -2)
                {
                    return;
                }
                if (leftSailorId == 0) 
                {
                    SetFirstPage();
                }
                else
                {
                    leftSailorId -= 2;
                    rightSailorId = (rightSailorId == -1) ? crew.SecondCount()-2 : rightSailorId - 2;
                    UpdateRightSailor();
                    UpdateLeftSailor();
                }
            }
            public override void PageRight()
            {
                base.PageRight();

                if (leftSailorId < crew.SecondCount()-2)
                {
                    leftSailorId += 2;
                    rightSailorId = (rightSailorId + 2 >=crew.SecondCount()) ? -1 : rightSailorId + 2;

                    UpdateRightSailor();
                    UpdateLeftSailor();
                } 
            }
        #endregion
        #region Crewmates
            public void DisplayCrewmatesStats()
            {
                crewmateSalaryMinus.onClick.RemoveAllListeners();
                crewmateSalaryMinus.onClick.AddListener(() => AddCrewmatePay(-1));
                crewmateSalaryPlus.onClick.RemoveAllListeners();
                crewmateSalaryPlus.onClick.AddListener(() => AddCrewmatePay(1));
                crewmatesCanvas.gameObject.SetActive(true);
                crewmateSalaryText.text = crew.GetCrewMateSalary().ToString();
                crewmateNumberText.text = "Matelots : "+crew.CrewmateCount();

                foreach(GameObject item in crewmateViews)
                {
                    Destroy(item);
                }
                crewmateViews.Clear();

                foreach(Role r in crewmatesRole)
                {
                    GameObject newCrewmateView = Instantiate(crewmateViewPrefab, crewmateContent);
                    newCrewmateView.GetComponent<CrewmateRoleView>().Set(r);
                    crewmateViews.Add(newCrewmateView);
                }
            }
            private void AddCrewmatePay(int _value)
            {
                crew.AddCrewmatePay(_value);
                crewmateSalaryText.text = crew.GetCrewMateSalary().ToString();
            }
            private void OnUpdatedCrewmateRole()
            {
                if (crew.CrewmateManager.GetCrewmatesByRole(ERoleId.CREWMATE) <= 0)
                    removeCrewmate.interactable = false;
                else
                    removeCrewmate.interactable = true;
            }
            private void UpdateAllCrewmateRoleViews()
            {
                foreach(GameObject item in crewmateViews)
                {
                    item.GetComponent<CrewmateRoleView>().UpdateView();
                }
            }
            public void OnRemoveCrewmate()
            {
                crew.CrewmateManager.RemoveCrewmate();
                crewmateNumberText.text = "Matelots : "+crew.CrewmateCount();
                UpdateAllCrewmateRoleViews();
            }
        #endregion
        #region CrewCharacterDisplay
            private void DisplayCrewCharacter(Second _sailor, bool _isLeft)
            {
                if (_isLeft)
                {
                    if (leftDropdownController.Dropdown.options.Count == 0)
                    {
                        SetDropdownOptions(leftDropdownController);
                    }

                    leftSailorSprite.sprite = _sailor.GetSprite();
                    leftSailorName.text = _sailor.GetName();
                    leftSailorHealth.ChangeValue(_sailor.GetHealth());
                    leftSailorMutiny.ChangeValue(_sailor.GetMutiny());
                    leftSailorHappiness.ChangeValue(_sailor.GetHappiness());
                    leftSailorTrust.ChangeValue(_sailor.GetTrust());
                    UpdateSalary(_sailor, true, 0);
                    leftSailorAddSalary.onClick.RemoveAllListeners();
                    leftSailorAddSalary.onClick.AddListener(() => UpdateSalary(_sailor, true, 1));
                    leftSailorRemoveSalary.onClick.RemoveAllListeners();
                    leftSailorRemoveSalary.onClick.AddListener(() => UpdateSalary(_sailor, true, -1));

                    int roleId = leftDropdownController.Dropdown.options.FindIndex(o => string.Equals(o.text, _sailor.GetRole().roleName));
                    leftDropdownController.Dropdown.captionText.text = _sailor.GetRole().roleName;
                    leftDropdownController.Dropdown.value = roleId;

                    LeftSkillList.text = GetSailorSkills(_sailor);
                    LeftSkillLevelList.text = GetSailorSkillsLevel(_sailor);
                }
                else
                {
                    if (rightDropdownController.Dropdown.options.Count == 0)
                    {
                        SetDropdownOptions(rightDropdownController);
                    }

                    rightSailorSprite.sprite = _sailor.GetSprite();
                    rightSailorName.text = _sailor.GetName();
                    rightSailorHealth.ChangeValue(_sailor.GetHealth());
                    rightSailorMutiny.ChangeValue(_sailor.GetMutiny());
                    rightSailorHappiness.ChangeValue(_sailor.GetHappiness());
                    rightSailorTrust.ChangeValue(_sailor.GetTrust());
                    UpdateSalary(_sailor, false, 0);
                    rightSailorAddSalary.onClick.RemoveAllListeners();
                    rightSailorAddSalary.onClick.AddListener(() => UpdateSalary(_sailor, false, 1));
                    rightSailorRemoveSalary.onClick.RemoveAllListeners();
                    rightSailorRemoveSalary.onClick.AddListener(() => UpdateSalary(_sailor, false, -1));

                    int roleId = rightDropdownController.Dropdown.options.FindIndex(o => string.Equals(o.text, _sailor.GetRole().roleName));
                    rightDropdownController.Dropdown.captionText.text = _sailor.GetRole().roleName;
                    rightDropdownController.Dropdown.value = roleId ;

                    rightSkillList.text = GetSailorSkills(_sailor);
                    rightSkillLevelList.text = GetSailorSkillsLevel(_sailor);
                }
            }
            private void SetDropdownOptions(DropDownController _dropDownController)
            {
                _dropDownController.Dropdown.ClearOptions();

                if (crew.GetRoles().Count > 0)
                {
                    foreach (Role r in crew.GetRoles())
                    {
                        _dropDownController.Dropdown.options.Add(new TMP_Dropdown.OptionData(r.roleName));

                        if (crew.GetSecondWithRole(r.Id)>=r.MaxSailorWithThisRole)
                            _dropDownController.EnableOption(r.roleName, false);
                    }
                }

                foreach(Sailor s in crew.GetSeconds())
                {
                    EnableOption(s.GetRole().roleName, false); // Will disable role already taken in dropdown selection
                }
            }
            private void UpdateLeftSailor()
            {
                if (leftSailorId < 0)
                {
                    leftSailorCanvas.gameObject.SetActive(false);
                    return;
                }
                firstPageCanvas.gameObject.SetActive(false);
                crewmatesCanvas.gameObject.SetActive(false);
                leftSailorCanvas.gameObject.SetActive(true);

                leftSailor = crew.GetSeconds()[leftSailorId];

                if (leftSailor.GetType().Equals(typeof(Second)))
                {
                    DisplayCrewCharacter((Second)leftSailor, true);
                }
            }
            private void UpdateRightSailor()
            {
                if (rightSailorId < 0)
                {
                    rightSailorCanvas.gameObject.SetActive(false);
                    return;
                }
                rightSailorCanvas.gameObject.SetActive(true);

                rightSailor = crew.GetSeconds()[rightSailorId];

                if (rightSailor.GetType().Equals(typeof(Second)))
                {
                    DisplayCrewCharacter((Second)rightSailor, false);
                }
            }
            public void HandleLeftDropdown()
            {
                if (!leftDropdownController || !leftDropdownController.Dropdown || leftDropdownController.Dropdown.options.Count<=0)
                    return;

                string selectedRoleName = GetSelectedRoleName(leftDropdownController.Dropdown.value);
                if (leftSailor.GetRole().roleName.Equals(selectedRoleName))
                    return;

                EnableOption(leftSailor.GetRole().roleName, true);
                crew.SetSecondRole((Second)leftSailor, selectedRoleName);
                EnableOption(leftSailor.GetRole().roleName, false);

                UpdateLeftSailor();
            }
            public void HandleRightDropdown()
            {
                if (!rightDropdownController || !rightDropdownController.Dropdown || rightDropdownController.Dropdown.options.Count<=0)
                    return;
                
                string selectedRoleName = GetSelectedRoleName(rightDropdownController.Dropdown.value, false);
                if (rightSailor.GetRole().roleName.Equals(selectedRoleName)) 
                    return;

                EnableOption(rightSailor.GetRole().roleName, true);
                crew.SetSecondRole((Second)rightSailor, selectedRoleName);
                EnableOption(rightSailor.GetRole().roleName, false);

                UpdateRightSailor();
            }
            private void EnableOption(string _roleName, bool _enable)
            {
                if (crew.GetRoleByString(_roleName).MaxSailorWithThisRole == 1) // Ignores role that can be repeatable
                {
                    crew.GetRoleByString(_roleName).IsSelected = _enable;
                    rightDropdownController.EnableOption(_roleName, _enable);
                    leftDropdownController.EnableOption(_roleName, _enable);
                }
            }
            private string GetSelectedRoleName(int _val, bool _isLeft = true)
            {
                if (_isLeft)
                    return leftDropdownController.Dropdown.options[_val].text;
                else
                    return rightDropdownController.Dropdown.options[_val].text;
            }
            string GetSailorSkills(Sailor _sailor)
            {
                string skillList = "";
                foreach(var skill in _sailor.GetSkills())
                {
                    if (skill.Value != 0)
                        skillList += crew.GetRoleById(skill.Key).roleName + "\n";
                }
                return skillList;
            }
            string GetSailorSkillsLevel(Sailor _sailor)
            {
                string skillList = "";
                foreach(var skill in _sailor.GetSkills())
                {
                    if (skill.Value != 0)
                        skillList += skill.Value + "\n";
                }
                return skillList;
            }
            private void UpdateSalary(Second _sailor, bool _isLeft, int _change)
            {
                if (_isLeft)
                {
                    int newPay = math.max(_sailor.GetPay()+_change, 0);
                    _sailor.SetPay(newPay);
                    leftSailorSalary.text = newPay.ToString();
                    if (newPay < _sailor.GetDesiredPay())
                    {
                        leftSailorSalary.color = Color.red;
                    }
                    else if (newPay > _sailor.GetDesiredPay())
                    {
                        leftSailorSalary.color = Color.green;
                    }
                    else
                    {
                        leftSailorSalary.color = Color.black;
                    }
                    leftSailorMutiny.ChangeValue(_sailor.GetMutiny());
                }
                else
                {
                    int newPay = math.max(_sailor.GetPay()+_change, 0);
                    _sailor.SetPay(newPay);
                    rightSailorSalary.text = newPay.ToString();
                    if (newPay < _sailor.GetDesiredPay())
                    {
                        rightSailorSalary.color = Color.red;
                    }
                    else if (newPay > _sailor.GetDesiredPay())
                    {
                        rightSailorSalary.color = Color.green;
                    }
                    else
                    {
                        rightSailorSalary.color = Color.black;
                    }
                    rightSailorMutiny.ChangeValue(_sailor.GetMutiny());
                }
            }
        #endregion
    }
}
