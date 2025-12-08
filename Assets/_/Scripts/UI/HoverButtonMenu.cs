using UnityEngine;
using UnityEngine.EventSystems;

public class HoverButtonMenu : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("Éléments à activer lors du hover")]
    [SerializeField] private GameObject background;
    [SerializeField] private GameObject starBackground;

    [Header("Audio")]
    [SerializeField] private AudioClip hoverClip;
    [SerializeField] private AudioClip clickClip;
    [SerializeField][Range(0f, 1f)] private float hoverVolume = 0.5f;
    [SerializeField][Range(0f, 1f)] private float clickVolume = 0.5f;

    private void Start()
    {
        if (background != null) background.SetActive(false);
        if (starBackground != null) starBackground.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (background != null) background.SetActive(true);
        if (starBackground != null) starBackground.SetActive(true);
        PlayClip(hoverClip, hoverVolume);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (background != null) background.SetActive(false);
        if (starBackground != null) starBackground.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        PlayClip(clickClip, clickVolume);
    }

    private void PlayClip(AudioClip clip, float volume)
    {
        if (clip == null) return;
        SFXManager.Instance.PlaySFX(clip, null, Mathf.Clamp01(volume));
    }
}
