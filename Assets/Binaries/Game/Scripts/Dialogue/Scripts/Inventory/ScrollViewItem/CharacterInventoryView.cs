using System.Collections;
using System.Collections.Generic;
using CrewManagement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MyNameSpace
{
    public class CharacterInventoryView : MonoBehaviour
    {
        #region Fields
        [Header("UI")]
        [SerializeField] public Button selectButton;
        [SerializeField] private TMP_Text sailorHealth;
        [SerializeField] private TMP_Text sailorMoral;
        [SerializeField] private TMP_Text sailorTrust;
        [SerializeField] private TMP_Text sailorMutiny;
        #endregion

        #region Methods
        public void Init(Second s)
        {
            selectButton.GetComponentInChildren<TMP_Text>().text = s.name;
            sailorHealth.text = s.GetHealth().ToString();
            sailorMoral.text = s.GetMoral().ToString();
            sailorTrust.text = s.GetTrust().ToString();
            sailorMutiny.text = s.GetMutiny().ToString();
        }
        #endregion
    }
}
