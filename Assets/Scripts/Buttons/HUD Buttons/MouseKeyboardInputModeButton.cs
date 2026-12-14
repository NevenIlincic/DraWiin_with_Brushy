using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseKeyboardInputModeButton : HudButton
{
   
    protected override void Interact()
    {
        if (GameSettings.selectedInputMode != InputMode.MouseKeyboard)
        {
            GameSettings.isPrimaryNavigation = true;
            Signals.TriggerOnSwitchedToMouseKeyboardMode();
            InputHandlerService.SetInputMode(InputMode.MouseKeyboard);
        }
    }
}
