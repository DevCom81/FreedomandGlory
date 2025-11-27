using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Narration
{
    public class PassageDisplayer : MonoBehaviour
    {
        [field: SerializeField] private Image Background;
        [field: SerializeField] private Image ImageLeftCharacter;
        [field: SerializeField] private Image ImageRightCharacter;
        [field: SerializeField] private TMP_Text NameLeftCharacter;
        [field: SerializeField] private TMP_Text NameRightCharacter;
        [field: SerializeField] private TMP_Text PassageBody;
        [field: SerializeField] private Transform ChoicesHolder;
        [field: SerializeField] private GameObject ChoicePrefab;
        [field: SerializeField] public Button NextPassagButton;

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
        public void SetBackground(string backgroundName)
        {
            if (NarrationManager.CurrentChapter.Backgrounds.ContainsKey(backgroundName))
                Background.sprite = NarrationManager.CurrentChapter.Backgrounds[backgroundName];
        }
        public void SetCharacter(string characterName, int pose = 0, bool isLeftCharacter = true, bool changeName = true)
        {
            // Cases where we want to remove character name and sprite
            if (characterName.Equals("none") || !NarrationManager.CurrentChapter.Characters.ContainsKey(characterName))
            {
                if (isLeftCharacter)
                {
                    NameLeftCharacter.gameObject.SetActive(false);
                    ImageLeftCharacter.gameObject.SetActive(false);
                }
                else
                {
                    NameRightCharacter.gameObject.SetActive(false);
                    ImageRightCharacter.gameObject.SetActive(false);
                }
                return;
            }
            // Sets character name and sprite
            if (isLeftCharacter)
            {
                if (NarrationManager.CurrentChapter.Characters[characterName].characterSprites.Count < pose + 1 )
                {
                    ImageLeftCharacter.gameObject.SetActive(false);
                }
                else
                {
                    ImageLeftCharacter.sprite = NarrationManager.CurrentChapter.Characters[characterName].characterSprites[pose];
                    ImageLeftCharacter.gameObject.SetActive(true);   
                }

                if (changeName)
                {
                    NameLeftCharacter.text = NarrationManager.CurrentChapter.Characters[characterName].characterName;   
                }
            }
            else
            {
                if (NarrationManager.CurrentChapter.Characters[characterName].characterSprites.Count < pose + 1 )
                {
                    ImageRightCharacter.gameObject.SetActive(false);
                }
                else
                {
                    ImageRightCharacter.sprite = NarrationManager.CurrentChapter.Characters[characterName].characterSprites[pose];
                    ImageRightCharacter.gameObject.SetActive(true);
                }
                
                if (changeName)
                {
                    NameRightCharacter.text = NarrationManager.CurrentChapter.Characters[characterName].characterName;   
                }
            }
        }
        public void SetCharacterTalking(bool isLeftCharacter = true)
        {
            NameLeftCharacter.gameObject.SetActive(isLeftCharacter);
            NameRightCharacter.gameObject.SetActive(!isLeftCharacter);
        }
        public void SetBody(string passageBody)
        {
            PassageBody.text = passageBody;
        }
    }

}
