using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using WiimoteApi;

public abstract class InputHandler
{
    public abstract bool GetDrawAction();
    public abstract bool GetGenerate3DLinesAction();
    public abstract bool GetDecreaseBrushSizeAction();
    public abstract bool GetIncreaseBrushSizeAction();
    public abstract bool GetStartAction();
    public abstract bool GetClearAction();
    public abstract bool GetSwitchToCanvasCameraButton();
    public abstract bool GetSwitchToLinesCameraButton();
    public abstract Vector3 GetPointerPosition();
    public abstract bool GetOpenPauseMenuAction();
    public abstract bool GetConfirmButtonAction();

    public abstract bool GetUpAction();
    public abstract bool GetDownAction();
    public abstract bool GetLeftAction();
    public abstract bool GetRightAction();

    public abstract bool GetSwitchNavigationMode();

    public abstract bool GetNextTutorialStepButton();
    public abstract bool GetPreviousTutorialStepButton();

}
