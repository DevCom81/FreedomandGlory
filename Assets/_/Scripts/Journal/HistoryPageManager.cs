using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Narration;
using System.Collections.Generic;

namespace CrewManagement
{
    /// <summary>
    /// Gère l'affichage de l'historique de l'histoire dans la page Journal
    /// Affiche les choix faits, les victoires/défaites, et la progression
    /// </summary>
    public class HistoryPageManager : MonoBehaviour
    {
        [Header("Narration Data")]
        [SerializeField] private SO_NarrationData narrationData; // Peut être assigné dans l'Inspector ou chargé depuis Resources
        [SerializeField] private string narrationDataResourcePath = "Narration/NarrationData"; // Chemin dans Resources si non assigné

        [Header("Current Scene Display")]
        [SerializeField] private TMP_Text currentSceneText;

        [Header("Choices Display")]
        [SerializeField] private Transform choicesContainer;
        [SerializeField] private GameObject choiceItemPrefab; // Prefab avec TMP_Text pour afficher un choix

        [Header("Battle Results Display")]
        [SerializeField] private Transform battlesContainer;
        [SerializeField] private GameObject battleResultItemPrefab; // Prefab avec Image (icône victoire/défaite) + TMP_Text

        [Header("Battle Result Icons")]
        [SerializeField] private Sprite victoryIcon;
        [SerializeField] private Sprite defeatIcon;

        private void OnEnable()
        {
            RefreshHistory();
        }

        /// <summary>
        /// Rafraîchit tout l'affichage de l'historique
        /// </summary>
        public void RefreshHistory()
        {
            LoadNarrationData();
            RefreshCurrentScene();
            RefreshChoices();
            RefreshBattleResults();
        }

        /// <summary>
        /// Charge les données de narration depuis Resources ou NarrationManager si non assignées
        /// </summary>
        private void LoadNarrationData()
        {
            if (narrationData == null)
            {
                // Essayer de trouver NarrationManager dans la scène
                NarrationManager narrationManager = FindFirstObjectByType<NarrationManager>();
                if (narrationManager != null && narrationManager.NarrationData != null)
                {
                    narrationData = narrationManager.NarrationData;
                }
                // Sinon, essayer de charger depuis Resources
                else if (!string.IsNullOrEmpty(narrationDataResourcePath))
                {
                    narrationData = Resources.Load<SO_NarrationData>(narrationDataResourcePath);
                }
            }
        }

        /// <summary>
        /// Affiche la scène actuelle
        /// </summary>
        private void RefreshCurrentScene()
        {
            if (currentSceneText != null && narrationData != null)
            {
                if (!string.IsNullOrEmpty(narrationData.CurrentSceneID))
                {
                    currentSceneText.text = $"Scène actuelle: {narrationData.CurrentSceneID}";
                }
                else
                {
                    currentSceneText.text = "Aucune scène en cours";
                }
            }
        }

        /// <summary>
        /// Affiche tous les choix faits dans la narration
        /// </summary>
        private void RefreshChoices()
        {
            if (choicesContainer == null || choiceItemPrefab == null)
            {
                return;
            }

            // Nettoyer les anciens éléments
            foreach (Transform child in choicesContainer)
            {
                Destroy(child.gameObject);
            }

            if (narrationData != null && narrationData.Choices != null && narrationData.Choices.Count > 0)
            {
                foreach (var choice in narrationData.Choices)
                {
                    CreateChoiceItem(choice.Key, choice.Value);
                }
            }
            else
            {
                // Afficher un message si aucun choix n'a été fait
                GameObject emptyMessage = Instantiate(choiceItemPrefab, choicesContainer);
                TMP_Text text = emptyMessage.GetComponentInChildren<TMP_Text>();
                if (text != null)
                {
                    text.text = "Aucun choix effectué pour le moment";
                }
            }
        }

        /// <summary>
        /// Crée un élément d'affichage pour un choix
        /// </summary>
        private void CreateChoiceItem(string choicePassageID, string chosenPassageID)
        {
            GameObject choiceGO = Instantiate(choiceItemPrefab, choicesContainer);
            TMP_Text choiceText = choiceGO.GetComponentInChildren<TMP_Text>();

            if (choiceText != null)
            {
                // Formater l'affichage du choix
                choiceText.text = $"Choix: {choicePassageID} → {chosenPassageID}";
            }
        }

        /// <summary>
        /// Affiche tous les résultats de batailles
        /// </summary>
        private void RefreshBattleResults()
        {
            if (battlesContainer == null || battleResultItemPrefab == null)
            {
                return;
            }

            // Nettoyer les anciens éléments
            foreach (Transform child in battlesContainer)
            {
                Destroy(child.gameObject);
            }

            if (narrationData != null && narrationData.BattleResult != null)
            {
                SO_BattleResult battleResult = narrationData.BattleResult;

                // Afficher le résultat de la bataille si elle a été jouée
                if (battleResult.Result != EBattleResult.NOT_STARTED)
                {
                    CreateBattleResultItem(battleResult);
                }
                else
                {
                    // Afficher un message si aucune bataille n'a été jouée
                    GameObject emptyMessage = Instantiate(battleResultItemPrefab, battlesContainer);
                    TMP_Text text = emptyMessage.GetComponentInChildren<TMP_Text>();
                    Image iconImage = emptyMessage.GetComponentInChildren<Image>();
                    
                    if (text != null)
                    {
                        text.text = "Aucune bataille jouée pour le moment";
                    }
                    if (iconImage != null)
                    {
                        iconImage.gameObject.SetActive(false);
                    }
                }
            }
        }

        /// <summary>
        /// Crée un élément d'affichage pour un résultat de bataille
        /// </summary>
        private void CreateBattleResultItem(SO_BattleResult battleResult)
        {
            GameObject battleGO = Instantiate(battleResultItemPrefab, battlesContainer);
            
            Image iconImage = battleGO.GetComponentInChildren<Image>();
            TMP_Text resultText = battleGO.GetComponentInChildren<TMP_Text>();

            if (iconImage != null)
            {
                // Choisir l'icône selon le résultat
                if (battleResult.Result == EBattleResult.VICTORY)
                {
                    iconImage.sprite = victoryIcon;
                    iconImage.gameObject.SetActive(true);
                }
                else if (battleResult.Result == EBattleResult.DEFEAT)
                {
                    iconImage.sprite = defeatIcon;
                    iconImage.gameObject.SetActive(true);
                }
                else
                {
                    iconImage.gameObject.SetActive(false);
                }
            }

            if (resultText != null)
            {
                string resultString = battleResult.Result == EBattleResult.VICTORY ? "Victoire" : "Défaite";
                resultText.text = $"Bataille: {resultString}";
            }
        }
    }
}

