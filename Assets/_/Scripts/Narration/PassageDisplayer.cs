using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Narration
{
    public class PassageDisplayer : MonoBehaviour
    {
        [field: SerializeField] public Image Background;
        [field: SerializeField] public Image ImageLeftCharacter;
        [field: SerializeField] public Image ImageRightCharacter;
        [field: SerializeField] public TMP_Text NameLeftCharacter;
        [field: SerializeField] public TMP_Text NameRightCharacter;
        [field: SerializeField] public TMP_Text PassageBody;
        [field: SerializeField] public Transform ChoicesHolder;
        [field: SerializeField] public GameObject ChoicePrefab;

        private List<GameObject> Choices = new List<GameObject>();

        public NarrationManager NarrationManager;

        public void ResetChoices()
        {
            for (int i = 0; i < Choices.Count; i++)
            {
                Destroy(Choices[i]);
            }
            Choices.Clear();
        }
        
        public void SetChoices(Dictionary<string,string> choices)
        {
            ResetChoices();
            foreach (KeyValuePair<string,string> choice in choices)
            {
                GameObject _newChoicePrefab = Instantiate(ChoicePrefab, ChoicesHolder);
                Choices.Add(_newChoicePrefab);
                Choice _newChoice = _newChoicePrefab.GetComponent<Choice>();
                _newChoice.Description.text = choice.Key;
                _newChoice.Button.onClick.AddListener(() => NarrationManager.ReadPassage(choice.Value));
            }
        }
    }

}
