using TMPro;
using UnityEngine;
using DG.Tweening;
using System;

public class FloatingCombatText : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    [Header("Anim")]
    [SerializeField] private float riseDistance = 0.6f;
    [SerializeField] private float duration = 0.8f;

    public void Play(string text)
    {
        if (!label) label = GetComponentInChildren<TMP_Text>();

        label.text = text;

        Vector3 start = transform.position;
        Vector3 end = start
            + Vector3.up * riseDistance
            + new Vector3(UnityEngine.Random.Range(-0.15f, 0.15f), 0f, UnityEngine.Random.Range(-0.15f, 0.15f));

        // Reset alpha
        Color c = label.color;
        c.a = 1f;
        label.color = c;

        Sequence seq = DOTween.Sequence();
        seq.Join(transform.DOMove(end, duration).SetEase(Ease.OutQuad));

        seq.Join(DOTween.To(
            () => label.color,
            x => label.color = x,
            new Color(label.color.r, label.color.g, label.color.b, 0f),
            duration
        ).SetEase(Ease.InQuad));

        seq.OnComplete(() => Destroy(gameObject));
    }
}
