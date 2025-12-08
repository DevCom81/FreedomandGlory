using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChapterCarousel : MonoBehaviour
{
    [Header("Chapitres (auto detected si vide)")]
    public List<ChapterItem> chapters = new List<ChapterItem>();

    [Header("Positions pré définies")]
    public RectTransform prePrevious;  // nouvelle position pour chapitre avant previous
    public RectTransform posPrevious;
    public RectTransform posCenter;
    public RectTransform posNext;
    public RectTransform nextNext;     // nouvelle position pour chapitre après next

    [Header("Boutons")]
    public Button buttonPrev;
    public Button buttonNext;
    public Button buttonPlay;

    [Header("Animation")]
    public float moveSpeed = 10f;
    public bool animated = true;

    [Header("Taille des chapitres")]
    public float sideScaleFactor = 1.5f;

    private int currentIndex = 0;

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

    void UpdateButtons()
    {
        buttonPrev.gameObject.SetActive(currentIndex > 0);
        buttonNext.gameObject.SetActive(currentIndex < chapters.Count - 1);
    }

    void UpdateChapterPositions(bool instant)
    {
        for (int i = 0; i < chapters.Count; i++)
        {
            ChapterItem item = chapters[i];
            item.gameObject.SetActive(false);

            // Chapitre central
            if (i == currentIndex)
            {
                item.gameObject.SetActive(true);
                MoveToPosition(item, posCenter, instant, 1f);
            }
            // Chapitre précédent
            else if (i == currentIndex - 1 && currentIndex - 1 >= 0)
            {
                item.gameObject.SetActive(true);
                MoveToPosition(item, posPrevious, instant, 1f / sideScaleFactor);
            }
            // Chapitre suivant
            else if (i == currentIndex + 1 && currentIndex + 1 < chapters.Count)
            {
                item.gameObject.SetActive(true);
                MoveToPosition(item, posNext, instant, 1f / sideScaleFactor);
            }
            // Chapitre avant previous
            else if (i == currentIndex - 2 && currentIndex - 2 >= 0 && prePrevious != null)
            {
                item.gameObject.SetActive(true);
                MoveToPosition(item, prePrevious, instant, 1f / (sideScaleFactor * 1.2f));
            }
            // Chapitre après next
            else if (i == currentIndex + 2 && currentIndex + 2 < chapters.Count && nextNext != null)
            {
                item.gameObject.SetActive(true);
                MoveToPosition(item, nextNext, instant, 1f / (sideScaleFactor * 1.2f));
            }
        }
    }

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

    public void NextChapter()
    {
        if (currentIndex < chapters.Count - 1)
            currentIndex++;

        UpdateChapterPositions(false);
        UpdateButtons();
    }

    public void PreviousChapter()
    {
        if (currentIndex > 0)
            currentIndex--;

        UpdateChapterPositions(false);
        UpdateButtons();
    }

    public void Play()
    {
        string scene = chapters[currentIndex].sceneName;
        if (!string.IsNullOrEmpty(scene))
            SceneManager.LoadScene(scene);
    }
}
