using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Utils
{
    /// <summary>
    /// Metoda pokrece prosledjenu funkciju nakon zadatog kasnjenja.
    /// </summary>
    /// <param name="runner"> MonoBehaviour skripta koja poziva ovu metodu.</param>
    /// <param name="action"> Metoda koja treba da se izvrsi.</param>
    /// <param name="delay">Vreme cekanja u sekundama - koristi Time.unscaledTime.</param>
    /// <returns>Referenca na pokrenutu korutinu.</returns>
    public static Coroutine StartWithDelay(this MonoBehaviour runner, Action action, float delay)
    {
        return runner.StartCoroutine(FunctionDelay(action, delay));
    }

    private static IEnumerator FunctionDelay(Action action, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        action?.Invoke();
    }


    public static HudButton[] GetHudButtons(GameObject buttonsHolder)
    {
        return buttonsHolder.GetComponentsInChildren<HudButton>().Where(button => button.gameObject != buttonsHolder.gameObject).ToArray();
    }
}
