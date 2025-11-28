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

    [Header("Options")]
    [SerializeField] private PauseMenuOptionsUI optionsMenu;

    private void Start()
    {
        pauseMenu.Hide();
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

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 48;
        style.normal.textColor = Color.red;

        GUI.Label(new Rect(20, 20, 500, 100), "TimeScale: " + Time.timeScale.ToString("0.00"), style);
    }
}
