using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// OfficerPanel - UI component to display a single officer's data.
/// Compatible with OfficerData (officerName, portrait, strength, agility, accuracy, intelligence, mood).
/// - statBars (optional): array of StatBar prefabs (SetValue expects 0..1)
/// - statIconObjects (optional): generic GameObjects containing TextMeshProUGUI children: first = label, second = value
/// </summary>
public class OfficerPanel : MonoBehaviour
{
    [Header("Identity")]
    public Image portrait;
    public TextMeshProUGUI officerNameText;

    [Header("Stat display (optional)")]
    public StatBar[] statBars;               // order: strength, agility, accuracy, intelligence (can be fewer)
    public GameObject[] statIconObjects;     // optional generic objects containing TMP texts (label/value)

    [Header("Stat normalization")]
    [Tooltip("Used to convert raw stat values into 0..1 for StatBar.SetValue. If a stat is on a 0-100 scale, set 100.")]
    public float statMax = 10f;

    /// <summary>
    /// Setup the panel with the given OfficerData
    /// </summary>
    public void Setup(OfficerData officer)
    {
        if (officer == null) return;

        // Identity
        if (officerNameText != null) officerNameText.text = officer.officerName ?? "—";
        if (portrait != null) portrait.sprite = officer.portrait;

        // Prepare stat values in a fixed order to remain consistent
        float[] values = new float[4];
        values[0] = officer.strength;
        values[1] = officer.agility;
        values[2] = officer.accuracy;
        values[3] = officer.intelligence;

        string[] labels = new string[4] { "For", "Agi", "Acc", "Int" };

        // Fill StatBars (if any)
        if (statBars != null)
        {
            int len = Mathf.Min(statBars.Length, values.Length);
            for (int i = 0; i < len; i++)
            {
                if (statBars[i] == null) continue;
                float normalized = (statMax > 0f) ? Mathf.Clamp01(values[i] / statMax) : 0f;
                statBars[i].SetValue(normalized);
            }
        }

        // Fill generic statIconObjects (if any) - expects two TMP children: label and value
        if (statIconObjects != null)
        {
            int len = Mathf.Min(statIconObjects.Length, values.Length);
            for (int i = 0; i < len; i++)
            {
                var go = statIconObjects[i];
                if (go == null) continue;
                var tmps = go.GetComponentsInChildren<TextMeshProUGUI>();
                if (tmps.Length >= 1) tmps[0].text = labels[i];
                if (tmps.Length >= 2) tmps[1].text = values[i].ToString("0");
            }
        }

        // Optionally, you can add handling for mood if this panel contains a mood bar or similar.
        // Example: if you have an Image moodFill, you could set moodFill.fillAmount = Mathf.Clamp01(officer.mood / 10f);
    }
}
