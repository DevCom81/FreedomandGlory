using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class ChapterItem : MonoBehaviour
{
    public string sceneName;
    [HideInInspector] public int index;
    [HideInInspector] public RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
}
