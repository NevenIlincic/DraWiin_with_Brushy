using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class InputHandlerService
{
    private static InputHandler current;
    public static InputHandler Current
    {
        get
        { 
            if (current == null)
            {
                current = InputHandlerFactory.Create(GameSettings.selectedInputMode);
            }
            return current;
        }
    }

    public static void SetInputMode(InputMode inputMode)
    {
        if (GameSettings.selectedInputMode == inputMode || current == null) { return; }
        GameSettings.selectedInputMode = inputMode;

        current = InputHandlerFactory.Create(inputMode);
    }


    public static void Reset()
    {
        current = null;
    }
}
