using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [Header("PauseMenu")]
    [SerializeField] private KeyCode pauseKey;
    [SerializeField] private PauseMenuUI pauseMenu;
    private bool pause = false;

    [Header("PauseMenuConfirmation")]
    [SerializeField] private ConfirmationUI mainMenuConfirmation;
    [SerializeField] private ConfirmationUI quitConfirmation;

    private void Start()
    {
        pauseMenu.Hide();
        mainMenuConfirmation.Hide();
        quitConfirmation.Hide();
        pauseMenu.OnResumeClicked += Resume;

        pauseMenu.OnMainMenuClicked += () => mainMenuConfirmation.Show();
        pauseMenu.OnQuitClicked += () => quitConfirmation.Show();

        mainMenuConfirmation.OnYesClicked += MainMenu;
        mainMenuConfirmation.OnNoClicked += () => mainMenuConfirmation.Hide();

        quitConfirmation.OnYesClicked += Quit;
        quitConfirmation.OnNoClicked += () => quitConfirmation.Hide();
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
    }

    private void Resume()
    {
        pause = false;
        Time.timeScale = 1.0f;
        pauseMenu.Hide();
        mainMenuConfirmation.Hide();
        quitConfirmation.Hide();
    }

    private void MainMenu()
    {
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
}
