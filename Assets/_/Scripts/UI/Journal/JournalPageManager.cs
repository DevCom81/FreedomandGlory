using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class JournalPageManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject pageLeft;
    [SerializeField] private GameObject pageRight;
    [SerializeField] private GameObject pageSingle;

    [Header("Left references")]
    [SerializeField] private TextMeshProUGUI leftTitle;
    [SerializeField] private Image leftPortrait;
    [SerializeField] private Transform leftStatsContainer; // parent for StatIcon prefabs
    [SerializeField] private Image leftMoodBarFill;

    [Header("Right references")]
    [SerializeField] private TextMeshProUGUI rightTitle;
    [SerializeField] private TextMeshProUGUI rightProgressText;
    [SerializeField] private Image rightProgressFill;

    [Header("Single references")]
    [SerializeField] private TextMeshProUGUI singleTitle;
    [SerializeField] private RectTransform singleContent; // Scroll content

    [Header("Navigation")]
    [SerializeField] private Button btnNext;
    [SerializeField] private Button btnPrev;
    [SerializeField] private TextMeshProUGUI pageNumberText;

    [Header("Prefabs")]
    [SerializeField] private GameObject statIconPrefab;
    [SerializeField] private GameObject officerPanelPrefab;

    [Header("Data")]
    public List<PageData> pages = new List<PageData>();
    private int currentIndex = 0;

    private void Awake()
    {
        btnNext.onClick.AddListener(NextPage);
        btnPrev.onClick.AddListener(PrevPage);

        // TEST FILL (remove in production)
        if (pages.Count == 0) PopulateTestPages();

        ShowPage(0);
    }

    private void PopulateTestPages()
    {
        pages.Add(new PageData { type = PageType.DoubleBoat });
        pages.Add(new PageData { type = PageType.Inventory });
        // Add officer pages dynamically if you have OfficerData assets
    }

    public void ShowPage(int index)
    {
        if (pages == null || pages.Count == 0) return;
        index = Mathf.Clamp(index, 0, pages.Count - 1);
        currentIndex = index;
        var data = pages[index];

        // reset panels
        pageLeft.SetActive(false);
        pageRight.SetActive(false);
        pageSingle.SetActive(false);

        switch (data.type)
        {
            case PageType.DoubleBoat:
                pageLeft.SetActive(true);
                pageRight.SetActive(true);
                FillBoatPages();
                break;
            case PageType.Inventory:
                pageSingle.SetActive(true);
                FillInventory();
                break;
            case PageType.Officer:
                pageLeft.SetActive(true);
                FillOfficerPage(data.officer);
                break;
            case PageType.LogNarration:
                pageSingle.SetActive(true);
                FillNarration(data.narrEvent);
                break;
            case PageType.LogCombat:
                pageSingle.SetActive(true);
                FillCombat(data.combat);
                break;
        }

        UpdateNavUI();
    }

    private void UpdateNavUI()
    {
        pageNumberText.text = $"{currentIndex + 1} / {pages.Count}";
        btnPrev.interactable = currentIndex > 0;
        btnNext.interactable = currentIndex < pages.Count - 1;
    }

    #region Fillers (examples)
    private void FillBoatPages()
    {
        leftTitle.text = "Caractéristiques du Navire";
        leftPortrait.sprite = null; // assign si tu veux image navire
        ClearContainer(leftStatsContainer);
        CreateStat("Coque", "50");
        CreateStat("Vitesse", "12");
        CreateStat("Capacité", "30");

        rightTitle.text = "Capitaine : Jean Duval";
        rightProgressText.text = "Chapitre 3 - Progression";
        SetProgress(rightProgressFill, 0.45f);
    }

    private void FillInventory()
    {
        singleTitle.text = "Inventaire";
        // Clear and instantiate items into singleContent (ScrollRect content)
    }

    private void FillOfficerPage(OfficerData officer)
    {
        leftTitle.text = officer.officerName;
        leftPortrait.sprite = officer.portrait;
        ClearContainer(leftStatsContainer);
        CreateStat("For", officer.strength.ToString());
        CreateStat("Agi", officer.agility.ToString());
        CreateStat("Acc", officer.accuracy.ToString());
        // mood
        SetMood(leftMoodBarFill, (float)officer.constitution / 10f);
    }

    private void FillNarration(NarrationEvent e)
    {
        singleTitle.text = "Journal: Choix";
        // Fill text in singleContent
    }

    private void FillCombat(CombatResult r)
    {
        singleTitle.text = "Combat: Résultat";
        // Fill
    }
    #endregion

    #region Helpers
    private void CreateStat(string label, string value)
    {
        if (statIconPrefab == null || leftStatsContainer == null) return;
        var go = Instantiate(statIconPrefab, leftStatsContainer);
        var texts = go.GetComponentsInChildren<TextMeshProUGUI>();
        if (texts.Length >= 1) texts[0].text = label;
        if (texts.Length >= 2) texts[1].text = value;
    }

    private void ClearContainer(Transform t)
    {
        if (t == null) return;
        for (int i = t.childCount - 1; i >= 0; --i) Destroy(t.GetChild(i).gameObject);
    }

    private void SetProgress(Image fillImage, float value)
    {
        if (fillImage == null) return;
        fillImage.fillAmount = Mathf.Clamp01(value);
    }

    private void SetMood(Image fillImage, float value)
    {
        SetProgress(fillImage, value);
    }
    #endregion

    public void NextPage() => ShowPage(currentIndex + 1);
    public void PrevPage() => ShowPage(currentIndex - 1);
}
