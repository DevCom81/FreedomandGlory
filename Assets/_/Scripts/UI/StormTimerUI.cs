using TMPro;
using UnityEngine;

public class StormTimerUI_Simple : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timeText;
    private BattleStormTimerManager timerManager;

    private void Start()
    {
        timerManager = FindAnyObjectByType<BattleStormTimerManager>();

        if (timerManager == null)
        {
            Debug.LogError("[StormTimerUI_Simple] Impossible de trouver BattleStormTimerManager !");
            enabled = false;
            return;
        }

        BattleStormTimerManager.OnTimeRemainingChanged += OnTimeChanged;

        UpdateTime(timerManager.TimeRemaining);
    }

    private void OnDestroy()
    {
        BattleStormTimerManager.OnTimeRemainingChanged -= OnTimeChanged;
    }

    private void OnTimeChanged(float timeRemaining)
    {
        UpdateTime(timeRemaining);
    }

    private void UpdateTime(float timeRemaining)
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);

        timeText.text = $"{minutes:00}:{seconds:00}";
    }
}
