using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Signals
{
    public static event Action OnWiiRemoteConnected;
    public static void TriggerOnWiiRemoteConnected() => OnWiiRemoteConnected?.Invoke();
}
