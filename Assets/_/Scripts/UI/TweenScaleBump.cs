using UnityEngine;
using DG.Tweening;

public class TweenScaleBump : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float bumpScale = 1.1f;
    [SerializeField] private float upDuration = 0.08f;
    [SerializeField] private float downDuration = 0.12f;
    [SerializeField] private Ease upEase = Ease.OutBack;
    [SerializeField] private Ease downEase = Ease.OutCubic;
    [SerializeField] private bool useUnscaledTime;

    private Vector3 initialScale;
    private Tween currentTween;

    private void Awake()
    {
        if (target == null)
            target = transform;

        initialScale = target.localScale;
    }

    public void Play()
    {
        currentTween?.Kill();

        currentTween = DOTween.Sequence()
            .SetUpdate(useUnscaledTime)
            .Append(target.DOScale(initialScale * bumpScale, upDuration).SetEase(upEase))
            .Append(target.DOScale(initialScale, downDuration).SetEase(downEase));
    }

    private void OnDisable()
    {
        currentTween?.Kill();
        target.localScale = initialScale;
    }
}
