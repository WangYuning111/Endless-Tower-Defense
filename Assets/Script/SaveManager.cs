using UnityEngine;

public static class SaveManager
{
    private const string KEY_HIGHEST_LEVEL = "HighestLevel";
    private const string KEY_LEVEL_SCORE_PREFIX = "LevelScore_";
    private const string KEY_LEVEL_STARS_PREFIX = "LevelStars_";
    private const string KEY_MASTER_VOLUME = "MasterVolume";
    private const string KEY_MUSIC_VOLUME = "MusicVolume";
    private const string KEY_SFX_VOLUME = "SFXVolume";
    private const string KEY_GAME_SPEED = "GameSpeed";
    private const string KEY_TUTORIAL_COMPLETE = "TutorialComplete";

    private static float masterVolume = 1f;
    private static float musicVolume = 0.7f;
    private static float sfxVolume = 1f;
    private static float gameSpeed = 1f;
    private static bool tutorialComplete = false;

    static SaveManager()
    {
        LoadAllSettings();
    }

    private static void LoadAllSettings()
    {
        masterVolume = PlayerPrefs.GetFloat(KEY_MASTER_VOLUME, 1f);
        musicVolume = PlayerPrefs.GetFloat(KEY_MUSIC_VOLUME, 0.7f);
        sfxVolume = PlayerPrefs.GetFloat(KEY_SFX_VOLUME, 1f);
        gameSpeed = PlayerPrefs.GetFloat(KEY_GAME_SPEED, 1f);
        tutorialComplete = PlayerPrefs.GetInt(KEY_TUTORIAL_COMPLETE, 0) == 1;
    }

    public static int HighestLevel
    {
        get => PlayerPrefs.GetInt(KEY_HIGHEST_LEVEL, 1);
        set
        {
            int current = HighestLevel;
            if (value > current)
            {
                PlayerPrefs.SetInt(KEY_HIGHEST_LEVEL, value);
                PlayerPrefs.Save();
            }
        }
    }

    public static float MasterVolume
    {
        get => masterVolume;
        set
        {
            masterVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(KEY_MASTER_VOLUME, masterVolume);
            PlayerPrefs.Save();
        }
    }

    public static float MusicVolume
    {
        get => musicVolume;
        set
        {
            musicVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(KEY_MUSIC_VOLUME, musicVolume);
            PlayerPrefs.Save();
        }
    }

    public static float SFXVolume
    {
        get => sfxVolume;
        set
        {
            sfxVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(KEY_SFX_VOLUME, sfxVolume);
            PlayerPrefs.Save();
        }
    }

    public static float GameSpeed
    {
        get => gameSpeed;
        set
        {
            gameSpeed = Mathf.Clamp(value, 1f, 2f);
            PlayerPrefs.SetFloat(KEY_GAME_SPEED, gameSpeed);
            PlayerPrefs.Save();
        }
    }

    public static bool TutorialComplete
    {
        get => tutorialComplete;
        set
        {
            tutorialComplete = value;
            PlayerPrefs.SetInt(KEY_TUTORIAL_COMPLETE, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    public static void SaveLevelProgress(int level, int score, int stars)
    {
        string scoreKey = $"{KEY_LEVEL_SCORE_PREFIX}{level}";
        string starsKey = $"{KEY_LEVEL_STARS_PREFIX}{level}";

        int currentScore = PlayerPrefs.GetInt(scoreKey, 0);
        int currentStars = PlayerPrefs.GetInt(starsKey, 0);

        if (score > currentScore)
        {
            PlayerPrefs.SetInt(scoreKey, score);
        }

        if (stars > currentStars)
        {
            PlayerPrefs.SetInt(starsKey, stars);
        }

        if (level > HighestLevel)
        {
            HighestLevel = level;
        }

        PlayerPrefs.Save();
    }

    public static int GetLevelScore(int level)
    {
        return PlayerPrefs.GetInt($"{KEY_LEVEL_SCORE_PREFIX}{level}", 0);
    }

    public static int GetLevelStars(int level)
    {
        return PlayerPrefs.GetInt($"{KEY_LEVEL_STARS_PREFIX}{level}", 0);
    }

    public static void ResetAllProgress()
    {
        PlayerPrefs.DeleteAll();
        LoadAllSettings();
        Debug.Log("[SaveManager] 所有存档已重置");
    }

    public static bool IsLevelUnlocked(int level)
    {
        return level <= HighestLevel + 1;
    }
}
