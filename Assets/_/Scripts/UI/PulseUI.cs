using UnityEngine;
using DG.Tweening;

public class PulseUI : MonoBehaviour
{
    public enum ResourceType { HP, Water }
    public enum CompareMode { BelowOrEqual, AboveOrEqual }

    [Header("What to watch")]
    [SerializeField] private BoatSide side = BoatSide.Player;
    [SerializeField] private ResourceType resource = ResourceType.HP;

    [Header("When to pulse")]
    [SerializeField] private CompareMode compare = CompareMode.BelowOrEqual;
    [Range(0f, 1f)]
    [SerializeField] private float thresholdPercent = 0.25f;

    [Header("Pulse target")]
    [SerializeField] private RectTransform target;

    [Header("Pulse settings")]
    [SerializeField] private float pulseScale = 1.06f;
    [SerializeField] private float pulseDuration = 0.35f;

    private Tween _pulseTween;

    private void Awake()
    {
        if (!target) target = transform as RectTransform;
    }

    private void OnEnable()
    {
        if (BoatStateManager.Instance != null)
        {
            BoatStateManager.Instance.OnHPChanged += OnHPChanged;
            BoatStateManager.Instance.OnWaterChanged += OnWaterChanged;
        }

        Evaluate();
    }

    private void OnDisable()
    {
        if (BoatStateManager.Instance != null)
        {
            BoatStateManager.Instance.OnHPChanged -= OnHPChanged;
            BoatStateManager.Instance.OnWaterChanged -= OnWaterChanged;
        }

        StopPulse();
    }

    private void OnHPChanged(BoatSide changedSide, int _)
    {
        if (resource != ResourceType.HP) return;
        if (changedSide != side) return;
        Evaluate();
    }

    private void OnWaterChanged(BoatSide changedSide, float _)
    {
        if (resource != ResourceType.Water) return;
        if (changedSide != side) return;
        Evaluate();
    }

    private void Evaluate()
    {
        if (BoatStateManager.Instance == null) return;

        var boat = BoatStateManager.Instance.GetBoat(side);

        float pct = 0f;
        if (resource == ResourceType.HP)
        {
            pct = boat.maxHP <= 0 ? 0f : (float)boat.currentHP / boat.maxHP;
        }
        else
        {
            pct = boat.maxWater <= 0f ? 0f : boat.waterAmount / boat.maxWater;
        }

        bool shouldPulse = compare == CompareMode.BelowOrEqual
            ? pct <= thresholdPercent
            : pct >= thresholdPercent;

        if (shouldPulse) StartPulse();
        else StopPulse();
    }

    private void StartPulse()
    {
        if (target == null) return;
        if (_pulseTween != null && _pulseTween.IsActive()) return;

        target.localScale = Vector3.one;
        _pulseTween = target.DOScale(pulseScale, pulseDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true);
    }

    private void StopPulse()
    {
        if (_pulseTween != null)
        {
            _pulseTween.Kill();
            _pulseTween = null;
        }
        if (target) target.localScale = Vector3.one;
    }
}
