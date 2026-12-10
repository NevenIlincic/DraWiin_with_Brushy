using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera canvasCamera;
    [SerializeField] private CinemachineVirtualCamera linesCamera;

    [SerializeField] private int activeCameraPriorityValue = 10;
    [SerializeField] private int inactiveCameraPriorityValue = 5;

    private void Start()
    {
        SwitchToCanvasCamera();
    }

    private void Update()
    {
        if (InputHandlerService.Current.GetSwitchToCanvasCameraButton())
        {
            SwitchToCanvasCamera();
        }
        if (InputHandlerService.Current.GetSwitchToLinesCameraButton())
        {
            SwitchToLinesCamera();
        }

    }

    private void SwitchToCanvasCamera()
    {
        canvasCamera.Priority = activeCameraPriorityValue;
        linesCamera.Priority = inactiveCameraPriorityValue;
    }
    private void SwitchToLinesCamera()
    {
        canvasCamera.Priority = inactiveCameraPriorityValue;
        linesCamera.Priority = activeCameraPriorityValue;
    }
}
