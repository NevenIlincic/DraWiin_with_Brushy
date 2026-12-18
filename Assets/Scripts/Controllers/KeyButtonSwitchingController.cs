using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyButtonSwitchingController : MonoBehaviour
{

    private HudButton[] currentMenuPageButtons = { };
    private int currentButtonIndex = 0;
    [SerializeField] private PointersController pointersController;

    private void Update()
    {
        //if ( GameSettings.selectedInputMode == InputMode.WiiRemote)
        //{
        //    HandleInputs();
        //}
        HandleInputs();
    }

    public void SetMenuButtons(HudButton[] newHudButtons)
    {
        if (currentMenuPageButtons.Length != 0)
        {
            currentMenuPageButtons[currentButtonIndex].SetIsHovered(false);
        }
        currentButtonIndex = 0;
        newHudButtons[currentButtonIndex].SetIsHovered(true);
        //currentMenuPageButtons[currentButtonIndex].SetIsHovered(true);

        foreach (HudButton button in currentMenuPageButtons)
        {
            button.OnButtonHovered -= OnButtonHovered;
        }

        currentMenuPageButtons = newHudButtons;

        foreach (HudButton button in currentMenuPageButtons)
        {
            button.OnButtonHovered += OnButtonHovered;
        }
    }

    private void OnDestroy()
    {
        foreach (HudButton button in currentMenuPageButtons)
        {
            button.OnButtonHovered -= OnButtonHovered;
        }
    }

    private void OnButtonHovered(int buttonIndex)
    {
        currentButtonIndex = buttonIndex;
    }

    private void HandleInputs()
    {
        if (InputHandlerService.Current.GetSwitchNavigationMode() && GameSettings.isGamePaused)
        {
            GameSettings.isPrimaryNavigation = !GameSettings.isPrimaryNavigation;
            pointersController.SetPointerVisibility(GameSettings.isPrimaryNavigation);
        }
        if (GameSettings.isPrimaryNavigation) { return; }

        if (InputHandlerService.Current.GetLeftAction())
        {
            int direction = -1;
            ChangeButtonIndex(direction);
        }
        if (InputHandlerService.Current.GetRightAction())
        {
            int direction = 1;
            ChangeButtonIndex(direction);
        }
       

    }

    private void ChangeButtonIndex(int direction)
    {
        if (currentMenuPageButtons == null) { return; }

        int count = currentMenuPageButtons.Length;
        if (count > 0)
        {
            currentMenuPageButtons[currentButtonIndex].SetIsHovered(false);
            currentButtonIndex = (currentButtonIndex + direction + count) % count;
            currentMenuPageButtons[currentButtonIndex].SetIsHovered(true);
        }
    }
}
