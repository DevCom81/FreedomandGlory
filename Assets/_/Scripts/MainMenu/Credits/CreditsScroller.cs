using UnityEngine;

public class CreditsScroller : MonoBehaviour
{
    public float scrollSpeed = 20f;

    [Header("Canvases")]
    [SerializeField] private GameObject creditsCanvas;
    [SerializeField] private GameObject nextCanvas;

    [Header("UI References")]
    [SerializeField] private RectTransform viewport;

    private RectTransform rect;
    private Vector2 initialAnchoredPosition;
    private bool finished;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        initialAnchoredPosition = rect.anchoredPosition;
    }

    private void OnEnable()
    {
        rect.anchoredPosition = initialAnchoredPosition;
        finished = false;
    }

    private void Update()
    {
        if (finished || !creditsCanvas.activeInHierarchy)
            return;

        rect.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;

        CheckEndScroll();
    }

    private void CheckEndScroll()
    {
        if (rect.anchoredPosition.y >= Screen.height + rect.rect.height)
        {
            FinishCredits();
        }

    }

    private void FinishCredits()
    {
        finished = true;

        creditsCanvas.SetActive(false);

        if (nextCanvas != null)
            nextCanvas.SetActive(true);
    }
}
