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
        public ERoleId id;
        public string roleName;
        public int maxSailorWithThisRole;
        private bool isSelected;

        public ERoleId Id { get => id; set => id = value; }
        public bool IsSelected { get => isSelected; set => isSelected = value; }
        public int MaxSailorWithThisRole { get => maxSailorWithThisRole; set => maxSailorWithThisRole = value; }
    }
}
