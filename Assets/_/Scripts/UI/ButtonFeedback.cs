using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class ButtonFeedback : MonoBehaviour, IPointerClickHandler
{
    [Header("Audio")]
    [SerializeField] private AudioClip clickClip;
    [SerializeField][Range(0f, 1f)] private float clickVolume = 0.5f;

    [Header("Click Visual")]
    [SerializeField] private RectTransform pulseTarget;
    [SerializeField] private float pulseScale = 1.06f;
    [SerializeField] private float pulseDuration = 0.12f;

    [Tooltip("Optional: an Image used as a glow/shine overlay ")]
    [SerializeField] private Image glowImage;
    [SerializeField] private float glowMaxAlpha = 0.6f;
    [SerializeField] private float glowDuration = 0.25f;

    private Tween _pulseTween;
    private Tween _glowTween;

    private void Awake()
    {
        if (!pulseTarget) pulseTarget = transform as RectTransform;

        if (glowImage != null)
        {
            var c = glowImage.color;
            c.a = 0f;
            glowImage.color = c;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        PlayClip(clickClip, clickVolume);
        PlayVisual();
    }

    private void PlayVisual()
    {
        if (pulseTarget != null)
        {
            _pulseTween?.Kill();
            pulseTarget.localScale = Vector3.one;

            _pulseTween = pulseTarget
                .DOScale(pulseScale, pulseDuration)
                .SetEase(Ease.OutQuad)
                .SetLoops(2, LoopType.Yoyo)
                .SetUpdate(true);
        }

        if (glowImage != null)
        {
            _glowTween?.Kill();

            var c = glowImage.color;
            c.a = 0f;
            glowImage.color = c;

            _glowTween = DOTween.Sequence()
                .Append(DOTween.To(
                    () => glowImage.color,
                    c => glowImage.color = c,
                    new Color(glowImage.color.r, glowImage.color.g, glowImage.color.b, glowMaxAlpha),
                    glowDuration * 0.4f
                ).SetEase(Ease.OutQuad))
                .Append(DOTween.To(
                    () => glowImage.color,
                    c => glowImage.color = c,
                    new Color(glowImage.color.r, glowImage.color.g, glowImage.color.b, 0f),
                    glowDuration * 0.6f
                ).SetEase(Ease.InQuad))
                .SetUpdate(true);

        }
    }

    private void PlayClip(AudioClip clip, float volume)
    {
        if (clip == null) return;
        SFXManager.Instance.PlaySFX(clip, null, Mathf.Clamp01(volume));
    }
}
