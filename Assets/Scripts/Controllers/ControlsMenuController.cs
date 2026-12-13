using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlsMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mouseKeyboardControlsHolder;
    [SerializeField] private GameObject wiiRemoteControlsHolder;

    private void Awake()
    {
        DisplayInputControls();
    }

    private void OnEnable()
    {
        DisplayInputControls();
    }

    private void DisplayInputControls()
    {
        if (GameSettings.selectedInputMode == InputMode.MouseKeyboard)
        {
            mouseKeyboardControlsHolder.SetActive(true);
            wiiRemoteControlsHolder.SetActive(false);
        }
        else
        {
            wiiRemoteControlsHolder.SetActive(true);
            mouseKeyboardControlsHolder.SetActive(false);
        }
    }
}
