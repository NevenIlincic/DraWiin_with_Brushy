using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
}
