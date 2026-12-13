using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    private bool isGamePaused = false;
    [SerializeField] private float delay = 0.1f;

    [SerializeField] private CameraController cameraController;
    [SerializeField] private GameObject uiRect;

    [Header("Pause Menu Buttons")]
    [SerializeField] private GameObject openedPausedMenuButtonsHolder;
    [SerializeField] private GameObject inputModesButtonsHolder;
    [SerializeField] private GameObject controlsButtonsHolder;
    [SerializeField] private List<HudButton> pauseMenuButtons;

    public bool IsGamePaused()
    {
        return isGamePaused;
    }
    private void Update()
    {
        HandleInputs();
    }

    private void Start()
    {
        foreach (HudButton button in pauseMenuButtons)
        {
            button.OnButtonPressed += OnButtonPressed;
        }
    }
    private void OnDestroy()
    {
        foreach (HudButton button in pauseMenuButtons)
        {
            button.OnButtonPressed -= OnButtonPressed;
        }
    }
    private void HandleInputs()
    {
 
        if (InputHandlerService.Current.GetOpenPauseMenuAction())
        {
            if (!cameraController.IsCanvasCameraMode())
            {
                StartCoroutine(OnCameraSwitchedToCanvasMode(0.5f));
            }
            else
            {
                cameraController.SwitchToCanvasCamera();
                CheckIsGamePaused();
            }
        }
    }

    private IEnumerator OnCameraSwitchedToCanvasMode(float delay)
    {
        cameraController.SwitchToCanvasCamera();
        yield return new WaitForSecondsRealtime(delay);
        CheckIsGamePaused();
    }

    private void CheckIsGamePaused()
    {
        if (!isGamePaused)
        {
            ShowPauseMenu();
        }
        else
        {
            ResumeGame();
        }
    }

    private void HidePauseMenu()
    {
        isGamePaused = false;
        uiRect.SetActive(false);
        openedPausedMenuButtonsHolder.SetActive(false);
        inputModesButtonsHolder.SetActive(false);
    }
    private void ShowPauseMenu()
    {
        Time.timeScale = 0f;
        isGamePaused = true;
        uiRect.SetActive(true);
        openedPausedMenuButtonsHolder.SetActive(true);
    }

    private void OnButtonPressed(HudButtonType buttonType)
    {
        switch (buttonType)
        {
            case HudButtonType.Resume:
                this.StartWithDelay(ResumeGame, delay);
                break;
            case HudButtonType.ChangeInputMode:
                this.StartWithDelay(ShowInputModesButtons, delay);
                break;
            case HudButtonType.Back:
                this.StartWithDelay(ShowMainPauseMenuButtons, delay);
                //ShowMainPauseMenuButtons();
                break;
            case HudButtonType.Exit:
                Time.timeScale = 1.0f;
                this.StartWithDelay(ShowMainMenu, delay);
                //ShowMainMenu();
                break;
            case HudButtonType.Controls:
                this.StartWithDelay(ShowControlsMenu, delay);
                break;
        }
    }

    private void ResumeGame()
    {
        StartCoroutine(OnResumedGame(0.1f));
    }
    private IEnumerator OnResumedGame(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        HidePauseMenu();
        Time.timeScale = 1.0f;
    }



    private void ShowInputModesButtons()
    {
        openedPausedMenuButtonsHolder.SetActive(false);
        inputModesButtonsHolder.SetActive(true);
        controlsButtonsHolder.SetActive(false);
    }

    private void ShowMainPauseMenuButtons()
    {
        openedPausedMenuButtonsHolder.SetActive(true);
        inputModesButtonsHolder.SetActive(false);
        controlsButtonsHolder.SetActive(false);
    }

    private void ShowControlsMenu()
    {
        controlsButtonsHolder.SetActive(true);
        openedPausedMenuButtonsHolder.SetActive(false);
        inputModesButtonsHolder.SetActive(false);
    }

    private void ShowMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }

    //private void StartWithDelay(Action action)
    //{
    //    StartCoroutine(FunctionDelay(action));
    //}

    //private IEnumerator FunctionDelay(Action action)
    //{
    //    yield return new WaitForSecondsRealtime(delay);
    //    action?.Invoke();
    //}
}
