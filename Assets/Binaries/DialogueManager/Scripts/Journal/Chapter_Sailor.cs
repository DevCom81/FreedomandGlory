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
    public class Chapter_Sailor : Chapter
    {
        #region Champs
            //INSPECTOR
            [SerializeField] private Crew _crew;

            [Header("First Page")]
            [SerializeField] private Canvas _firstPageCanvas;
            [SerializeField] private TMP_Text _crewSizeText;
            [SerializeField] private Slider _crewHealthSlider;
            [SerializeField] private Slider _crewMutinySlider;
            
            [Header("Crewmates")]
            [SerializeField] private Canvas _crewmatesCanvas;
            [SerializeField] private TMP_Text _crewmateNumberText;
            [SerializeField] private TMP_Text _crewmateSalaryText;
            [SerializeField] private Button _crewmateSalaryMinus;
            [SerializeField] private Button _crewmateSalaryPlus;
            [SerializeField] private List<Role> _crewmatesRole;
            [SerializeField] private Transform _crewmateContent;
            [SerializeField] private GameObject _crewmateViewPrefab;
            [SerializeField] private Button _removeCrewmate;

            [Header("Left Sailor")]
            [SerializeField] private Canvas _leftSailorCanvas;
            [SerializeField] private Image _leftSailorSprite;
            [SerializeField] private TMP_Text _leftSailorName;
            [SerializeField] private StatSlider _leftSailorHealth;
            [SerializeField] private StatSlider _leftSailorMutiny;
            [SerializeField] private StatSlider _leftSailorHappiness;
            [SerializeField] private StatSlider _leftSailorTrust;
            [SerializeField] private TMP_Text _leftSailorSalary;
            [SerializeField] private Button _leftSailorAddSalary;
            [SerializeField] private Button _leftSailorRemoveSalary;
            [SerializeField] private DropDownController _leftDropdownController;
            [SerializeField] private TMP_Text _LeftSkillList;
            [SerializeField] private TMP_Text _LeftSkillLevelList;

            [Header("Right Sailor")]
            [SerializeField] private Canvas _rightSailorCanvas;
            [SerializeField] private Image _rightSailorSprite;
            [SerializeField] private TMP_Text _rightSailorName;
            [SerializeField] private StatSlider _rightSailorHealth;
            [SerializeField] private StatSlider _rightSailorMutiny;
            [SerializeField] private StatSlider _rightSailorHappiness;
            [SerializeField] private StatSlider _rightSailorTrust;
            [SerializeField] private TMP_Text _rightSailorSalary;
            [SerializeField] private Button _rightSailorAddSalary;
            [SerializeField] private Button _rightSailorRemoveSalary;
            [SerializeField] private DropDownController _rightDropdownController;
            [SerializeField] private TMP_Text _rightSkillList;
            [SerializeField] private TMP_Text _rightSkillLevelList;

            // Private
            private Sailor _leftSailor;
            private int _leftSailorId = -1;
            private Sailor _rightSailor;
            private int _rightSailorId = -1;
            private List<GameObject> _crewmateViews = new List<GameObject>();

        #endregion

        #region Unity Life Cycle
        private void Start() 
        {
            CrewmateRoleView.UpdatedCrewmateRole.AddListener(OnUpdatedCrewmateRole);
            CrewmateRoleView.RoleViewUpdate.AddListener(UpdateAllCrewmateRoleViews);
        }
        #endregion

        #region Navigation
            public override void StartChapter(bool readFromStart = true)
            {
                _pageCount = (_crew.SecondCount()%2 != 0) ? _crew.SecondCount()/2 + 2 : _crew.SecondCount()/2 + 1;
                _currentPage = readFromStart ? 0 : _pageCount-1; ;

                if (readFromStart)
                {
                    SetFirstPage();
                }
                else
                {
                    if (_crew.SecondCount() < 1)
                    {
                        SetFirstPage();
                    }
                    else
                    {
                        _leftSailorId = (_crew.SecondCount()%2 != 0) ? _crew.SecondCount()-1 : _crew.SecondCount()-2;
                        _rightSailorId = (_crew.SecondCount()%2 != 0) ? -1 : _crew.SecondCount()-1;
                    }
                    UpdateLeftSailor();
                    UpdateRightSailor();  
                }
            }
            private void SetFirstPage()
            {
                _leftSailorId = -2;
                _rightSailorId = -1;

                _firstPageCanvas.gameObject.SetActive(true);
                _leftSailorCanvas.gameObject.SetActive(false);
                _rightSailorCanvas.gameObject.SetActive(false);
                _crewSizeText.text = "Taille de l'équipage : " + _crew.TotalCrewCount();
                _crewHealthSlider.value = _crew.GetHealthAverage();
                _crewMutinySlider.value = _crew.GetMunityAverage();
                DisplayCrewmatesStats();
            }
            public override void EndChapter()
            {
                _leftSailorCanvas.gameObject.SetActive(false);
                _rightSailorCanvas.gameObject.SetActive(false);
                _firstPageCanvas.gameObject.SetActive(false);
                _crewmatesCanvas.gameObject.SetActive(false);
            }
            public override void PageLeft()
            {
                base.PageLeft();

                if (_leftSailorId == -2)
                {
                    return;
                }
                if (_leftSailorId == 0) 
                {
                    SetFirstPage();
                }
                else
                {
                    _leftSailorId -= 2;
                    _rightSailorId = (_rightSailorId == -1) ? _crew.SecondCount()-2 : _rightSailorId - 2;
                    UpdateRightSailor();
                    UpdateLeftSailor();
                }
            }
            public override void PageRight()
            {
                base.PageRight();

                if (_leftSailorId < _crew.SecondCount()-2)
                {
                    _leftSailorId += 2;
                    _rightSailorId = (_rightSailorId + 2 >=_crew.SecondCount()) ? -1 : _rightSailorId + 2;

                    UpdateRightSailor();
                    UpdateLeftSailor();
                } 
            }
        #endregion
        #region Crewmates
            public void DisplayCrewmatesStats()
            {
                _crewmateSalaryMinus.onClick.RemoveAllListeners();
                _crewmateSalaryMinus.onClick.AddListener(() => AddCrewmatePay(-1));
                _crewmateSalaryPlus.onClick.RemoveAllListeners();
                _crewmateSalaryPlus.onClick.AddListener(() => AddCrewmatePay(1));
                _crewmatesCanvas.gameObject.SetActive(true);
                _crewmateSalaryText.text = _crew.GetCrewMateSalary().ToString();
                _crewmateNumberText.text = "Matelots : "+_crew.CrewmateCount();

                foreach(GameObject item in _crewmateViews)
                {
                    Destroy(item);
                }
                _crewmateViews.Clear();

                foreach(Role r in _crewmatesRole)
                {
                    GameObject newCrewmateView = Instantiate(_crewmateViewPrefab, _crewmateContent);
                    newCrewmateView.GetComponent<CrewmateRoleView>().Set(r);
                    _crewmateViews.Add(newCrewmateView);
                }
            }
            private void AddCrewmatePay(int value)
            {
                _crew.AddCrewmatePay(value);
                _crewmateSalaryText.text = _crew.GetCrewMateSalary().ToString();
            }
            private void OnUpdatedCrewmateRole()
            {
                if (_crew.CrewmateManager.GetCrewmatesByRole(ERoleId.CREWMATE) <= 0)
                    _removeCrewmate.interactable = false;
                else
                    _removeCrewmate.interactable = true;
            }
            private void UpdateAllCrewmateRoleViews()
            {
                foreach(GameObject item in _crewmateViews)
                {
                    item.GetComponent<CrewmateRoleView>().UpdateView();
                }
            }
            public void OnRemoveCrewmate()
            {
                _crew.CrewmateManager.RemoveCrewmate();
                _crewmateNumberText.text = "Matelots : "+_crew.CrewmateCount();
                UpdateAllCrewmateRoleViews();
            }
        #endregion
        #region CrewCharacterDisplay
            private void DisplayCrewCharacter(Second sailor, bool isLeft)
            {
                if (isLeft)
                {
                    if (_leftDropdownController.Dropdown.options.Count == 0)
                    {
                        SetDropdownOptions(_leftDropdownController);
                    }

                    _leftSailorSprite.sprite = sailor.GetSprite();
                    _leftSailorName.text = sailor.GetName();
                    _leftSailorHealth.ChangeValue(sailor.GetHealth());
                    _leftSailorMutiny.ChangeValue(sailor.GetMutiny());
                    _leftSailorHappiness.ChangeValue(sailor.GetHappiness());
                    _leftSailorTrust.ChangeValue(sailor.GetTrust());
                    UpdateSalary(sailor, true, 0);
                    _leftSailorAddSalary.onClick.RemoveAllListeners();
                    _leftSailorAddSalary.onClick.AddListener(() => UpdateSalary(sailor, true, 1));
                    _leftSailorRemoveSalary.onClick.RemoveAllListeners();
                    _leftSailorRemoveSalary.onClick.AddListener(() => UpdateSalary(sailor, true, -1));

                    int roleId = _leftDropdownController.Dropdown.options.FindIndex(o => string.Equals(o.text, sailor.GetRole().roleName));
                    _leftDropdownController.Dropdown.captionText.text = sailor.GetRole().roleName;
                    _leftDropdownController.Dropdown.value = roleId;

                    _LeftSkillList.text = GetSailorSkills(sailor);
                    _LeftSkillLevelList.text = GetSailorSkillsLevel(sailor);
                }
                else
                {
                    if (_rightDropdownController.Dropdown.options.Count == 0)
                    {
                        SetDropdownOptions(_rightDropdownController);
                    }

                    _rightSailorSprite.sprite = sailor.GetSprite();
                    _rightSailorName.text = sailor.GetName();
                    _rightSailorHealth.ChangeValue(sailor.GetHealth());
                    _rightSailorMutiny.ChangeValue(sailor.GetMutiny());
                    _rightSailorHappiness.ChangeValue(sailor.GetHappiness());
                    _rightSailorTrust.ChangeValue(sailor.GetTrust());
                    UpdateSalary(sailor, false, 0);
                    _rightSailorAddSalary.onClick.RemoveAllListeners();
                    _rightSailorAddSalary.onClick.AddListener(() => UpdateSalary(sailor, false, 1));
                    _rightSailorRemoveSalary.onClick.RemoveAllListeners();
                    _rightSailorRemoveSalary.onClick.AddListener(() => UpdateSalary(sailor, false, -1));

                    int roleId = _rightDropdownController.Dropdown.options.FindIndex(o => string.Equals(o.text, sailor.GetRole().roleName));
                    _rightDropdownController.Dropdown.captionText.text = sailor.GetRole().roleName;
                    _rightDropdownController.Dropdown.value = roleId ;

                    _rightSkillList.text = GetSailorSkills(sailor);
                    _rightSkillLevelList.text = GetSailorSkillsLevel(sailor);
                }
            }
            private void SetDropdownOptions(DropDownController dropDownController)
            {
                dropDownController.Dropdown.ClearOptions();

                if (_crew.GetRoles().Count > 0)
                {
                    foreach (Role r in _crew.GetRoles())
                    {
                        dropDownController.Dropdown.options.Add(new TMP_Dropdown.OptionData(r.roleName));

                        if (_crew.GetSecondWithRole(r.Id)>=r.MaxSailorWithThisRole)
                            dropDownController.EnableOption(r.roleName, false);
                    }
                }

                foreach(Sailor s in _crew.GetSeconds())
                {
                    EnableOption(s.GetRole().roleName, false); // Will disable role already taken in dropdown selection
                }
            }
            private void UpdateLeftSailor()
            {
                if (_leftSailorId < 0)
                {
                    _leftSailorCanvas.gameObject.SetActive(false);
                    return;
                }
                _firstPageCanvas.gameObject.SetActive(false);
                _crewmatesCanvas.gameObject.SetActive(false);
                _leftSailorCanvas.gameObject.SetActive(true);

                _leftSailor = _crew.GetSeconds()[_leftSailorId];

                if (_leftSailor.GetType().Equals(typeof(Second)))
                {
                    DisplayCrewCharacter((Second)_leftSailor, true);
                }
            }
            private void UpdateRightSailor()
            {
                if (_rightSailorId < 0)
                {
                    _rightSailorCanvas.gameObject.SetActive(false);
                    return;
                }
                _rightSailorCanvas.gameObject.SetActive(true);

                _rightSailor = _crew.GetSeconds()[_rightSailorId];

                if (_rightSailor.GetType().Equals(typeof(Second)))
                {
                    DisplayCrewCharacter((Second)_rightSailor, false);
                }
            }
            public void HandleLeftDropdown()
            {
                if (!_leftDropdownController || !_leftDropdownController.Dropdown || _leftDropdownController.Dropdown.options.Count<=0)
                    return;

                string selectedRoleName = GetSelectedRoleName(_leftDropdownController.Dropdown.value);
                if (_leftSailor.GetRole().roleName.Equals(selectedRoleName))
                    return;

                EnableOption(_leftSailor.GetRole().roleName, true);
                _crew.SetSecondRole((Second)_leftSailor, selectedRoleName);
                EnableOption(_leftSailor.GetRole().roleName, false);

                UpdateLeftSailor();
            }
            public void HandleRightDropdown()
            {
                if (!_rightDropdownController || !_rightDropdownController.Dropdown || _rightDropdownController.Dropdown.options.Count<=0)
                    return;
                
                string selectedRoleName = GetSelectedRoleName(_rightDropdownController.Dropdown.value, false);
                if (_rightSailor.GetRole().roleName.Equals(selectedRoleName)) 
                    return;

                EnableOption(_rightSailor.GetRole().roleName, true);
                _crew.SetSecondRole((Second)_rightSailor, selectedRoleName);
                EnableOption(_rightSailor.GetRole().roleName, false);

                UpdateRightSailor();
            }
            private void EnableOption(string roleName, bool enable)
            {
                if (_crew.GetRoleByString(roleName).MaxSailorWithThisRole == 1) // Ignores role that can be repeatable
                {
                    _crew.GetRoleByString(roleName).IsSelected = enable;
                    _rightDropdownController.EnableOption(roleName, enable);
                    _leftDropdownController.EnableOption(roleName, enable);
                }
            }
            private string GetSelectedRoleName(int val, bool isLeft = true)
            {
                if (isLeft)
                    return _leftDropdownController.Dropdown.options[val].text;
                else
                    return _rightDropdownController.Dropdown.options[val].text;
            }
            string GetSailorSkills(Sailor s)
            {
                string skillList = "";
                foreach(var skill in s.GetSkills())
                {
                    if (skill.Value != 0)
                        skillList += _crew.GetRoleById(skill.Key).roleName + "\n";
                }
                return skillList;
            }
            string GetSailorSkillsLevel(Sailor s)
            {
                string skillList = "";
                foreach(var skill in s.GetSkills())
                {
                    if (skill.Value != 0)
                        skillList += skill.Value + "\n";
                }
                return skillList;
            }
            private void UpdateSalary(Second s, bool isLeft, int change)
            {
                if (isLeft)
                {
                    int newPay = math.max(s.GetPay()+change, 0);
                    s.SetPay(newPay);
                    _leftSailorSalary.text = newPay.ToString();
                    if (newPay < s.GetDesiredPay())
                    {
                        _leftSailorSalary.color = Color.red;
                    }
                    else if (newPay > s.GetDesiredPay())
                    {
                        _leftSailorSalary.color = Color.green;
                    }
                    else
                    {
                        _leftSailorSalary.color = Color.black;
                    }
                    _leftSailorMutiny.ChangeValue(s.GetMutiny());
                }
                else
                {
                    int newPay = math.max(s.GetPay()+change, 0);
                    s.SetPay(newPay);
                    _rightSailorSalary.text = newPay.ToString();
                    if (newPay < s.GetDesiredPay())
                    {
                        _rightSailorSalary.color = Color.red;
                    }
                    else if (newPay > s.GetDesiredPay())
                    {
                        _rightSailorSalary.color = Color.green;
                    }
                    else
                    {
                        _rightSailorSalary.color = Color.black;
                    }
                    _rightSailorMutiny.ChangeValue(s.GetMutiny());
                }
            }
        #endregion
    }
}
