using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NextLevelButton : HudButton
{
    [SerializeField] private int nextLevel;

    protected override void Interact()
    {
        base.Interact();
        LevelProgressManager.SaveLastUnlockedLevel(nextLevel);
    }

    public int GetNextLevel()
    {
        return nextLevel;
    }
}
