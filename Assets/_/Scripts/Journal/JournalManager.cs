using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CrewManagement
{
    /// <summary>
    /// Gère la navigation entre les différents panels du journal
    /// Les panels sont déjà configurés dans la scène
    /// Crée dynamiquement une page par officier débloqué
    /// </summary>
    public class JournalManager : JournalChapter
    {
        [Header("Canvas")]
        [SerializeField] private Canvas logbookCanvas;

        [Header("Panels")]
        [SerializeField] private GameObject panelBoat;
        [SerializeField] private GameObject panelOfficerTemplate; // Template/prefab pour créer les pages d'officiers (peut être le Panel Officer de la scène)
        [SerializeField] private Transform officerPagesParent; // Parent où créer les pages d'officiers (optionnel)
        [SerializeField] private GameObject panelInventory;
        [SerializeField] private GameObject panelHistory;

        [Header("Navigation")]
        [SerializeField] private Button buttonPreviousPage;
        [SerializeField] private Button buttonNextPage;
        [SerializeField] private TMP_Text pageNumberText;
        [SerializeField] private Button buttonOpen;
        [SerializeField] private Button buttonClose;


        private List<GameObject> panels = new List<GameObject>();
        private List<GameObject> officerPages = new List<GameObject>();
        private Dictionary<GameObject, Character> officerPageCharacters = new Dictionary<GameObject, Character>();
        private int currentPageIndex = 0;

        private void Start()
        {
            // S'assurer que tous les panels statiques sont masqués au départ
            // (les panels d'officiers seront créés plus tard et seront masqués par défaut)
            if (panelBoat != null)
                panelBoat.SetActive(false);
            if (panelInventory != null)
                panelInventory.SetActive(false);
            if (panelHistory != null)
                panelHistory.SetActive(false);

            // Configurer les boutons
            if (buttonPreviousPage != null)
                buttonPreviousPage.onClick.AddListener(OnPreviousPage);
            if (buttonNextPage != null)
                buttonNextPage.onClick.AddListener(OnNextPage);
            if (buttonOpen != null)
                buttonOpen.onClick.AddListener(OpenJournal);
            if (buttonClose != null)
                buttonClose.onClick.AddListener(CloseJournal);
            
            // Puisque c'est une scène séparée, initialiser automatiquement le journal
            // Utiliser un petit délai pour s'assurer que TestingStats a débloqué les officiers
            StartCoroutine(InitializeJournalDelayed());
        }

        /// <summary>
        /// Initialise le journal avec un petit délai pour s'assurer que TestingStats a débloqué les officiers
        /// </summary>
        private System.Collections.IEnumerator InitializeJournalDelayed()
        {
            // Attendre la fin de la frame pour que tous les Start() soient exécutés
            yield return new WaitForEndOfFrame();
            
            // Attendre encore un peu pour que TestingStats débloque les officiers
            yield return new WaitForSeconds(0.1f);
            
            //StartChapter(true);
        }

        /// <summary>
        /// Construit la liste des panels disponibles
        /// Crée dynamiquement une page par officier débloqué
        /// </summary>
        private void BuildPanelsList()
        {
            panels.Clear();
            ClearOfficerPages();

            // Masquer tous les panels statiques au départ
            if (panelBoat != null)
                panelBoat.SetActive(false);
            if (panelInventory != null)
                panelInventory.SetActive(false);
            if (panelHistory != null)
                panelHistory.SetActive(false);

            // Ajouter le panel Boat en premier
            if (panelBoat != null)
            {
                panels.Add(panelBoat);
            }

            // Créer une page pour chaque officier débloqué
            List<Character> unlockedOfficers = UnlockedCharacters.unlockedCharacters;
            
            if (panelOfficerTemplate == null)
            {
                Debug.LogError("[JournalManager] panelOfficerTemplate n'est pas assigné ! Les pages d'officiers ne peuvent pas être créées.");
            }
            else
            {
                foreach (Character character in unlockedOfficers)
                {
                    if (character != Character.None)
                    {
                        GameObject officerPage = CreateOfficerPage(character);
                        if (officerPage != null)
                        {
                            panels.Add(officerPage);
                            officerPages.Add(officerPage);
                        }
                    }
                }
            }

            // Ajouter les panels Inventory et History
            if (panelInventory != null)
            {
                panels.Add(panelInventory);
            }
            
            if (panelHistory != null)
            {
                panels.Add(panelHistory);
            }

            pageCount = panels.Count;
            
            // S'assurer que tous les panels sont masqués après la construction
            HideAllPanels();
        }

        /// <summary>
        /// Crée une page d'officier pour un personnage spécifique
        /// </summary>
        private GameObject CreateOfficerPage(Character character)
        {
            if (panelOfficerTemplate == null)
            {
                return null;
            }

            // Utiliser le même parent que les autres panels (Journal Background) si possible
            Transform parent = null;
            if (officerPagesParent != null)
            {
                parent = officerPagesParent;
            }
            else if (panelBoat != null && panelBoat.transform.parent != null)
            {
                parent = panelBoat.transform.parent;
            }
            else
            {
                parent = transform;
            }
            
            // Désactiver temporairement StatsUI dans le template pour éviter que Start() soit appelé
            StatsUI templateStatsUI = panelOfficerTemplate.GetComponentInChildren<StatsUI>(true);
            bool wasStatsUIActive = false;
            if (templateStatsUI != null)
            {
                wasStatsUIActive = templateStatsUI.gameObject.activeSelf;
                templateStatsUI.gameObject.SetActive(false);
            }
            
            GameObject officerPage = Instantiate(panelOfficerTemplate, parent);
            officerPage.name = $"Panel_Officer_{character}";
            officerPage.SetActive(false);
            
            // Désactiver IMMÉDIATEMENT StatsGeneralUI pour éviter tout conflit avec la navigation du journal
            StatsGeneralUI generalUIInPage = officerPage.GetComponentInChildren<StatsGeneralUI>(true);
            if (generalUIInPage != null)
            {
                generalUIInPage.gameObject.SetActive(false);
            }
            
            // S'assurer que le RectTransform est correctement configuré
            RectTransform rectTransform = officerPage.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                // Copier la configuration du panelBoat si possible
                if (panelBoat != null)
                {
                    RectTransform boatRect = panelBoat.GetComponent<RectTransform>();
                    if (boatRect != null)
                    {
                        rectTransform.anchoredPosition = boatRect.anchoredPosition;
                        rectTransform.sizeDelta = boatRect.sizeDelta;
                        rectTransform.anchorMin = boatRect.anchorMin;
                        rectTransform.anchorMax = boatRect.anchorMax;
                        rectTransform.pivot = boatRect.pivot;
                    }
                }
            }

            // Réactiver StatsUI dans la nouvelle instance si nécessaire
            if (templateStatsUI != null)
            {
                StatsUI newStatsUI = officerPage.GetComponentInChildren<StatsUI>(true);
                if (newStatsUI != null)
                {
                    newStatsUI.gameObject.SetActive(wasStatsUIActive);
                }
                // Réactiver le template si nécessaire
                templateStatsUI.gameObject.SetActive(wasStatsUIActive);
            }

            // Stocker le personnage associé à cette page
            officerPageCharacters[officerPage] = character;

            // Essayer d'utiliser OfficerPageUI d'abord
            OfficerPageUI officerPageUI = officerPage.GetComponentInChildren<OfficerPageUI>(true);
            if (officerPageUI != null)
            {
                officerPageUI.SetCharacter(character);
            }
            else
            {
                // Sinon, utiliser StatsUI et configurer pour afficher ce personnage
                StatsUI statsUI = officerPage.GetComponentInChildren<StatsUI>(true);
                if (statsUI != null)
                {
                    // Désactiver l'auto-initialisation pour éviter que Start() affiche le mauvais personnage
                    // et pour éviter qu'il s'abonne aux événements de StatsGeneralUI
                    statsUI.DisableAutoInitialize();
                    
                    // Désactiver COMPLÈTEMENT StatsGeneralUI pour éviter le conflit avec la navigation du journal
                    StatsGeneralUI generalUI = officerPage.GetComponentInChildren<StatsGeneralUI>(true);
                    if (generalUI != null)
                    {
                        generalUI.gameObject.SetActive(false);
                    }

                    // Activer tous les composants UI nécessaires avant d'afficher le personnage
                    StatsCharacterUI charUI = statsUI.GetComponentInChildren<StatsCharacterUI>(true);
                    if (charUI != null && !charUI.gameObject.activeSelf)
                    {
                        charUI.gameObject.SetActive(true);
                    }
                    
                    StatsRadarChartUI radarUI = statsUI.GetComponentInChildren<StatsRadarChartUI>(true);
                    if (radarUI != null && !radarUI.gameObject.activeSelf)
                    {
                        radarUI.gameObject.SetActive(true);
                    }
                    
                    // Activer tous les SkillLevelUI
                    SkillLevelUI[] skillUIs = statsUI.GetComponentsInChildren<SkillLevelUI>(true);
                    foreach (var skillUI in skillUIs)
                    {
                        if (skillUI != null && !skillUI.gameObject.activeSelf)
                        {
                            skillUI.gameObject.SetActive(true);
                        }
                    }
                    
                    // Afficher ce personnage spécifique (sans initialiser StatsUI, donc sans s'abonner aux événements)
                    statsUI.ShowCharacter(character);
                }
            }

            return officerPage;
        }

        /// <summary>
        /// Nettoie les pages d'officiers créées
        /// </summary>
        private void ClearOfficerPages()
        {
            foreach (var page in officerPages)
            {
                if (page != null)
                    Destroy(page);
            }
            officerPages.Clear();
            officerPageCharacters.Clear();
        }

        public override void StartChapter(bool readFromStart = true)
        {
            isReadFromStart = readFromStart;

            if (logbookCanvas != null)
            {
                logbookCanvas.gameObject.SetActive(true);
            }
            else
            {
                Debug.LogError("[JournalManager] logbookCanvas est null ! Le journal ne peut pas s'afficher.");
            }

            // Reconstruire la liste au cas où les panels changent
            // Cette méthode est appelée après que TestingStats ait débloqué les officiers
            BuildPanelsList();

            // Afficher la première page
            if (readFromStart)
                currentPageIndex = 0;
            else
                currentPageIndex = panels.Count - 1;

            ShowPage(currentPageIndex);
        }

        /// <summary>
        /// Ouvre le journal (méthode publique pour être appelée depuis l'extérieur)
        /// </summary>
        public void OpenJournal()
        {
            StartChapter(true);
        }

        /// <summary>
        /// Ferme le journal (méthode publique pour être appelée depuis l'extérieur)
        /// </summary>
        public void CloseJournal()
        {
            EndChapter();
        }

        public override void EndChapter()
        {
            if (logbookCanvas != null)
                logbookCanvas.gameObject.SetActive(false);

            HideAllPanels();
            ClearOfficerPages();
        }

        public override void PageLeft()
        {
            OnPreviousPage();
        }

        public override void PageRight()
        {
            OnNextPage();
        }

        /// <summary>
        /// Affiche une page spécifique
        /// </summary>
        private void ShowPage(int index)
        {
            if (panels.Count == 0)
            {
                return;
            }

            index = Mathf.Clamp(index, 0, panels.Count - 1);
            currentPageIndex = index;
            currentPage = index;

            // Masquer tous les panels
            HideAllPanels();

            // Afficher le panel actuel
            if (index < panels.Count && panels[index] != null)
            {
                GameObject panelToShow = panels[index];
                
                // Vérifier et corriger CanvasGroup
                CanvasGroup canvasGroup = panelToShow.GetComponent<CanvasGroup>();
                if (canvasGroup != null)
                {
                    // S'assurer que le CanvasGroup permet l'affichage
                    if (canvasGroup.alpha < 1f)
                    {
                        canvasGroup.alpha = 1f;
                    }
                    if (!canvasGroup.interactable)
                    {
                        canvasGroup.interactable = true;
                    }
                    if (!canvasGroup.blocksRaycasts)
                    {
                        canvasGroup.blocksRaycasts = true;
                    }
                }
                
                // S'assurer que le panel est bien désactivé avant de l'activer (pour forcer le rafraîchissement)
                if (panelToShow.activeSelf)
                {
                    panelToShow.SetActive(false);
                }
                
                // Mettre le panel en premier dans la hiérarchie pour qu'il soit rendu au-dessus
                panelToShow.transform.SetAsLastSibling();
                
                // Activer le panel
                panelToShow.SetActive(true);
                
                // Si c'est une page d'officier, s'assurer qu'elle affiche le bon personnage
                if (officerPageCharacters.ContainsKey(panelToShow))
                {
                    Character character = officerPageCharacters[panelToShow];
                    RefreshOfficerPage(panelToShow, character);
                }
                // Si c'est le panel d'inventaire, rafraîchir l'inventaire
                else if (panelToShow == panelInventory)
                {
                    InventoryPageManager inventoryManager = panelToShow.GetComponentInChildren<InventoryPageManager>(true);
                    if (inventoryManager != null)
                    {
                        inventoryManager.RefreshInventory();
                    }
                }
                // Si c'est le panel d'historique, rafraîchir l'historique
                else if (panelToShow == panelHistory)
                {
                    HistoryPageManager historyManager = panelToShow.GetComponentInChildren<HistoryPageManager>(true);
                    if (historyManager != null)
                    {
                        historyManager.RefreshHistory();
                    }
                }
            }

            UpdatePageNumber();
            UpdateNavigationButtons();
        }

        /// <summary>
        /// Masque tous les panels
        /// </summary>
        private void HideAllPanels()
        {
            // Masquer tous les panels dans la liste
            foreach (var panel in panels)
            {
                if (panel != null && panel.activeSelf)
                {
                    panel.SetActive(false);
                }
            }
            
            // Aussi masquer les panels statiques directement (pour être sûr)
            if (panelBoat != null && panelBoat.activeSelf)
            {
                panelBoat.SetActive(false);
            }
            if (panelInventory != null && panelInventory.activeSelf)
            {
                panelInventory.SetActive(false);
            }
            if (panelHistory != null && panelHistory.activeSelf)
            {
                panelHistory.SetActive(false);
            }
            
            // Masquer aussi toutes les pages d'officiers créées dynamiquement
            foreach (var officerPage in officerPages)
            {
                if (officerPage != null && officerPage.activeSelf)
                {
                    officerPage.SetActive(false);
                }
            }
        }

        /// <summary>
        /// Gère le clic sur le bouton précédent
        /// </summary>
        private void OnPreviousPage()
        {
            if (currentPageIndex > 0)
            {
                currentPageIndex--;
                ShowPage(currentPageIndex);
            }
            else
            {
                // Si on est à la première page, aller au chapitre précédent
                prevChapterEvent.Invoke();
            }
        }

        /// <summary>
        /// Gère le clic sur le bouton suivant
        /// </summary>
        private void OnNextPage()
        {
            if (currentPageIndex < panels.Count - 1)
            {
                currentPageIndex++;
                ShowPage(currentPageIndex);
            }
            else
            {
                // Si on est à la dernière page, aller au chapitre suivant
                nextChapterEvent.Invoke();
            }
        }

        /// <summary>
        /// Met à jour l'affichage du numéro de page
        /// </summary>
        private void UpdatePageNumber()
        {
            if (pageNumberText != null)
            {
                pageNumberText.text = $"Page {currentPageIndex + 1} / {panels.Count}";
            }
        }

        /// <summary>
        /// Met à jour l'état des boutons de navigation
        /// </summary>
        private void UpdateNavigationButtons()
        {
            if (buttonPreviousPage != null)
                buttonPreviousPage.interactable = currentPageIndex > 0;

            if (buttonNextPage != null)
                buttonNextPage.interactable = currentPageIndex < panels.Count - 1;
        }

        /// <summary>
        /// Rafraîchit l'affichage d'une page d'officier
        /// </summary>
        private void RefreshOfficerPage(GameObject officerPage, Character character)
        {
            if (officerPage == null || character == Character.None)
                return;

            // Essayer OfficerPageUI d'abord
            OfficerPageUI officerPageUI = officerPage.GetComponentInChildren<OfficerPageUI>(true);
            if (officerPageUI != null)
            {
                officerPageUI.SetCharacter(character);
                return;
            }

            // Sinon utiliser StatsUI
            StatsUI statsUI = officerPage.GetComponentInChildren<StatsUI>(true);
            if (statsUI != null)
            {
                // S'assurer que StatsUI est actif avant d'appeler ShowCharacter
                if (!statsUI.gameObject.activeSelf)
                {
                    statsUI.gameObject.SetActive(true);
                }
                
                // Désactiver l'auto-initialisation si ce n'est pas déjà fait
                statsUI.DisableAutoInitialize();
                
                // S'assurer que StatsGeneralUI est désactivé pour éviter le conflit
                StatsGeneralUI generalUI = officerPage.GetComponentInChildren<StatsGeneralUI>(true);
                if (generalUI != null && generalUI.gameObject.activeSelf)
                {
                    generalUI.gameObject.SetActive(false);
                }
                
                // Activer tous les composants UI nécessaires
                StatsCharacterUI charUI = statsUI.GetComponentInChildren<StatsCharacterUI>(true);
                if (charUI != null && !charUI.gameObject.activeSelf)
                {
                    charUI.gameObject.SetActive(true);
                }
                
                StatsRadarChartUI radarUI = statsUI.GetComponentInChildren<StatsRadarChartUI>(true);
                if (radarUI != null && !radarUI.gameObject.activeSelf)
                {
                    radarUI.gameObject.SetActive(true);
                }
                
                // Activer tous les SkillLevelUI
                SkillLevelUI[] skillUIs = statsUI.GetComponentsInChildren<SkillLevelUI>(true);
                foreach (var skillUI in skillUIs)
                {
                    if (skillUI != null && !skillUI.gameObject.activeSelf)
                    {
                        skillUI.gameObject.SetActive(true);
                    }
                }
                
                statsUI.ShowCharacter(character);
            }
        }
    }
}
