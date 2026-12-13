using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private float delay = 0.2f;

    [Header("Menu Buttons")]
    [SerializeField] private GameObject mainMenuButtonsHolder;
    [SerializeField] private GameObject inputModesButtonsHolder;
    [SerializeField] private GameObject levelSelectionButtonsHolder;
    [SerializeField] private GameObject controlsGameObject;
    [SerializeField] private List<HudButton> menuButtons;
    // Start is called before the first frame update
    void Start()
    {
        foreach (HudButton button in menuButtons)
        {
            button.OnButtonPressed += OnButtonPressed;
        }
    }

    private void OnDestroy()
    {
        foreach (HudButton button in menuButtons)
        {
            button.OnButtonPressed -= OnButtonPressed;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnButtonPressed(HudButtonType buttonType)
    {
        switch (buttonType)
        {
            case HudButtonType.Exit:
                ExitGame();
                break;
            case HudButtonType.ChangeInputMode:
                this.StartWithDelay(ShowChangeInputModeMenu, delay);
                break;
            case HudButtonType.LevelSelection:
                this.StartWithDelay(ShowLevelSelectionMenu, delay);
                break;
            case HudButtonType.Back:
                this.StartWithDelay(ShowMainMenu, delay);
                break;
            case HudButtonType.Controls:
                this.StartWithDelay(ShowControlsMenu, delay);
                break;
        }
    }

    private void ExitGame()
    {
        Application.Quit();
    }

    private void ShowChangeInputModeMenu()
    {
        inputModesButtonsHolder.SetActive(true);
        levelSelectionButtonsHolder.SetActive(false);
        mainMenuButtonsHolder.SetActive(false);
        controlsGameObject.SetActive(false);
    }

    private void ShowLevelSelectionMenu()
    {
        levelSelectionButtonsHolder.SetActive(true);
        inputModesButtonsHolder.SetActive(false);
        mainMenuButtonsHolder.SetActive(false);
        controlsGameObject.SetActive(false);
    }

    private void ShowMainMenu()
    {
        mainMenuButtonsHolder.SetActive(true);
        levelSelectionButtonsHolder.SetActive(false);
        inputModesButtonsHolder.SetActive(false);
        controlsGameObject.SetActive(false);
    }

    private void ShowControlsMenu()
    {
        controlsGameObject.SetActive(true);
        mainMenuButtonsHolder.SetActive(false);
        levelSelectionButtonsHolder.SetActive(false);
        inputModesButtonsHolder.SetActive(false);
    }

}
