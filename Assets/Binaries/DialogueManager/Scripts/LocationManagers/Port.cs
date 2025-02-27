using System;
using System.Collections;
using System.Collections.Generic;
using Quests;
using Stat;
using StoryManager;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

namespace StoryManager
{
    public class Port : Location
    {
        //SERIALIZED FIELDS
        [SerializeField] private ShipStat _shipStat;
        [SerializeField] private TMP_Text _repairButtonText;
        
        [Header("Recrutement")]
        [SerializeField] private Button _recruitButton;
        [SerializeField] private Canvas _recruitCanvas;
        [SerializeField] private TMP_Text _recruitInfo;
        [SerializeField] private TMP_Text _recruitNumber;
        [SerializeField] private Button _recruitMinus;
        [SerializeField] private Button _recruitPlus;
        [SerializeField] private Button _recruitValidate;

        [Header("Repair")]
        [SerializeField] private Canvas _repairCanvas;
        [SerializeField] private TMP_Text _repairInfo;
        [SerializeField] private TMP_Text _repairNumber;
        [SerializeField] private TMP_Text _repairCostText;
        [SerializeField] private Button _repairMinus;
        [SerializeField] private Button _repairPlus;
        [SerializeField] private Button _repairValidate;
        [SerializeField] private Button _repairClosed;

        //PRIVATE
        private System.Random _random = new System.Random();
        private int _maxRecruitable = 1;
        private int _currentRecruits = 0;
        private int _shipDamages;
        private int _currentRepairPercentage;
        private int _repairCost;

        #region Recruitement
        public void SetRecruitementPopUp()
        {
            _recruitCanvas.gameObject.SetActive(true);
            _maxRecruitable = /*_random.Next(2, 3+_crew.GetCaptain()._reputation)*/5;
            _currentRecruits = (_maxRecruitable>0)? 1 : 0;

            _recruitInfo.text = _maxRecruitable + " matelots sont prêts à rejoindre votre équipage";
            _recruitNumber.text = _currentRecruits.ToString();

            if (_currentRecruits <= 0)
                _recruitMinus.interactable = false;
            if (_currentRecruits > 0)
                _recruitMinus.interactable = true;
            if (_currentRecruits < _maxRecruitable)
                _recruitPlus.interactable = true;
            if (_currentRecruits >= _maxRecruitable)
                _recruitPlus.interactable = false;
        }
        public void OnRecruitMinus()
        {
            _currentRecruits--;
            _recruitNumber.text = _currentRecruits.ToString();
            if (_currentRecruits < 0)
                _recruitMinus.interactable = false;
            if (_currentRecruits < _maxRecruitable)
                _recruitPlus.interactable = true;
        }
        public void OnRecruitPlus()
        {
            _currentRecruits++;
            _recruitNumber.text = _currentRecruits.ToString();
            if (_currentRecruits >= _maxRecruitable)
                _recruitPlus.interactable = false;
            if (_currentRecruits > 0)
                _recruitMinus.interactable = true;
        }
        public void OnRecruitValidate()
        {
            _crew.CrewmateManager.AddCrewmate(_currentRecruits);
            _recruitCanvas.gameObject.SetActive(false);
        }
        public void OnRecruitClose()
        {
            _recruitCanvas.gameObject.SetActive(false);
        }
        #endregion
        #region Reparation
        public void SetRepairPopUp()
        {
            _shipDamages = (int)((_shipStat.MaxHealth - _shipStat.CurrentHealth)/_shipStat.MaxHealth * 100);
            _currentRepairPercentage = _shipDamages;
            _repairCost = _currentRepairPercentage * 2;

            _repairInfo.text = "Votre navire est endommagé à "+_shipDamages+"%";
            _repairNumber.text = _currentRepairPercentage.ToString();
            _repairCostText.text = "Cela vous coûtera "+_repairCost+" pieces";

            if (_currentRepairPercentage <= 0)
                _repairMinus.interactable = false;
            else
                _repairMinus.interactable = true;
                
            if (_currentRepairPercentage >= _shipDamages)
                _repairPlus.interactable = false;
            else
                _repairPlus.interactable = true;

            if (_repairCost > _crew.GetMoney())
                _repairValidate.interactable = false;
            else
                _repairValidate.interactable = true;
        }
        public void OnRepairMinus()
        {
            if ((_currentRepairPercentage%5)==0)
                _currentRepairPercentage-=5;
            else
                _currentRepairPercentage = _currentRepairPercentage/5 * 5;
            _repairNumber.text = _currentRepairPercentage.ToString();
            
            if (_currentRepairPercentage <= 0)
                _repairMinus.interactable = false;
            if (_currentRepairPercentage < _shipDamages)
                _repairPlus.interactable = true;

            _repairCost = _currentRepairPercentage * 2;
            _repairCostText.text = "Cela vous coûtera "+_repairCost+" pieces";
            if (_repairCost > _crew.GetMoney())
                _repairValidate.interactable = false;
            else
                _repairValidate.interactable = true;
        }
        public void OnRepairPlus()
        {
            if (_currentRepairPercentage + 5 > _shipDamages)
                _currentRepairPercentage = _shipDamages;
            else
                _currentRepairPercentage+=5;
            _repairNumber.text = _currentRepairPercentage.ToString();

            if (_currentRepairPercentage >= _shipDamages)
                _repairPlus.interactable = false;
            if (_currentRepairPercentage > 0)
                _repairMinus.interactable = true;

            _repairCost = _currentRepairPercentage * 2;
            _repairCostText.text = "Cela vous coûtera "+_repairCost+" pieces";
            if (_repairCost > _crew.GetMoney())
                _repairValidate.interactable = false;
            else
                _repairValidate.interactable = true;
        }
        public void OnRepairValidate()
        {
            _shipStat.CurrentHealth += _currentRepairPercentage * _shipStat.MaxHealth / 100f;
            if (_shipStat.MaxHealth - _shipStat.CurrentHealth < _shipStat.MaxHealth*0.01)
                _shipStat.CurrentHealth =_shipStat.MaxHealth;
            _crew.AddMoney(-_repairCost);
            SetRepairPopUp();
            QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.SHIP_LIFE, (int)_shipStat.CurrentHealth);
        }
        #endregion
        public override void OpenLocation()
        {
            base.OpenLocation();
            if (_crew.CrewmateCount()>=5) // Change this !!!
                _recruitButton.gameObject.SetActive(false);
            else
                _recruitButton.gameObject.SetActive(true);
        }
    }
}
