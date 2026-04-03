using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

public class PauseMenu : MonoBehaviour
{
    [Header("PauseMenu")]
    [SerializeField] private KeyCode pauseKey;
    [SerializeField] private PauseMenuUI pauseMenu;
    private bool pause = false;

    [Header("PauseMenuConfirmation")]
    [SerializeField] private ConfirmationUI mainMenuConfirmation;
    [SerializeField] private ConfirmationUI quitConfirmation;

    [Header("Options")]
    [SerializeField] private PauseMenuOptionsUI optionsMenu;

    [SerializeField] private AudioMixerSnapshot paused;
    [SerializeField] private AudioMixerSnapshot unpaused;

    public bool IsPaused => pause;

    private void Start()
    {
        pauseMenu.Hide(true);
        mainMenuConfirmation.Hide();
        quitConfirmation.Hide();
        optionsMenu.Hide();
        pauseMenu.OnResumeClicked += Resume;

        pauseMenu.OnOptionsClicked += () => optionsMenu.Show();
        pauseMenu.OnMainMenuClicked += () => mainMenuConfirmation.Show();
        pauseMenu.OnQuitClicked += () => quitConfirmation.Show();

        optionsMenu.OnBackClicked += () => optionsMenu.Hide();

        mainMenuConfirmation.OnYesClicked += MainMenu;
        mainMenuConfirmation.OnNoClicked += () => mainMenuConfirmation.Hide();

        quitConfirmation.OnYesClicked += Quit;
        quitConfirmation.OnNoClicked += () => quitConfirmation.Hide();

        pauseMenu.OnSaveClicked += Save;
        pauseMenu.OnLoadClicked += Load;
    }
        
    private void Update()
    {
        if (Input.GetKeyDown(pauseKey))
        {
            if (pause)
                Resume();
            else
                Pause();
        }
    }

    private void Pause()
    {
        pause = true;
        Time.timeScale = 0.0f;
        pauseMenu.Show();

        Lowpass();
    }

    private void Resume()
    {
        pause = false;
        Time.timeScale = 1.0f;

        pauseMenu.Hide();
        mainMenuConfirmation.Hide();
        quitConfirmation.Hide();
        optionsMenu.Hide();

        Lowpass();
    }

    private void MainMenu()
    {
        Time.timeScale = 1f;
        SceneLoader.Load(SceneLoader.Scene.MainMenu);
    }

    private void Quit()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    private void Lowpass()
    {
        if (pause)
        {
            paused.TransitionTo(.001f);
        }
        else
        {
            unpaused.TransitionTo(.001f);
        }
    }

    private void Save()
    {
        Managers.SaveManager.Instance.SaveGame();
    }

    private void Load()
    {
        Managers.SaveManager.Instance.LoadGame();
    }
}
