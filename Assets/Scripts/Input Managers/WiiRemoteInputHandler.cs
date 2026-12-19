using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WiiRemoteInputHandler : InputHandler
{
    public override bool GetClearAction()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.One);
    }

    public override bool GetDecreaseBrushSizeAction()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.Left);
    }

    public override bool GetDrawAction()
    {
        return InputManager.inputs.GetWiimoteButton(Button.B);
    }

    public override bool GetGenerate3DLinesAction()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.A);
    }

    public override bool GetIncreaseBrushSizeAction()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.Right);
    }

    public override Vector3 GetPointerPosition()
    {
        RectTransform p = InputManager.inputs.pointer;
        return new Vector3(p.anchorMin.x * Screen.width, p.anchorMin.y * Screen.height, 0f);
    }

    public override bool GetStartAction()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.Two);
    }
    public override bool GetOpenPauseMenuAction()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.Home);
    }
    public override bool GetConfirmButtonAction()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.B);
    }
    public override bool GetSwitchToCanvasCameraButton()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.Down);
    }

    public override bool GetSwitchToLinesCameraButton()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.Up);
    }

    public override bool GetUpAction()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.Up);
    }

    public override bool GetDownAction()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.Down);
    }

    public override bool GetLeftAction()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.Left);
    }

    public override bool GetRightAction()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.Right);
    }

    public override bool GetSwitchNavigationMode()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.A);
    }

    public override bool GetNextTutorialStepButton()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.Plus);
    }
    public override bool GetPreviousTutorialStepButton()
    {
        return InputManager.inputs.GetWiimoteButtonDown(Button.Minus);
    }
}
