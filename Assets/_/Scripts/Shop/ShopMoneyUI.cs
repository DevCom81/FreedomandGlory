using TMPro;
using UnityEngine;
using DG.Tweening;

public class ShopMoneyUI : MonoBehaviour
{
    [SerializeField] TMP_Text moneyText;
    [SerializeField] TMP_Text removeMoneyText;
    [SerializeField] float moveOffset = 30f;
    [SerializeField] float duration = 1.2f;
    [SerializeField] private TweenScaleBump moneyBump;

    RectTransform rect;
    Vector2 startPos;
    Tween activeTween;

    private void Awake()
    {
        if (removeMoneyText != null)
            removeMoneyText.gameObject.SetActive(false);
    }

    void OnEnable()
    {
        if (removeMoneyText != null)
        {
            rect = removeMoneyText.rectTransform;
            startPos = rect.anchoredPosition;
        }

        Money.OnMoneyChanged += UpdateText;
        Money.OnTransactionFailed += TransactionFailed;
        UpdateText(Money.GetMoney());
    }

    void OnDisable()
    {
        Money.OnMoneyChanged -= UpdateText;
        Money.OnTransactionFailed -= TransactionFailed;
    }

    private void UpdateText(int amount)
    {
        if (moneyText != null)
            moneyText.text = amount.ToString("N0");
    }

    private void UpdateText(int amount, int difference)
    {
        if (moneyText != null)
            moneyText.text = amount.ToString("N0");

        moneyBump?.Play();

        if (removeMoneyText == null || rect == null)
            return;

        if (activeTween != null && activeTween.IsActive())
            activeTween.Kill();

        removeMoneyText.gameObject.SetActive(true);

        rect.anchoredPosition = startPos;

        Color baseColor = difference > 0 ? Color.green : Color.red;
        baseColor.a = 1f;
        removeMoneyText.color = baseColor;

        removeMoneyText.text = (difference > 0 ? "+" : "") + difference.ToString("N0");

        Vector2 targetPos = startPos + Vector2.up * moveOffset;

        activeTween = DOTween.Sequence()
            .Append(DOTween.To(
                () => rect.anchoredPosition,
                v => rect.anchoredPosition = v,
                targetPos,
                duration))
            .Join(DOTween.To(
                () => removeMoneyText.color,
                c => removeMoneyText.color = c,
                new Color(baseColor.r, baseColor.g, baseColor.b, 0f),
                duration))
            .SetEase(Ease.OutCubic)
            .OnComplete(() =>
            {
                if (removeMoneyText != null)
                    removeMoneyText.gameObject.SetActive(false);
            });
    }

    void TransactionFailed()
    {
        if (moneyText == null)
            return;

        moneyText.color = Color.red;
        moneyText.rectTransform.localScale = Vector3.one;

        moneyText.rectTransform.DOScale(1.4f, 0.15f)
            .SetEase(Ease.OutBack)
            .OnComplete(() => moneyText.rectTransform.DOScale(1f, 0.1f));
    }
}
