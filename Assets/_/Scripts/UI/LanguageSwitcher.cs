using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using TMPro;

public class LanguageSwitcher : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI languageText;

    [Header("Buttons (Optional)")]
    public bool updateOnStart = true;

    private List<Locale> availableLocales;
    private int currentIndex = 0;

    private async void Start()
    {
        await LocalizationSettings.InitializationOperation.Task;

        availableLocales = LocalizationSettings.AvailableLocales.Locales;

        currentIndex = availableLocales.IndexOf(LocalizationSettings.SelectedLocale);

        if (updateOnStart)
            UpdateLanguageDisplay();
    }

    public void NextLanguage()
    {
        if (availableLocales == null || availableLocales.Count == 0)
            return;

        currentIndex = (currentIndex + 1) % availableLocales.Count;
        SetLanguage(currentIndex);
    }

    public void PreviousLanguage()
    {
        if (availableLocales == null || availableLocales.Count == 0)
            return;

        currentIndex = (currentIndex - 1 + availableLocales.Count) % availableLocales.Count;
        SetLanguage(currentIndex);
    }

    private void SetLanguage(int index)
    {
        LocalizationSettings.SelectedLocale = availableLocales[index];
        UpdateLanguageDisplay();
    }

    private void UpdateLanguageDisplay()
    {
        if (languageText != null && availableLocales.Count > 0)
        {
            languageText.text = LocalizationSettings.SelectedLocale.LocaleName;
        }
    }
}
