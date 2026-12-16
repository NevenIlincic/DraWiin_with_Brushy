using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public static class Signals
{
    public static event Action OnWiiRemoteConnected;
    public static void TriggerOnWiiRemoteConnected() => OnWiiRemoteConnected?.Invoke();

    public static event Action OnSwitchedToMouseKeyboardMode;
    public static void TriggerOnSwitchedToMouseKeyboardMode() => OnSwitchedToMouseKeyboardMode?.Invoke();

    public static event Action OnSwitchedToWiiRemoteMode;
    public static void TriggerOnSwitchedToWiiRemoteMode() => OnSwitchedToWiiRemoteMode?.Invoke();
}
