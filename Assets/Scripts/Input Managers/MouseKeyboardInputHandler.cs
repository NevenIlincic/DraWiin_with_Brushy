using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseKeyboardInputHandler : InputHandler
{
    public override bool GetClearAction()
    {
        return Input.GetKeyDown(KeyCode.C);
    }

    public override bool GetDecreaseBrushSizeAction()
    {
        return Input.GetKeyDown(KeyCode.A);
    }

    public override bool GetDrawAction()
    {
        return Input.GetMouseButton(0);
    }

    public override bool GetGenerate3DLinesAction()
    {
        return Input.GetKeyDown(KeyCode.Space);
    }

    public override bool GetIncreaseBrushSizeAction()
    {
        return Input.GetKeyDown(KeyCode.D);
    }

    public override bool GetStartAction()
    {
        return Input.GetKeyDown(KeyCode.Return);
    }
    public override Vector3 GetPointerPosition()
    {
        return Input.mousePosition;
    }

    public override bool GetOpenPauseMenuAction()
    {
        return Input.GetKeyDown(KeyCode.Escape);
    }

    public override bool GetConfirmButtonAction()
    {
        return Input.GetMouseButton(0);
    }

    public override bool GetSwitchToCanvasCameraButton()
    {
        return Input.GetKeyDown(KeyCode.Alpha1);
    }

    public override bool GetSwitchToLinesCameraButton()
    {
        return Input.GetKeyDown(KeyCode.Alpha2);
    }

    public override bool GetUpAction()
    {
        return Input.GetKeyDown(KeyCode.UpArrow);
    }

    public override bool GetDownAction()
    {
        return Input.GetKeyDown(KeyCode.DownArrow);
    }

    public override bool GetLeftAction()
    {
        return Input.GetKeyDown(KeyCode.LeftArrow);
    }

    public override bool GetRightAction()
    {
        return Input.GetKeyDown(KeyCode.RightArrow);
    }

    public override bool GetSwitchNavigationMode()
    {
        return Input.GetKeyDown(KeyCode.Space);
    }
    public override bool GetNextTutorialStepButton()
    {
        return Input.GetKeyDown(KeyCode.RightArrow);
    }
    public override bool GetPreviousTutorialStepButton()
    {
        return Input.GetKeyDown(KeyCode.LeftArrow);
    }
}
