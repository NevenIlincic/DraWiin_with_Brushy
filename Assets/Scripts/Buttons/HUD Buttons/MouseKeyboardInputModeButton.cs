using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseKeyboardInputModeButton : HudButton
{

    [SerializeField] private GameObject paintAmountIndicator;
    protected override void Interact()
    {
        if (GameSettings.selectedInputMode != InputMode.MouseKeyboard)
        {
            GameSettings.isPrimaryNavigation = true;
            InputHandlerService.SetInputMode(InputMode.MouseKeyboard);
            Signals.TriggerOnSwitchedToMouseKeyboardMode();

            if (paintAmountIndicator != null)
            {
                paintAmountIndicator.SetActive(true);
            }
        }
    }
}
