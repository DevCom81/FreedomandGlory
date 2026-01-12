using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class SceneTransitionFX : MonoBehaviour
{
    public static SceneTransitionFX Instance { get; private set; }

    [Header("UI Refs")]
    [SerializeField] private UnityEngine.UI.Image fadeOverlay;
    [SerializeField] private RectTransform backgroundRect;

    [Header("Timings")]
    [SerializeField] private float zoomTime = 0.25f;
    [SerializeField] private float fadeOutTime = 0.25f;
    [SerializeField] private float holdBlackTime = 0.05f;
    [SerializeField] private float fadeInTime = 0.25f;

    [Header("Zoom")]
    [SerializeField] private float zoomScale = 1.15f;

    private bool zoomEnabledThisTransition = true;
    private bool isTransitioning;
    private Vector3 bgStartScale;
    private Vector2 bgStartPos;

    private Coroutine shakeRoutine;
    private Vector2 bgBaselinePos;

    public bool IsTransitioning => isTransitioning;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (fadeOverlay != null)
        {
            var c = fadeOverlay.color; c.a = 0f;
            fadeOverlay.color = c;
            fadeOverlay.raycastTarget = true;
        }

        if (backgroundRect != null)
        {
            bgStartScale = backgroundRect.localScale;
            bgStartPos = backgroundRect.anchoredPosition;
            bgBaselinePos = bgStartPos;
        }
    }

    public void PlayToBlackThen(Vector2 screenClickPos, Action onBlack, Action onDone = null, bool doZoom = true)
    {
        if (isTransitioning) return;

        zoomEnabledThisTransition = doZoom;
        StartCoroutine(CoTransition(screenClickPos, onBlack, onDone));
    }

    private IEnumerator CoTransition(Vector2 screenClickPos, Action onBlack, Action onDone)
    {
        isTransitioning = true;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            backgroundRect, screenClickPos, null, out Vector2 localPoint);

        Vector2 targetPos = zoomEnabledThisTransition
            ? bgStartPos - localPoint * (zoomScale - 1f)
            : bgStartPos;

        Vector3 targetScale = zoomEnabledThisTransition
            ? bgStartScale * zoomScale
            : bgStartScale;

        yield return CoLerpUI(bgStartPos, targetPos, bgStartScale, targetScale, 0f, 1f, Mathf.Max(zoomTime, fadeOutTime));

        onBlack?.Invoke();
        if (holdBlackTime > 0f) yield return new WaitForSeconds(holdBlackTime);

        yield return CoLerpUI(targetPos, bgStartPos, targetScale, bgStartScale, 1f, 0f, Mathf.Max(zoomTime, fadeInTime));

        isTransitioning = false;
        onDone?.Invoke();
    }

    private IEnumerator CoLerpUI(Vector2 posFrom, Vector2 posTo, Vector3 scaleFrom, Vector3 scaleTo, float aFrom, float aTo, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = duration <= 0f ? 1f : Mathf.Clamp01(t / duration);

            if (backgroundRect != null)
            {
                backgroundRect.anchoredPosition = Vector2.Lerp(posFrom, posTo, k);
                backgroundRect.localScale = Vector3.Lerp(scaleFrom, scaleTo, k);
            }

            if (fadeOverlay != null)
            {
                var c = fadeOverlay.color;
                c.a = Mathf.Lerp(aFrom, aTo, k);
                fadeOverlay.color = c;
            }

            yield return null;
        }

        if (backgroundRect != null)
        {
            backgroundRect.anchoredPosition = posTo;
            backgroundRect.localScale = scaleTo;
        }
        if (fadeOverlay != null)
        {
            var c = fadeOverlay.color; c.a = aTo;
            fadeOverlay.color = c;
        }
    }

    public void Shake(float duration, float strength)
    {
        if (!isActiveAndEnabled || backgroundRect == null) return;

        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            shakeRoutine = null;
        }

        bgBaselinePos = backgroundRect.anchoredPosition;

        shakeRoutine = StartCoroutine(CoShake(duration, strength));
    }

    private IEnumerator CoShake(float duration, float strength)
    {
        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;

            float x = UnityEngine.Random.Range(-1f, 1f) * strength;
            float y = UnityEngine.Random.Range(-1f, 1f) * strength;

            backgroundRect.anchoredPosition = bgBaselinePos + new Vector2(x, y);
            yield return null;
        }

        backgroundRect.anchoredPosition = bgBaselinePos;
        bgBaselinePos = backgroundRect.anchoredPosition;
        shakeRoutine = null;
    }
}