using System;
using System.Collections;
using System.Collections.Generic;
using Boat;
using MyNameSpace;
using Quests;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CrewManagement
{
    public class Chapter_ShipAndCaptain : JournalChapter
    {
        [SerializeField] Crew crew;
        [Header("Ship")]
        [SerializeField] BoatStats shipStat;
        [SerializeField] Canvas shipCanvas;
        [SerializeField] TMP_InputField shipNameText;
        [SerializeField] StatSlider shipHealth;
        [Header("Captain")]
        [SerializeField] Canvas captaincanvas;
        [SerializeField] TMP_InputField captainNameText;
        //[SerializeField] TMP_Text _reputationText;
        [SerializeField] TMP_Text treasureText;
        [SerializeField] TMP_Text captainSkillText;
        [SerializeField] TMP_Text captainSkillLvlText;
        [SerializeField] StatSlider captainHealth;
        private void Start() {
            shipNameText.onEndEdit.AddListener(ShipNameChanged);
            captainNameText.onEndEdit.AddListener(CaptainNameChanged);
        }
        public override void EndChapter()
        {
            shipCanvas.gameObject.SetActive(false);
            captaincanvas.gameObject.SetActive(false);
        }

        public override void StartChapter(bool readFromStart = true)
        {
            shipCanvas.gameObject.SetActive(true);
            captaincanvas.gameObject.SetActive(true);
            
            //Ship
            shipNameText.text = crew.data.shipName;
            shipHealth.OkLimit = shipStat.MaxHealth / 2;
            shipHealth.BadLimit = shipStat.MaxHealth * 10/100;
            shipHealth.ChangeSliderMaximumValue((int)shipStat.MaxHealth);
            shipHealth.ChangeValue(shipStat.CurrentHealth);

            //Captain
            Captain captain = crew.GetCaptain();

            captainNameText.text = crew.GetCaptain().GetName();
            treasureText.text = crew.GetMoney().ToString();
            //_reputationText.text = captain.GetReputation().ToString();
            captainHealth.ChangeValue(captain.GetHealth());

            string skillList = "";
            foreach(var skill in captain.GetSkills())
            {
                skillList += crew.GetRoleById(skill.Key).roleName + "\n";
            }
            captainSkillText.text = skillList;

            skillList = "";
            foreach(var skill in captain.GetSkills())
            {
                skillList += skill.Value + "\n";
            }
            captainSkillLvlText.text = skillList;
        }
        private void ShipNameChanged(string newName)
        {
            crew.data.shipName = newName;
            QuestObserver.Instance.OnEventHappens.Invoke("ShipNameChanged");
        }
        private void CaptainNameChanged(string newName)
        {
            crew.data.captainData.sailorData.sailorName = newName;
            crew.captain.sailorData.sailorName = newName;
            QuestObserver.Instance.OnEventHappens.Invoke("CaptainNameChanged");
        }
    }
}
