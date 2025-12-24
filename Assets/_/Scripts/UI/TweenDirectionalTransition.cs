using UnityEngine;
using DG.Tweening;
using System;

public class DirectionalTransition : MonoBehaviour
{
    public enum Direction
    {
        Left,
        Right,
        Up,
        Down,
        UpLeft,
        UpRight,
        DownLeft,
        DownRight,
        Custom
    }

    [SerializeField] private Transform target;
    [SerializeField] private Direction enterDirection;
    [SerializeField] private Direction exitDirection;
    [SerializeField] private Vector3 customEnterOffset;
    [SerializeField] private Vector3 customExitOffset;
    [SerializeField] private float distance = 800f;
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private Ease ease = Ease.OutCubic;
    [SerializeField] private float durationExit = 0.5f;
    [SerializeField] private Ease exitEase = Ease.InCubic;
    [SerializeField] private bool playOnEnable = true;
    [SerializeField] private bool useUnscaledTime = false;

    private Vector3 initialLocalPosition;
    private Tween currentTween;

    public event Action OnExitComplete;

    private void Awake()
    {
        if (target == null)
            target = transform;

        initialLocalPosition = target.localPosition;
    }

    private void OnEnable()
    {
        if (playOnEnable)
            PlayEnter();
    }

    public void PlayEnter()
    {
        currentTween?.Kill();

        target.localPosition = initialLocalPosition + GetOffset(enterDirection, true);

        currentTween = target
            .DOLocalMove(initialLocalPosition, duration)
            .SetEase(ease)
            .SetUpdate(useUnscaledTime);
    }

    public void PlayExit()
    {
        currentTween?.Kill();

        Vector3 exitPos = initialLocalPosition + GetOffset(exitDirection, false);

        currentTween = target
            .DOLocalMove(exitPos, durationExit)
            .SetEase(exitEase)
            .SetUpdate(useUnscaledTime)
            .OnComplete(() => OnExitComplete?.Invoke());
    }

    private Vector3 GetOffset(Direction dir, bool enter)
    {
        if (dir == Direction.Custom)
            return enter ? customEnterOffset : customExitOffset;

        Vector3 baseDir = dir switch
        {
            Direction.Left => Vector3.left,
            Direction.Right => Vector3.right,
            Direction.Up => Vector3.up,
            Direction.Down => Vector3.down,
            Direction.UpLeft => (Vector3.up + Vector3.left).normalized,
            Direction.UpRight => (Vector3.up + Vector3.right).normalized,
            Direction.DownLeft => (Vector3.down + Vector3.left).normalized,
            Direction.DownRight => (Vector3.down + Vector3.right).normalized,
            _ => Vector3.zero
        };

        return baseDir * distance;
    }
}
