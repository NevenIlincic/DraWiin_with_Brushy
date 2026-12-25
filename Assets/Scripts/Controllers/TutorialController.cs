using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialController : MonoBehaviour
{
    private int currentTutorialStep = 0;

    [Header("Tutorial Step Game Objects")]
    [SerializeField] private GameObject[] tutorialStepGameObjects;

    private void Awake()
    {
        Signals.OnSwitchedToMouseKeyboardMode += RefreshCurrentTutorialStep;
        Signals.OnSwitchedToWiiRemoteMode += RefreshCurrentTutorialStep;
    }
    private void OnDestroy()
    {
        Signals.OnSwitchedToMouseKeyboardMode -= RefreshCurrentTutorialStep;
        Signals.OnSwitchedToWiiRemoteMode -= RefreshCurrentTutorialStep;
    }

    private void Start()
    {
        ShowTips();
    }

    private void Update()
    {
        if (GameSettings.isGamePaused) { return; }

        if (InputHandlerService.Current.GetPreviousTutorialStepButton())
        {
            HandlePreviousTutorialStep();
        }
        if (InputHandlerService.Current.GetNextTutorialStepButton())
        {
            HandleNextTutorialStep();
        }
    }

    private void HandlePreviousTutorialStep()
    {
        currentTutorialStep -= 1;
        if (currentTutorialStep <= 0)
        {
            currentTutorialStep = 0;
        }
        else
        {
            AudioManager.Instance.PlayTutorialStepSound();
        }
        tutorialStepGameObjects[currentTutorialStep + 1].gameObject.SetActive(false);
        tutorialStepGameObjects[currentTutorialStep].gameObject.SetActive(true);

        ShowTips();

    }

    private void HandleNextTutorialStep()
    {
        currentTutorialStep += 1;
        if (currentTutorialStep >= tutorialStepGameObjects.Length)
        {
            currentTutorialStep = tutorialStepGameObjects.Length - 1;
        }
        else
        {
            AudioManager.Instance.PlayTutorialStepSound();
        }
        tutorialStepGameObjects[currentTutorialStep - 1].gameObject.SetActive(false);
        tutorialStepGameObjects[currentTutorialStep].gameObject.SetActive(true);

        ShowTips();
    }


    private void ShowTips()
    {
        GameObject parentTutorialStep = tutorialStepGameObjects[currentTutorialStep].gameObject;

        GameObject mouseAndKeyboardStepGameObject = parentTutorialStep.transform.GetChild(0).gameObject;
        GameObject wiiRemoteStepGameObject = parentTutorialStep.transform.GetChild(1).gameObject;

        if (GameSettings.selectedInputMode == InputMode.MouseKeyboard)
        {
            mouseAndKeyboardStepGameObject.SetActive(true);
            wiiRemoteStepGameObject.SetActive(false);
        }
        else
        {
            wiiRemoteStepGameObject.SetActive(true);
            mouseAndKeyboardStepGameObject.SetActive(false);
        }
    }

    private void RefreshCurrentTutorialStep()
    {
        ShowTips();
    }
}