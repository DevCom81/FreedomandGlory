using System;
using System.Collections;
using System.Collections.Generic;
using Health;
using MyNameSpace;
using Stat;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CrewManagement
{
    public class Chapter_Inventaire : Chapter
    {
        [SerializeField] Crew _crew;
        [Header("Ship")]
        [SerializeField] ShipStat _shipStat;
        [SerializeField] Canvas _shipCanvas;
        [SerializeField] TMP_InputField _shipNameText;
        [SerializeField] StatSlider _shipHealth;
        [Header("Captain")]
        [SerializeField] Canvas _captaincanvas;
        [SerializeField] TMP_InputField _captainNameText;
        //[SerializeField] TMP_Text _reputationText;
        [SerializeField] TMP_Text _treasureText;
        [SerializeField] TMP_Text _captainSkillText;
        [SerializeField] TMP_Text _captainSkillLvlText;
        [SerializeField] StatSlider _captainHealth;
        private void Start() {
            _shipNameText.onEndEdit.AddListener(ShipNameChanged);
            _captainNameText.onEndEdit.AddListener(CaptainNameChanged);
        }
        public override void EndChapter()
        {
            _shipCanvas.gameObject.SetActive(false);
            _captaincanvas.gameObject.SetActive(false);
        }

        public override void StartChapter(bool readFromStart = true)
        {
            _shipCanvas.gameObject.SetActive(true);
            _captaincanvas.gameObject.SetActive(true);
            
            //Ship
            _shipNameText.text = _crew.shipName;
            _shipHealth.OkLimit = _shipStat.MaxHealth / 2;
            _shipHealth.BadLimit = _shipStat.MaxHealth * 10/100;
            _shipHealth.ChangeSliderMaximumValue((int)_shipStat.MaxHealth);
            _shipHealth.ChangeValue(_shipStat.CurrentHealth);

            //Captain
            Captain captain = _crew.GetCaptain();

            _captainNameText.text = _crew.GetCaptain().GetName();
            _treasureText.text = _crew.GetMoney().ToString();
            //_reputationText.text = captain.GetReputation().ToString();
            _captainHealth.ChangeValue(captain.GetHealth());

            string skillList = "";
            foreach(var skill in captain.GetSkills())
            {
                skillList += _crew.GetRoleById(skill.Key).roleName + "\n";
            }
            _captainSkillText.text = skillList;

            skillList = "";
            foreach(var skill in captain.GetSkills())
            {
                skillList += skill.Value + "\n";
            }
            _captainSkillLvlText.text = skillList;
        }
        private void ShipNameChanged(string newName)
        {
            _crew.shipName = newName;
        }
        private void CaptainNameChanged(string newName)
        {
            _crew.captain.sailorName = newName;
        }
    }
}
