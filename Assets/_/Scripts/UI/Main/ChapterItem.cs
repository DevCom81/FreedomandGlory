using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class ChapterItem : MonoBehaviour
{
    public string sceneName;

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