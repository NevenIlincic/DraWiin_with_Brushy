using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NextLevelButton : HudButton
{
    [SerializeField] private int nextLevel;
   
    public int GetNextLevel()
    {
        return nextLevel;
    }
}
