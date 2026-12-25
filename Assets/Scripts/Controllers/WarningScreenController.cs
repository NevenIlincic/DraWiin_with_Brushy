using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WarningScreenController : MonoBehaviour
{
    [SerializeField] private int mainMenuSceneIndex = 1;
    public void OnFadeInOutEffectFinished()
    {
        SceneManager.LoadScene(mainMenuSceneIndex);
    }
}
