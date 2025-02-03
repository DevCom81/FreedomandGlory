using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CrewManagement
{
    public enum ERoleId
    {
        CAPTAIN,
        CREWMATE,
        GUNNER,
        NAVIGATOR,
        DECKHAND,
        LOOKOUT,
    }

    [CreateAssetMenu(fileName = "Role", menuName = "Crew & Ship/Role", order = 2)]
    public class Role : ScriptableObject
    {
        public ERoleId _id;
        public string _name;
        private int currentWithRole = 0;
        public int _max;
        private bool _isSelected;

        public ERoleId Id { get => _id; set => _id = value; }
        public bool IsSelected { get => _isSelected; set => _isSelected = value; }
        public int Max { get => _max; set => _max = value; }
        public int CurrentWithRole { get => currentWithRole; set => currentWithRole = value; }
    }
}
