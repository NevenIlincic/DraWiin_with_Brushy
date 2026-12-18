using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WarningScreenController : MonoBehaviour
{
    public void OnFadeInOutEffectFinished()
    {
        SceneManager.LoadScene(0);
    }
}
