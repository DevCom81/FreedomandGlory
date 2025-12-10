using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Narration;

public class ChapterCarousel : MonoBehaviour
{
    [Header("Chapitres (auto detected si vide)")]
    [SerializeField] private List<ChapterItem> chapters = new List<ChapterItem>();

    [Header("Positions pré définies")]
    [SerializeField] private RectTransform prePrevious;
    [SerializeField] private RectTransform posPrevious;
    [SerializeField] private RectTransform posCenter;
    [SerializeField] private RectTransform posNext;
    [SerializeField] private RectTransform nextNext;

    [Header("Boutons")]
    [SerializeField] private Button buttonPrev;
    [SerializeField] private Button buttonNext;
    [SerializeField] private Button buttonPlay;

    [Header("Animation")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private bool animated = true;

    [Header("Taille des chapitres")]
    [SerializeField] private float sideScaleFactor = 1.5f;

    [Header("NarrationData")]
    [SerializeField] private SO_NarrationData narrationData;

    private int currentIndex = 0;

    // Initialize the carousel
    void Start()
    {
        if (chapters.Count == 0)
            chapters.AddRange(GetComponentsInChildren<ChapterItem>());

        for (int i = 0; i < chapters.Count; i++)
            chapters[i].index = i;

        buttonNext.onClick.AddListener(NextChapter);
        buttonPrev.onClick.AddListener(PreviousChapter);
        buttonPlay.onClick.AddListener(Play);

        UpdateChapterPositions(true);
        UpdateButtons();
    }

    void Update()
    {
        if (animated)
            UpdateChapterPositions(false);
    }

    // Update the visibility of navigation and play buttons
    void UpdateButtons()
    {
        buttonPrev.gameObject.SetActive(currentIndex > 0);
        buttonNext.gameObject.SetActive(currentIndex < chapters.Count - 1);

        if (chapters.Count > 0 && currentIndex >= 0 && currentIndex < chapters.Count)
        {
            ChapterItem current = chapters[currentIndex];
            bool canPlay = !current.locked;
            buttonPlay.gameObject.SetActive(canPlay);
        }
        else
        {
            buttonPlay.gameObject.SetActive(false);
        }
    }

    // Update chapter positions based on the current index
    void UpdateChapterPositions(bool instant)
    {
        for (int i = 0; i < chapters.Count; i++)
        {
            ChapterItem item = chapters[i];
            item.gameObject.SetActive(false);

            item.UpdateLockedIndicator();

            // Current Chapter
            if (i == currentIndex)
            {
                item.gameObject.SetActive(true);
                MoveToPosition(item, posCenter, instant, 1f);
            }
            // Previous Chapter
            else if (i == currentIndex - 1 && currentIndex - 1 >= 0)
            {
                item.gameObject.SetActive(true);
                MoveToPosition(item, posPrevious, instant, 1f / sideScaleFactor);
            }
            // Next Chapter
            else if (i == currentIndex + 1 && currentIndex + 1 < chapters.Count)
            {
                item.gameObject.SetActive(true);
                MoveToPosition(item, posNext, instant, 1f / sideScaleFactor);
            }
            // Before previous Chapter
            else if (i == currentIndex - 2 && currentIndex - 2 >= 0 && prePrevious != null)
            {
                item.gameObject.SetActive(true);
                MoveToPosition(item, prePrevious, instant, 1f / (sideScaleFactor * 1.2f));
            }
            // After next Chapter
            else if (i == currentIndex + 2 && currentIndex + 2 < chapters.Count && nextNext != null)
            {
                item.gameObject.SetActive(true);
                MoveToPosition(item, nextNext, instant, 1f / (sideScaleFactor * 1.2f));
            }
        }

        UpdateButtons();
    }

    // Move a chapter item to a target position, rotation, and scale
    void MoveToPosition(ChapterItem item, RectTransform target, bool instant, float scale)
    {
        Vector3 targetScale = Vector3.one * scale;

        if (instant)
        {
            item.rectTransform.position = target.position;
            item.rectTransform.rotation = target.rotation;
            item.rectTransform.localScale = targetScale;
        }
        else
        {
            item.rectTransform.position = Vector3.Lerp(
                item.rectTransform.position,
                target.position,
                Time.deltaTime * moveSpeed);

            item.rectTransform.rotation = Quaternion.Lerp(
                item.rectTransform.rotation,
                target.rotation,
                Time.deltaTime * moveSpeed);

            item.rectTransform.localScale = Vector3.Lerp(
                item.rectTransform.localScale,
                targetScale,
                Time.deltaTime * moveSpeed);
        }
    }

    // Navigate to the next chapter
    private void NextChapter()
    {
        if (currentIndex < chapters.Count - 1)
            currentIndex++;

        UpdateChapterPositions(false);
        UpdateButtons();
    }

    // Navigate to the previous chapter
    private void PreviousChapter()
    {
        if (currentIndex > 0)
            currentIndex--;

        UpdateChapterPositions(false);
        UpdateButtons();
    }

    // Play the currently selected chapter
    private void Play()
    {
        ChapterItem current = chapters[currentIndex];
        if (current.locked) return;

        narrationData.CurrentSceneID = current.chapterID;
        narrationData.CurrentPassageID = string.Empty;
        SceneLoader.Load(current.scene);
    }
}