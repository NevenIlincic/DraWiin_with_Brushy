using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class LevelProgressManager
{
    private static string LEVEL_KEY = "LastUnlockedLevel";

    public static void SaveLastUnlockedLevel(int level)
    {
        int currentLastUnlockedLevel = GetLastUnlockedLevel();
        if (level > currentLastUnlockedLevel)
        {
            PlayerPrefs.SetInt(LEVEL_KEY, level);
            PlayerPrefs.Save();
        }
    }

    public static int GetLastUnlockedLevel()
    {
        return PlayerPrefs.GetInt(LEVEL_KEY, 0);
    }
}
