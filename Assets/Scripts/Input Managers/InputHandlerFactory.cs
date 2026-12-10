using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum InputMode
{
    MouseKeyboard,
    WiiRemote
}
public static class InputHandlerFactory
{
    
    public static InputHandler Create(InputMode inputMode)
    {
        if (inputMode == InputMode.MouseKeyboard)
        {
            return new MouseKeyboardInputHandler();
        }
        else
        {
            return new WiiRemoteInputHandler();
        }   
    }

}
