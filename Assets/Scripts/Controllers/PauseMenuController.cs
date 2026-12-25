using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{

    [SerializeField] private float delay = 0.1f;

    [SerializeField] private CameraController cameraController;
    [SerializeField] private GameObject uiRect;

    [Header("Pause Menu Buttons")]
    [SerializeField] private GameObject openedPausedMenuButtonsHolder;
    [SerializeField] private GameObject inputModesButtonsHolder;
    [SerializeField] private GameObject controlsGameObject;
    [SerializeField] private GameObject controlsButtonsHolder;
    [SerializeField] private GameObject completedLevelMenuButtonsHolder;
    [SerializeField] private List<HudButton> pauseMenuButtons;

    [SerializeField] private NextLevelButton nextLevelButton;

    [Header("Controllers")]
    [SerializeField] private KeyButtonSwitchingController keyButtonSwitchingController;
    [SerializeField] private PointersController pointersController;
    [SerializeField] private LevelController levelController;
    public bool IsGamePaused()
    {
        return GameSettings.isGamePaused;
    }

    public void SetLevelCompleted()
    {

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
        keyButtonSwitchingController.SetMenuButtons(Utils.GetHudButtons(openedPausedMenuButtonsHolder));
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
            if (levelController.IsLevelCompleted()) { return; }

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
        if (!GameSettings.isGamePaused)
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
        GameSettings.isGamePaused = false;
        GameSettings.isPrimaryNavigation = true;
        pointersController.SetPointerVisibility(true);
        uiRect.SetActive(false);
        openedPausedMenuButtonsHolder.SetActive(false);
        inputModesButtonsHolder.SetActive(false);
        controlsGameObject.SetActive(false);
        completedLevelMenuButtonsHolder.SetActive(false);
    }
    public void ShowPauseMenu()
    {
        Time.timeScale = 0f;
        GameSettings.isGamePaused = true;
        uiRect.SetActive(true);
        if (levelController.IsLevelCompleted())
        {
            ShowCompletedLevelMenu();
            AudioManager.Instance.PlayLevelCompletedSound();
        }
        else
        {
            ShowMainPauseMenuButtons();
        }
        //openedPausedMenuButtonsHolder.SetActive(true);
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
            case HudButtonType.NextLevel:
                this.StartWithDelay(ChangeToNextLevel, delay);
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
        inputModesButtonsHolder.SetActive(true);
        openedPausedMenuButtonsHolder.SetActive(false);
        controlsGameObject.SetActive(false);
        completedLevelMenuButtonsHolder.SetActive(false);

        keyButtonSwitchingController.SetMenuButtons(Utils.GetHudButtons(inputModesButtonsHolder));
    }

    private void ShowMainPauseMenuButtons()
    {
        openedPausedMenuButtonsHolder.SetActive(true);
        inputModesButtonsHolder.SetActive(false);
        controlsGameObject.SetActive(false);
        completedLevelMenuButtonsHolder.SetActive(false);

        keyButtonSwitchingController.SetMenuButtons(Utils.GetHudButtons(openedPausedMenuButtonsHolder));
    }

    private void ShowControlsMenu()
    {
        controlsGameObject.SetActive(true);
        openedPausedMenuButtonsHolder.SetActive(false);
        inputModesButtonsHolder.SetActive(false);
        completedLevelMenuButtonsHolder.SetActive(false);

        keyButtonSwitchingController.SetMenuButtons(Utils.GetHudButtons(controlsButtonsHolder));
    }

    private void ShowMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }

    private void ShowCompletedLevelMenu()
    {
        completedLevelMenuButtonsHolder.SetActive(true);
        controlsGameObject.SetActive(false);
        openedPausedMenuButtonsHolder.SetActive(false);
        inputModesButtonsHolder.SetActive(false);

        keyButtonSwitchingController.SetMenuButtons(Utils.GetHudButtons(completedLevelMenuButtonsHolder));
    }

    private void ChangeToNextLevel()
    {
        int nextLevel = nextLevelButton.GetNextLevel();
        switch (nextLevelButton.GetNextLevel())
        {
            case 4:
                int mainMenuSceneIndex = 1;
                SceneManager.LoadScene(mainMenuSceneIndex);
                break;
            default:
                string nextLevelNameScene = $"Level_{nextLevel}";
                SceneManager.LoadScene(nextLevelNameScene);
                break;
        }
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
