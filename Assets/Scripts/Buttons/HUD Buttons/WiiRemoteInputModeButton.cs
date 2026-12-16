using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WiiRemoteInputModeButton : HudButton
{
    protected override void Awake()
    {
        base.Awake();
        InputManager.OnWiiRemoteConnected += OnWiiRemoteConnected;
        InputManager.OnWiiRemoteDisconnected += OnWiiRemoteDisconnected;

        if (InputManager.isWiiRemoteConnected)
        {
            OnWiiRemoteConnected();
        }
        else
        {
            OnWiiRemoteDisconnected();
        }
    }
    private void OnDestroy()
    {
        InputManager.OnWiiRemoteConnected -= OnWiiRemoteConnected;
        InputManager.OnWiiRemoteDisconnected -= OnWiiRemoteDisconnected;
    }


    protected override void Interact()
    {
        if (GameSettings.selectedInputMode != InputMode.WiiRemote)
        {
            InputHandlerService.SetInputMode(InputMode.WiiRemote);
            Signals.TriggerOnSwitchedToWiiRemoteMode();
        }
    }

    private void OnWiiRemoteConnected()
    {
        enabledBackgroundGameObject.SetActive(true);
        disabledBackgroundGameObject.SetActive(false);
        boxCollider.enabled = true;
    }
    private void OnWiiRemoteDisconnected()
    {
        enabledBackgroundGameObject.SetActive(false);
        disabledBackgroundGameObject.SetActive(true);
        boxCollider.enabled = false;
    }
}
