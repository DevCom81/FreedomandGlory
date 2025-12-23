using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float scaleFactor = 1.1f;

    [Header("Hover Sound (optionnel)")]
    [SerializeField] private AudioClip hoverClip;
    [SerializeField] [Range(0f, 1f)] private float hoverVolume = 0.5f;

    private bool hovered = false;
    private Tween currentTween;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button && !button.interactable)
            return;

        if (!hovered)
        {
            currentTween.Kill();
            hovered = true;
            currentTween = transform.DOScale(scaleFactor, 0.2f).SetEase(Ease.OutBack).SetUpdate(true);

            if (hoverClip != null)
            {
                PlayClip(hoverClip, hoverVolume);
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (hovered)
        {
            currentTween.Kill();
            hovered = false;
            currentTween = transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack).SetUpdate(true);
        }
    }
    
    private void PlayClip(AudioClip clip, float volume)
    {
        if (clip == null) return;
        SFXManager.Instance.PlaySFX(clip, null, Mathf.Clamp01(volume));
    }
}
