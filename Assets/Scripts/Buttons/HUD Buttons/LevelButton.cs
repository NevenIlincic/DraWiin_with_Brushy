using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelButton : HudButton
{
    [SerializeField] private int level = 0;
    [SerializeField] private TextMeshPro buttonText;

    protected override void Awake()
    {
        base.Awake();
        buttonText.text = level.ToString();
    }
    protected override void Interact()
    {
        string nextLevelString = $"Level_{level}";
        SceneManager.LoadScene(nextLevelString);
        Debug.Log(level);
    }
}
