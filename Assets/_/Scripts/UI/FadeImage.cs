using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class FadeImage : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private float duration = 0.5f;

    private Tween currentTween;

    private void Awake()
    {
        if (image == null)
            image = GetComponent<Image>();
    }

    public void FadeIn()
    {
        currentTween?.Kill();
        image.enabled = true;

        currentTween = DOTween.To(
            () => image.color.a,
            x => image.color = new Color(image.color.r, image.color.g, image.color.b, x),
            1f,
            duration
        ).SetEase(Ease.Linear)
         .SetUpdate(true);
    }

    public void FadeOut()
    {
        currentTween?.Kill();

        currentTween = DOTween.To(
            () => image.color.a,
            x => image.color = new Color(image.color.r, image.color.g, image.color.b, x),
            0f,
            duration
        ).SetEase(Ease.Linear)
         .SetUpdate(true)
         .OnComplete(() => image.enabled = false);
    }

    public void SetAlpha(float alpha)
    {
        currentTween?.Kill();
        image.color = new Color(image.color.r, image.color.g, image.color.b, alpha);
        image.enabled = alpha > 0f;
    }
}
