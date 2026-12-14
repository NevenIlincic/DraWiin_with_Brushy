using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointersController : MonoBehaviour
{
    [SerializeField] private GameObject pointersGameObject;
    private void Update()
    {
        if (GameSettings.isPrimaryNavigation)
        {
            pointersGameObject.transform.position = InputHandlerService.Current.GetPointerPosition();
        }

    }

    public void SetPointerVisibility(bool isVisible)
    {
        pointersGameObject.SetActive(isVisible);
    }

    private void Awake()
    {
        Signals.OnSwitchedToMouseKeyboardMode += OnSwitchedToMouseKeyboardMode;

        DontDestroyOnLoad(pointersGameObject);
    }

    private void OnDestroy()
    {
        Signals.OnSwitchedToMouseKeyboardMode -= OnSwitchedToMouseKeyboardMode;
    }
    private void Start()
    {
        Cursor.visible = false;
        //if (GameSettings.selectedInputMode == InputMode.MouseKeyboard)
        //{
        //    pointersGameObject.SetActive(false);
        //}
    }

    private void OnSwitchedToMouseKeyboardMode()
    {
        SetPointerVisibility(true);
    }
}
