using System;
using System.Collections;
using System.Collections.Generic;
using Boat;
using Narration;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CrewManagement
{
    public class Chapter_ShipLogbook : JournalChapter
    {
        [Header("Data References")]
        [SerializeField] private Crew crew;
        [SerializeField] private BoatStats boatStats;
        [SerializeField] private SO_NarrationData narrationData;

        [Header("Canvas")]
        [SerializeField] private Canvas logbookCanvas;

        [Header("Page Container")]
        [SerializeField] private RectTransform pageContainer;

        [Header("Boat Stats Page")]
        [SerializeField] private RectTransform pageBoatStats;
        [SerializeField] private Image boatImage;
        [SerializeField] private TMP_InputField captainNameInput;
        [SerializeField] private Slider boatHealthSlider;
        [SerializeField] private TMP_Text boatHealthText;

        [Header("Officer Pages")]
        [SerializeField] private GameObject officerPagePrefab;
        [SerializeField] private Transform officerPagesParent;

        [Header("Inventory Page")]
        [SerializeField] private RectTransform pageInventory;
        [SerializeField] private Transform inventoryContentParent;
        [SerializeField] private GameObject inventoryItemPrefab;

        [Header("History Page")]
        [SerializeField] private RectTransform pageHistory;
        [SerializeField] private Transform historyContentParent;
        [SerializeField] private GameObject historyEntryPrefab;

        [Header("Navigation")]
        [SerializeField] private Button buttonPreviousPage;
        [SerializeField] private Button buttonNextPage;
        [SerializeField] private TMP_Text pageNumberText;

        private List<RectTransform> allPages = new List<RectTransform>();
        private List<GameObject> instantiatedOfficerPages = new List<GameObject>();
        private List<GameObject> instantiatedInventoryItems = new List<GameObject>();
        private List<GameObject> instantiatedHistoryEntries = new List<GameObject>();

        private void Start()
        {
            if (buttonPreviousPage != null)
                buttonPreviousPage.onClick.AddListener(OnPreviousPage);
            if (buttonNextPage != null)
                buttonNextPage.onClick.AddListener(OnNextPage);
            if (captainNameInput != null)
                captainNameInput.onEndEdit.AddListener(OnCaptainNameChanged);
        }

        public override void StartChapter(bool readFromStart = true)
        {
            isReadFromStart = readFromStart;
            
            if (logbookCanvas != null)
                logbookCanvas.gameObject.SetActive(true);

            InitializePages();
            LoadBoatStats();
            CreateOfficerPages();
            LoadInventory();
            LoadHistory();

            currentPage = 0;
            ShowPage(currentPage);
        }

        public override void EndChapter()
        {
            if (logbookCanvas != null)
                logbookCanvas.gameObject.SetActive(false);

            ClearInstantiatedObjects();
        }

        private void InitializePages()
        {
            allPages.Clear();

            if (pageBoatStats != null)
                allPages.Add(pageBoatStats);

            // Officer pages will be added dynamically in CreateOfficerPages()

            if (pageInventory != null)
                allPages.Add(pageInventory);

            if (pageHistory != null)
                allPages.Add(pageHistory);

            pageCount = allPages.Count;
        }

        private void ShowPage(int pageIndex)
        {
            if (allPages.Count == 0) return;

            pageIndex = Mathf.Clamp(pageIndex, 0, allPages.Count - 1);
            currentPage = pageIndex;

            // Hide all pages
            foreach (var page in allPages)
            {
                if (page != null)
                    page.gameObject.SetActive(false);
            }

            // Show current page
            if (pageIndex < allPages.Count && allPages[pageIndex] != null)
                allPages[pageIndex].gameObject.SetActive(true);

            UpdatePageNumber();
            UpdateNavigationButtons();
        }

        private void UpdatePageNumber()
        {
            if (pageNumberText != null)
            {
                pageNumberText.text = $"Page {currentPage + 1} / {pageCount}";
            }
        }

        private void UpdateNavigationButtons()
        {
            if (buttonPreviousPage != null)
                buttonPreviousPage.interactable = currentPage > 0;

            if (buttonNextPage != null)
                buttonNextPage.interactable = currentPage < pageCount - 1;
        }

        private void OnPreviousPage()
        {
            if (currentPage > 0)
            {
                currentPage--;
                ShowPage(currentPage);
            }
            else
            {
                prevChapterEvent.Invoke();
            }
        }

        private void OnNextPage()
        {
            if (currentPage < pageCount - 1)
            {
                currentPage++;
                ShowPage(currentPage);
            }
            else
            {
                nextChapterEvent.Invoke();
            }
        }

        public override void PageLeft()
        {
            OnPreviousPage();
        }

        public override void PageRight()
        {
            OnNextPage();
        }

        private void LoadBoatStats()
        {
            if (crew == null || boatStats == null) return;

            // Load captain name
            if (captainNameInput != null)
            {
                Captain captain = crew.GetCaptain();
                if (captain != null)
                    captainNameInput.text = captain.GetName();
            }

            // Load boat health
            if (boatHealthSlider != null)
            {
                boatHealthSlider.minValue = 0;
                boatHealthSlider.maxValue = boatStats.MaxHealth;
                boatHealthSlider.value = boatStats.CurrentHealth;
            }

            if (boatHealthText != null)
            {
                boatHealthText.text = $"{Mathf.RoundToInt(boatStats.CurrentHealth)} / {Mathf.RoundToInt(boatStats.MaxHealth)}";
            }

            // Load boat image (if available)
            // Note: You may need to add a boatSprite field to Crew or BoatStats
            // For now, this is a placeholder
            if (boatImage != null)
            {
                // boatImage.sprite = crew.boatSprite; // Uncomment when boat sprite is added
            }
        }

        private void CreateOfficerPages()
        {
            if (crew == null || officerPagePrefab == null || officerPagesParent == null) return;

            ClearOfficerPages();

            List<Second> officers = crew.EmployedSeconds;
            if (officers == null || officers.Count == 0) return;

            // Insert officer pages after boat stats page
            int insertIndex = 1;

            foreach (Second officer in officers)
            {
                GameObject officerPageObj = Instantiate(officerPagePrefab, officerPagesParent != null ? officerPagesParent : pageContainer);
                instantiatedOfficerPages.Add(officerPageObj);

                RectTransform officerPageRect = officerPageObj.GetComponent<RectTransform>();
                if (officerPageRect != null)
                {
                    // Configure rect transform
                    officerPageRect.anchorMin = Vector2.zero;
                    officerPageRect.anchorMax = Vector2.one;
                    officerPageRect.sizeDelta = Vector2.zero;
                    officerPageRect.anchoredPosition = Vector2.zero;

                    // Insert into allPages list
                    if (insertIndex <= allPages.Count)
                        allPages.Insert(insertIndex, officerPageRect);
                    else
                        allPages.Add(officerPageRect);

                    insertIndex++;
                }

                // Setup officer data
                SetupOfficerPage(officerPageObj, officer);
            }

            pageCount = allPages.Count;
        }

        private void SetupOfficerPage(GameObject officerPageObj, Second officer)
        {
            if (officer == null) return;

            // Get officer name
            string officerName = officer.GetName();

            // Try to get Character enum from officer name
            Character character = GetCharacterFromOfficerName(officerName);

            // Get StatsSO
            StatsSO statsSO = StatsUtils.GetStats(character);
            if (statsSO == null) return;

            // Get Levels
            Levels levels = StatsManager.GetLevels(character);

            // Setup portrait
            Image portraitImage = officerPageObj.GetComponentInChildren<Image>();
            if (portraitImage != null)
            {
                Sprite officerSprite = officer.GetSprite();
                if (officerSprite != null)
                    portraitImage.sprite = officerSprite;
                else if (statsSO.characterSprite != null)
                    portraitImage.sprite = statsSO.characterSprite;
            }

            // Setup name
            TMP_Text nameText = officerPageObj.GetComponentInChildren<TMP_Text>();
            if (nameText != null)
            {
                nameText.text = officerName;
            }

            // Setup radar chart
            StatsRadarChartUI radarChart = officerPageObj.GetComponentInChildren<StatsRadarChartUI>();
            if (radarChart != null && levels != null)
            {
                radarChart.SetStats(levels);
            }

            // Setup stats text (optional - if you have text elements for individual stats)
            TMP_Text[] statTexts = officerPageObj.GetComponentsInChildren<TMP_Text>();
            if (statTexts != null && levels != null)
            {
                // You can customize this to display individual stats
                // For example, find specific text elements and update them
            }
        }

        private Character GetCharacterFromOfficerName(string officerName)
        {
            // Map officer names to Character enum
            // Adjust this mapping based on your actual character names
            if (string.IsNullOrEmpty(officerName)) return Character.None;

            string nameLower = officerName.ToLower();
            
            if (nameLower.Contains("valka")) return Character.Valka;
            if (nameLower.Contains("javier")) return Character.Javier;
            if (nameLower.Contains("florian")) return Character.Florian;
            if (nameLower.Contains("matelot1")) return Character.Matelot1;
            if (nameLower.Contains("matelot2")) return Character.Matelot2;
            if (nameLower.Contains("matelot3")) return Character.Matelot3;

            return Character.None;
        }

        private void LoadInventory()
        {
            if (crew == null || crew.inventory == null || inventoryContentParent == null || inventoryItemPrefab == null) return;

            ClearInventoryItems();

            var inventoryItems = crew.inventory.GetInventoryItems();
            if (inventoryItems == null) return;

            foreach (var itemPair in inventoryItems)
            {
                if (itemPair.Key == null) continue;

                GameObject itemObj = Instantiate(inventoryItemPrefab, inventoryContentParent);
                instantiatedInventoryItems.Add(itemObj);

                SetupInventoryItem(itemObj, itemPair.Key, itemPair.Value);
            }
        }

        private void SetupInventoryItem(GameObject itemObj, InventoryManagement.ItemData itemData, int quantity)
        {
            // Find UI elements in the prefab
            Image iconImage = itemObj.GetComponentInChildren<Image>();
            TMP_Text[] texts = itemObj.GetComponentsInChildren<TMP_Text>();

            // Setup icon
            if (iconImage != null && itemData.sprite != null)
            {
                iconImage.sprite = itemData.sprite;
            }

            // Setup texts (name and quantity)
            if (texts != null && texts.Length >= 2)
            {
                texts[0].text = itemData.itemName ?? "Unknown Item";
                texts[1].text = $"x{quantity}";
            }
            else if (texts != null && texts.Length >= 1)
            {
                texts[0].text = $"{itemData.itemName ?? "Unknown Item"} x{quantity}";
            }
        }

        private void LoadHistory()
        {
            if (narrationData == null || historyContentParent == null || historyEntryPrefab == null) return;

            ClearHistoryEntries();

            if (narrationData.Choices == null || narrationData.Choices.Count == 0) return;

            foreach (var choice in narrationData.Choices)
            {
                GameObject entryObj = Instantiate(historyEntryPrefab, historyContentParent);
                instantiatedHistoryEntries.Add(entryObj);

                SetupHistoryEntry(entryObj, choice.Key, choice.Value);
            }
        }

        private void SetupHistoryEntry(GameObject entryObj, string choicePassageId, string outcomePassageId)
        {
            TMP_Text[] texts = entryObj.GetComponentsInChildren<TMP_Text>();

            if (texts == null || texts.Length == 0) return;

            // Setup chapter/scene name (if available)
            if (texts.Length > 0 && narrationData != null)
            {
                texts[0].text = narrationData.CurrentSceneID ?? "Unknown Chapter";
            }

            // Setup choice description
            if (texts.Length > 1)
            {
                texts[1].text = $"Choix: {choicePassageId}";
            }

            // Setup outcome description
            if (texts.Length > 2)
            {
                texts[2].text = $"Résultat: {outcomePassageId}";
            }

            // Setup timestamp (if available)
            if (texts.Length > 3)
            {
                texts[3].text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            }
        }

        private void OnCaptainNameChanged(string newName)
        {
            if (crew == null) return;

            Captain captain = crew.GetCaptain();
            if (captain != null)
            {
                crew.data.captainData.sailorData.sailorName = newName;
                captain.sailorData.sailorName = newName;
            }
        }

        private void ClearInstantiatedObjects()
        {
            ClearOfficerPages();
            ClearInventoryItems();
            ClearHistoryEntries();
        }

        private void ClearOfficerPages()
        {
            foreach (var page in instantiatedOfficerPages)
            {
                if (page != null)
                    Destroy(page);
            }
            instantiatedOfficerPages.Clear();
        }

        private void ClearInventoryItems()
        {
            foreach (var item in instantiatedInventoryItems)
            {
                if (item != null)
                    Destroy(item);
            }
            instantiatedInventoryItems.Clear();
        }

        private void ClearHistoryEntries()
        {
            foreach (var entry in instantiatedHistoryEntries)
            {
                if (entry != null)
                    Destroy(entry);
            }
            instantiatedHistoryEntries.Clear();
        }
    }
}

