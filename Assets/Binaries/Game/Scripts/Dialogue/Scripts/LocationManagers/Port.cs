using System;
using System.Collections;
using System.Collections.Generic;
using Boat;
using Quests;
using Dialogue;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

namespace Locations
{
    public class Port : Location
    {
        //SERIALIZED FIELDS
        [SerializeField] private BoatStats shipStat;
        
        [Header("Recrutement")]
        [SerializeField] private Button recruitButton;
        [SerializeField] private Canvas recruitCanvas;
        [SerializeField] private TMP_Text recruitInfo;
        [SerializeField] private TMP_Text recruitNumber;
        [SerializeField] private Button recruitMinus;
        [SerializeField] private Button recruitPlus;
        [SerializeField] private Button recruitValidate;

        [Header("Repair")]
        [SerializeField] private Canvas repairCanvas;
        [SerializeField] private TMP_Text repairInfo;
        [SerializeField] private TMP_Text repairNumber;
        [SerializeField] private TMP_Text repairCostText;
        [SerializeField] private Button repairMinus;
        [SerializeField] private Button repairPlus;
        [SerializeField] private Button repairValidate;
        [SerializeField] private Button repairClosed;

        //PRIVATE
        private System.Random random = new System.Random();
        private int maxRecruitable = 1;
        private int currentRecruits = 0;
        private int shipDamages;
        private int currentRepairPercentage;
        private int repairCost;

        #region Recruitement
        public void SetRecruitementPopUp()
        {
            recruitCanvas.gameObject.SetActive(true);
            maxRecruitable = /*_random.Next(2, 3+_crew.GetCaptain()._reputation)*/5;
            currentRecruits = (maxRecruitable>0)? 1 : 0;

            recruitInfo.text = maxRecruitable + " matelots sont prêts à rejoindre votre équipage";
            recruitNumber.text = currentRecruits.ToString();

            if (currentRecruits <= 0)
                recruitMinus.interactable = false;
            if (currentRecruits > 0)
                recruitMinus.interactable = true;
            if (currentRecruits < maxRecruitable)
                recruitPlus.interactable = true;
            if (currentRecruits >= maxRecruitable)
                recruitPlus.interactable = false;
        }
        public void OnRecruitMinus()
        {
            currentRecruits--;
            recruitNumber.text = currentRecruits.ToString();
            if (currentRecruits < 0)
                recruitMinus.interactable = false;
            if (currentRecruits < maxRecruitable)
                recruitPlus.interactable = true;
        }
        public void OnRecruitPlus()
        {
            currentRecruits++;
            recruitNumber.text = currentRecruits.ToString();
            if (currentRecruits >= maxRecruitable)
                recruitPlus.interactable = false;
            if (currentRecruits > 0)
                recruitMinus.interactable = true;
        }
        public void OnRecruitValidate()
        {
            crew.CrewmateManager.AddCrewmate(currentRecruits);
            recruitCanvas.gameObject.SetActive(false);
        }
        public void OnRecruitClose()
        {
            recruitCanvas.gameObject.SetActive(false);
        }
        #endregion
        #region Reparation
        public void SetRepairPopUp()
        {
            repairCanvas.gameObject.SetActive(true);
            shipDamages = (int)((shipStat.MaxHealth - shipStat.CurrentHealth)/shipStat.MaxHealth * 100);
            currentRepairPercentage = shipDamages;
            repairCost = currentRepairPercentage * 2;

            repairInfo.text = "Votre navire est endommagé à "+shipDamages+"%";
            repairNumber.text = currentRepairPercentage.ToString();
            repairCostText.text = "Cela vous coûtera "+repairCost+" pieces";

            if (currentRepairPercentage <= 0)
                repairMinus.interactable = false;
            else
                repairMinus.interactable = true;
                
            if (currentRepairPercentage >= shipDamages)
                repairPlus.interactable = false;
            else
                repairPlus.interactable = true;

            if (repairCost > crew.GetMoney())
                repairValidate.interactable = false;
            else
                repairValidate.interactable = true;
        }
        public void OnRepairMinus()
        {
            if ((currentRepairPercentage%5)==0)
                currentRepairPercentage-=5;
            else
                currentRepairPercentage = currentRepairPercentage/5 * 5;
            repairNumber.text = currentRepairPercentage.ToString();
            
            if (currentRepairPercentage <= 0)
                repairMinus.interactable = false;
            if (currentRepairPercentage < shipDamages)
                repairPlus.interactable = true;

            repairCost = currentRepairPercentage * 2;
            repairCostText.text = "Cela vous coûtera "+repairCost+" pieces";
            if (repairCost > crew.GetMoney())
                repairValidate.interactable = false;
            else
                repairValidate.interactable = true;
        }
        public void OnRepairPlus()
        {
            if (currentRepairPercentage + 5 > shipDamages)
                currentRepairPercentage = shipDamages;
            else
                currentRepairPercentage+=5;
            repairNumber.text = currentRepairPercentage.ToString();

            if (currentRepairPercentage >= shipDamages)
                repairPlus.interactable = false;
            if (currentRepairPercentage > 0)
                repairMinus.interactable = true;

            repairCost = currentRepairPercentage * 2;
            repairCostText.text = "Cela vous coûtera "+repairCost+" pieces";
            if (repairCost > crew.GetMoney())
                repairValidate.interactable = false;
            else
                repairValidate.interactable = true;
        }
        public void OnRepairValidate()
        {
            shipStat.CurrentHealth += currentRepairPercentage * shipStat.MaxHealth / 100f;
            if (shipStat.MaxHealth - shipStat.CurrentHealth < shipStat.MaxHealth*0.01)
                shipStat.CurrentHealth =shipStat.MaxHealth;
            crew.AddMoney(-repairCost);
            SetRepairPopUp();
            QuestObserver.Instance.OnCrewStatChanged.Invoke(ECrewStat.SHIP_LIFE, (int)shipStat.CurrentHealth);
        }
        #endregion
        public override void OpenLocation(bool stay = false)
        {
            base.OpenLocation();
            if (crew.CrewmateCount()>=5) // Change this !!!
                recruitButton.gameObject.SetActive(false);
            else
                recruitButton.gameObject.SetActive(true);
        }
    }
}
