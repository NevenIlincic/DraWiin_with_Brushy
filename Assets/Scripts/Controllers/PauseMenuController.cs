using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenuController : MonoBehaviour
{
    private bool isGamePaused = false;

    [SerializeField] private CameraController cameraController;
    [SerializeField] private GameObject uiRect;

    [Header("Pause Menu Buttons")]
    [SerializeField] private GameObject openedPausedMenuButtonsHolder;
    [SerializeField] private GameObject inputModesButtonsHolder;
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
                ResumeGame();
                break;
            case HudButtonType.ChangeInputMode:
                ShowInputModesButtons();
                break;
            case HudButtonType.Back:
                ShowMainPauseMenuButtons();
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
    }

    private void ShowMainPauseMenuButtons()
    {
        openedPausedMenuButtonsHolder.SetActive(true);
        inputModesButtonsHolder.SetActive(false);
    }
}
