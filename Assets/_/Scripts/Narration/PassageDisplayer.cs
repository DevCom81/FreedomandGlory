using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace Narration
{
    public class PassageDisplayer : MonoBehaviour
    {
        [field: SerializeField] private Image Background;
        [field: SerializeField] private Image ImageLeftCharacter;
        [field: SerializeField] private Image ImageRightCharacter;
        [field: SerializeField] private TMP_Text PassageBody;
        [field: SerializeField] private Transform ChoicesHolder;
        [field: SerializeField] private GameObject ChoicePrefab;
        [field: SerializeField] public Button NextPassagButton;

        [Header("Characters Infos")]
        [field: SerializeField] private TMP_Text NameLeftCharacter;
        [field: SerializeField] private TMP_Text NameRightCharacter;
        [field: SerializeField] private GameObject NameLeftBackground;
        [field: SerializeField] private GameObject NameRightBackground;

        [Header("Speaker Highlight Settings")]
        [field: SerializeField] private float speakerAlpha = 1f;
        [field: SerializeField] private float speakerScale = 1.05f;
        [field: SerializeField] private float listenerAlpha = 0.5f;
        [field: SerializeField] private float listenerScale = 1f;

        [Header("Highlight Settings")]
        [field: SerializeField] private float highlightDuration = 0.25f;
        [field: SerializeField] private Ease highlightEase = Ease.OutQuad;

        private List<GameObject> Choices = new List<GameObject>();

        [Header("Manager")]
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
                _newChoice.Button.onClick.AddListener(() => StartCoroutine(SelectChoiceDelay(choice.Value)));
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

            if (NameLeftBackground != null) NameLeftBackground.SetActive(isLeftCharacter);
            if (NameRightBackground != null) NameRightBackground.SetActive(!isLeftCharacter);

            if (isLeftCharacter)
            {
                AnimateCharacter(ImageLeftCharacter, NameLeftCharacter, speakerAlpha, speakerScale);
                AnimateCharacter(ImageRightCharacter, NameRightCharacter, listenerAlpha, listenerScale);
            }
            else
            {
                AnimateCharacter(ImageLeftCharacter, NameLeftCharacter, listenerAlpha, listenerScale);
                AnimateCharacter(ImageRightCharacter, NameRightCharacter, speakerAlpha, speakerScale);
            }
        }
        public void SetNoCharacterTalking(bool isOffscreenSpeaker = false)
        {
            AnimateCharacter(ImageLeftCharacter, null, listenerAlpha, listenerScale);
            AnimateCharacter(ImageRightCharacter, null, listenerAlpha, listenerScale);

            if (isOffscreenSpeaker)
            {
                if (NameLeftCharacter != null)
                {
                    NameLeftCharacter.gameObject.SetActive(true);
                    AnimateName(NameLeftCharacter, speakerAlpha);
                }

                if (NameRightCharacter != null)
                    NameRightCharacter.gameObject.SetActive(false);

                if (NameLeftBackground != null) NameLeftBackground.SetActive(true);
                if (NameRightBackground != null) NameRightBackground.SetActive(false);
            }
            else
            {
                if (NameLeftCharacter != null)
                    NameLeftCharacter.gameObject.SetActive(false);
                if (NameRightCharacter != null)
                    NameRightCharacter.gameObject.SetActive(false);

                if (NameLeftBackground != null) NameLeftBackground.SetActive(false);
                if (NameRightBackground != null) NameRightBackground.SetActive(false);
            }
        }
        public void SetBody(string passageBody)
        {
            PassageBody.text = passageBody;
        }
        private void AnimateCharacter(Image image, TMP_Text name, float targetAlpha, float targetScale)
        {
            if (image != null)
            {
                float startAlpha = image.color.a;

                DOTween.To(
                    () => startAlpha,
                    a =>
                    {
                        Color c = image.color;
                        c.a = a;
                        image.color = c;
                    },
                    targetAlpha,
                    highlightDuration
                );

                image.transform.DOScale(targetScale, highlightDuration)
                    .SetEase(highlightEase);
            }

            if (name != null)
            {
                float startAlpha = name.color.a;

                DOTween.To(
                    () => startAlpha,
                    a =>
                    {
                        Color c = name.color;
                        c.a = a;
                        name.color = c;
                    },
                    targetAlpha,
                    highlightDuration
                );
            }
        }
        private void AnimateName(TMP_Text name, float targetAlpha)
        {
            if (name == null)
                return;

            float startAlpha = name.color.a;

            DOTween.To(
                () => startAlpha,
                a =>
                {
                    Color c = name.color;
                    c.a = a;
                    name.color = c;
                },
                targetAlpha,
                highlightDuration
            );
        }
        private IEnumerator SelectChoiceDelay(string passageId)
        {
            yield return new WaitForSeconds(0.15f);

            var method = NarrationManager?.GetType().GetMethod("ReadPassage", new[] { typeof(string) });
            if (method != null)
            {
                method.Invoke(NarrationManager, new object[] { passageId });
                yield break;
            }

            Debug.LogError("[PassageDisplayer] Impossible de sélectionner le choix: NarrationManager n'expose pas ReadPassage(string).");
        }
    }
}