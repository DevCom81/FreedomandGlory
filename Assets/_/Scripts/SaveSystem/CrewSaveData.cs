using System;
using System.Collections.Generic;
using UnityEngine;

namespace SaveSystem
{
    /// <summary>
    /// Contient les données sauvegardées de l'équipage (liste des officiers).
    /// Aucune logique métier, uniquement des données.
    /// </summary>
    [Serializable]
    public class CrewSaveData
    {
        [Header("Officers")]
        [Tooltip("Liste de tous les officiers sélectionnés durant la narration")]
        public List<OfficerSaveData> officers = new List<OfficerSaveData>();

        [Header("Selection")]
        [Tooltip("Index de l'officier actuellement sélectionné (-1 si aucun)")]
        public int selectedOfficerIndex = -1;

        /// <summary>
        /// Constructeur par défaut.
        /// </summary>
        public CrewSaveData()
        {
            officers = new List<OfficerSaveData>();
            selectedOfficerIndex = -1;
        }

        /// <summary>
        /// Ajoute un officier à la liste (crée une copie).
        /// </summary>
        public void AddOfficer(OfficerSaveData officer)
        {
            if (officer != null)
            {
                officers.Add(officer.Clone());
            }
        }

        /// <summary>
        /// Retire un officier par son ID.
        /// </summary>
        public bool RemoveOfficer(string officerID)
        {
            if (string.IsNullOrEmpty(officerID))
                return false;

            int removed = officers.RemoveAll(o => o.officerID == officerID);
            return removed > 0;
        }

        /// <summary>
        /// Trouve un officier par son ID.
        /// </summary>
        public OfficerSaveData FindOfficer(string officerID)
        {
            if (string.IsNullOrEmpty(officerID))
                return null;

            return officers.Find(o => o.officerID == officerID);
        }

        /// <summary>
        /// Crée une copie des données de l'équipage.
        /// </summary>
        public CrewSaveData Clone()
        {
            var clone = new CrewSaveData
            {
                selectedOfficerIndex = this.selectedOfficerIndex
            };

            // Copier tous les officiers
            foreach (var officer in this.officers)
            {
                if (officer != null)
                {
                    clone.officers.Add(officer.Clone());
                }
            }

            return clone;
        }
    }
}

