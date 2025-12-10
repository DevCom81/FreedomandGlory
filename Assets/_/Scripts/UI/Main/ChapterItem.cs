using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class ChapterItem : MonoBehaviour
{
    [field : SerializeField] public SceneLoader.Scene scene { get; private set; }
    [field : SerializeField] public string chapterID { get; private set; }

    [Header("Verrouillage")]
    public bool locked = false;
    public GameObject lockedIndicator;

    [HideInInspector] public int index;
    [HideInInspector] public RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        UpdateLockedIndicator();
    }

    void OnEnable()
    {
        UpdateLockedIndicator();
    }

    public void UpdateLockedIndicator()
    {
        if (lockedIndicator != null)
            lockedIndicator.SetActive(locked);
    }
}