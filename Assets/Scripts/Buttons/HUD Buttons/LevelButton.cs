using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelButton : HudButton
{
    [SerializeField] private int level = 0;
    [SerializeField] private TextMeshPro buttonText;
    [SerializeField] private float delay = 0.2f;

    private bool isUnlocked = false;

    protected override void Awake()
    {
        base.Awake();
        buttonText.text = level.ToString();
        CheckIsLevelUnlocked();
    }
    protected override void Interact()
    {
        if (isUnlocked)
        {
            this.StartWithDelay(LoadLevel, delay);
        }
    }

    private void CheckIsLevelUnlocked()
    {
        int lastUnlockedLevel = LevelProgressManager.GetLastUnlockedLevel();
        if (level <= lastUnlockedLevel)
        {
            isUnlocked = true;
            enabledBackgroundGameObject.SetActive(true);
            disabledBackgroundGameObject.SetActive(false);
        }
        else
        {
            isUnlocked = false;
            disabledBackgroundGameObject.SetActive(true);
            enabledBackgroundGameObject.SetActive(false);
        }
    }

    private void LoadLevel()
    {
        string nextLevelString = $"Level_{level}";
        SceneManager.LoadScene(nextLevelString);
    }
}
