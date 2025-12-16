using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CrewManagement
{
    public class JournalManager : JournalChapter
    {
        [Header("Canvas")]
        [SerializeField] private Canvas logbookCanvas;

        [Header("Page Prefabs")]
        [SerializeField] private GameObject pageBoatPrefab;
        [SerializeField] private GameObject pageOfficerPrefab; // Prefab unique pour tous les officiers
        [SerializeField] private GameObject pageInventoryPrefab;
        [SerializeField] private GameObject pageHistoryPrefab;

        [Header("Page Container")]
        [SerializeField] private Transform pageContainer;

        [Header("Navigation")]
        [SerializeField] private Button buttonPreviousPage;
        [SerializeField] private Button buttonNextPage;
        [SerializeField] private TMP_Text pageNumberText;

        [Header("Available Officers")]
        [SerializeField] private List<string> availableOfficerNames = new List<string> { "Javier", "Valka", "Alejandro", "AshenWolf", "Jumeaux" };

        private List<GameObject> availablePages = new List<GameObject>();
        private Dictionary<string, GameObject> officerPages = new Dictionary<string, GameObject>();
        private int currentPageIndex = 0;

        private void Start()
        {
            if (buttonPreviousPage != null)
                buttonPreviousPage.onClick.AddListener(OnPreviousPage);
            if (buttonNextPage != null)
                buttonNextPage.onClick.AddListener(OnNextPage);
        }

        public override void StartChapter(bool readFromStart = true)
        {
            isReadFromStart = readFromStart;

            if (logbookCanvas != null)
                logbookCanvas.gameObject.SetActive(true);

            BuildAvailablePages();
            ShowPage(0);
        }

        public override void EndChapter()
        {
            if (logbookCanvas != null)
                logbookCanvas.gameObject.SetActive(false);

            HideAllPages();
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

        private void BuildAvailablePages()
        {
            // Effacer les pages existantes
            HideAllPages();
            ClearOfficerPages();
            availablePages.Clear();

            // Toujours ajouter la page du bateau en premier
            if (pageBoatPrefab != null)
            {
                availablePages.Add(pageBoatPrefab);
            }

            // Créer les pages des officiers débloqués en utilisant le prefab unique
            foreach (string officerName in availableOfficerNames)
            {
                if (IsOfficerUnlocked(officerName))
                {
                    GameObject officerPage = CreateOfficerPage(officerName);
                    if (officerPage != null)
                    {
                        availablePages.Add(officerPage);
                        officerPages[officerName] = officerPage;
                    }
                }
            }

            // Toujours ajouter les pages de l'inventaire et de l'historique
            if (pageInventoryPrefab != null)
            {
                availablePages.Add(pageInventoryPrefab);
            }

            if (pageHistoryPrefab != null)
            {
                availablePages.Add(pageHistoryPrefab);
            }

            pageCount = availablePages.Count;
        }

        private GameObject CreateOfficerPage(string officerName)
        {
            if (pageOfficerPrefab == null || pageContainer == null)
                return null;

            // Instancier le prefab
            GameObject officerPage = Instantiate(pageOfficerPrefab, pageContainer);
            officerPage.name = $"Page_{officerName}";
            officerPage.SetActive(false);

            // Ici vous pouvez configurer la page avec les données de l'officier
            // Par exemple, si votre prefab a un script qui prend le nom de l'officier
            // officerPage.GetComponent<OfficerPageUI>()?.Setup(officerName);

            return officerPage;
        }

        private void ClearOfficerPages()
        {
            foreach (var officerPage in officerPages.Values)
            {
                if (officerPage != null)
                    Destroy(officerPage);
            }
            officerPages.Clear();
        }

        private bool IsOfficerUnlocked(string officerName)
        {
            // TODO: Implémenter la logique pour vérifier si l'officer est débloqué
            // Cela pourrait vérifier UnlockedCharacters, les choix de story, etc.
            // Pour l'instant, retourner true pour tous (vous pouvez modifier cela)
            
            // Exemple: Vérifier si le character est dans UnlockedCharacters
            // Character character = GetCharacterFromName(nom de l'officer);
            // return UnlockedCharacters.IsCharacterUnlocked(personnage);
            
            return true; // Modifier cette logique en fonction de votre système de déblocage
        }

        private void ShowPage(int index)
        {
            if (availablePages.Count == 0) return;

            index = Mathf.Clamp(index, 0, availablePages.Count - 1);
            currentPageIndex = index;

            // Hide all pages
            HideAllPages();

            // Show current page
            if (index < availablePages.Count && availablePages[index] != null)
            {
                availablePages[index].SetActive(true);
            }

            UpdatePageNumber();
            UpdateNavigationButtons();
        }

        private void HideAllPages()
        {
            if (pageBoatPrefab != null)
                pageBoatPrefab.SetActive(false);
            
            // Désactiver toutes les pages d'officiers
            foreach (var officerPage in officerPages.Values)
            {
                if (officerPage != null)
                    officerPage.SetActive(false);
            }
            
            if (pageInventoryPrefab != null)
                pageInventoryPrefab.SetActive(false);
            if (pageHistoryPrefab != null)
                pageHistoryPrefab.SetActive(false);
        }

        private void OnPreviousPage()
        {
            if (currentPageIndex > 0)
            {
                currentPageIndex--;
                ShowPage(currentPageIndex);
            }
            else
            {
                prevChapterEvent.Invoke();
            }
        }

        private void OnNextPage()
        {
            if (currentPageIndex < availablePages.Count - 1)
            {
                currentPageIndex++;
                ShowPage(currentPageIndex);
            }
            else
            {
                nextChapterEvent.Invoke();
            }
        }

        private void UpdatePageNumber()
        {
            if (pageNumberText != null)
            {
                pageNumberText.text = $"Page {currentPageIndex + 1} / {availablePages.Count}";
            }
        }

        private void UpdateNavigationButtons()
        {
            if (buttonPreviousPage != null)
                buttonPreviousPage.interactable = currentPageIndex > 0;

            if (buttonNextPage != null)
                buttonNextPage.interactable = currentPageIndex < availablePages.Count - 1;
        }
    }
}
